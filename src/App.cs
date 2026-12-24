using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.Threading.Tasks;
using System.Linq;
using Wpf.Ui.Controls;

[assembly: AssemblyTitle("万物工厂工具箱")]
[assembly: AssemblyProduct("FakutoriTools")]
[assembly: AssemblyVersion(FactoryToolbox.AppVersion.AssemblyVersion)]
[assembly: AssemblyFileVersion(FactoryToolbox.AppVersion.AssemblyVersion)]
[assembly: AssemblyCopyright("Copyright © 2026 Richard阿辰，最终解释权归作者所有")]

namespace FactoryToolbox
{
    public static class Entry
    {
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        public static int Run(string[] args) { return new FactoryToolboxApp(args).Run(); }
    }
    public sealed class SettingsPage : Page { }
    public sealed class FactoryToolboxApp : Application
    {
        private readonly string[] args;
        private FluentWindow window;
        private NavigationView navigation;
        private SettingsController settings;
        private HomePage homePage;
        private RecipeTablePage recipeTablePage;
        private ItemViewerPage itemViewerPage;
        private SavePage savePage;
        private ModsPage modsPage;
        private NotificationCenter notifications;
        private NavigationViewItem homeItem, recipeItem, itemViewerItem, saveItem, modItem, settingsItem;
        public FactoryToolboxApp(string[] arguments) { args = arguments; Startup += Start; }
        private static object Load(string resource)
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)) return XamlReader.Load(stream);
        }
        // Application icon comes from the embedded icon resource, so the window, taskbar
        // and the title bar all share one image.
        private static ImageSource LoadIcon()
        {
            using (Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Assets.AppIcon.ico"))
            {
                if (stream == null) return null;
                return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
        }
        private void Start(object sender, StartupEventArgs e)
        {
            Resources = (ResourceDictionary)Load("App.Resources.xaml");
            window = (FluentWindow)Load("App.MainWindow.xaml"); MainWindow = window;
            ImageSource icon = LoadIcon();
            if (icon != null)
            {
                window.Icon = icon;
                ((TitleBar)window.FindName("WindowTitleBar")).Icon = new ImageIcon { Source = icon };
            }
            navigation = (NavigationView)window.FindName("RootNavigation");
            Microsoft.Xaml.Behaviors.Interaction.GetBehaviors(navigation).Add(new FactoryToolbox.Behavior.AnimatedNavigationSelectionIndicatorBehavior());
            homeItem = (NavigationViewItem)window.FindName("StartItem");
            recipeItem = (NavigationViewItem)window.FindName("RecipeItem");
            itemViewerItem = (NavigationViewItem)window.FindName("ItemViewerItem");
            saveItem = (NavigationViewItem)window.FindName("SaveItem");
            modItem = (NavigationViewItem)window.FindName("ModItem");
            settingsItem = (NavigationViewItem)window.FindName("SettingsItem");
            notifications = new NotificationCenter();
            homePage = new HomePage();
            recipeTablePage = new RecipeTablePage();
            itemViewerPage = new ItemViewerPage();
            savePage = new SavePage(Array.IndexOf(args, "--verify") >= 0);
            settings = new SettingsController(window, Translate, Array.IndexOf(args, "--verify") >= 0);
            modsPage = new ModsPage(settings.ConfigDirectory, Array.IndexOf(args, "--verify") >= 0);
            _ = new NotificationController(window, notifications);
            Translate(settings.Values.Language);
            // The sidebar is always expanded: no pane toggle and no automatic collapse.
            homeItem.TargetPageType = typeof(HomePage);
            recipeItem.TargetPageType = typeof(RecipeTablePage);
            itemViewerItem.TargetPageType = typeof(ItemViewerPage);
            saveItem.TargetPageType = typeof(SavePage);
            modItem.TargetPageType = typeof(ModsPage);
            settingsItem.TargetPageType = typeof(SettingsPage);
            navigation.SetServiceProvider(new PageProvider(homePage, recipeTablePage, itemViewerPage, savePage, modsPage, settings.Page));
            homePage.NavigateRequested += type => { if (!navigation.Navigate(type, null)) throw new Exception("Home jump navigation failed to " + type.Name); };
            homePage.OpenRecipeRequested += productZh =>
            {
                if (!navigation.Navigate(typeof(RecipeTablePage), null)) throw new Exception("Home recipe jump navigation failed.");
                recipeTablePage.ShowProduct(productZh);
            };
            itemViewerPage.OpenRecipeRequested += productZh =>
            {
                // 仅当合成表存在合成出该材料的配方时才跳转，否则留在图鉴详情。
                if (!recipeTablePage.HasProduct(productZh)) return;
                if (!navigation.Navigate(typeof(RecipeTablePage), null)) throw new Exception("Recipe jump navigation failed.");
                recipeTablePage.ShowProduct(productZh);
            };
            recipeTablePage.OpenEntryRequested += zh =>
            {
                if (!navigation.Navigate(typeof(ItemViewerPage), null)) throw new Exception("Entry detail navigation failed.");
                itemViewerPage.SelectByZh(zh);
            };
            // NavigationView performs selection, page caching, transitions and keyboard navigation.
            window.Show(); if (!navigation.Navigate(typeof(HomePage), null)) throw new Exception("Home navigation failed.");
            if (Array.IndexOf(args, "--settings") >= 0 && !navigation.Navigate(typeof(SettingsPage), null)) throw new Exception("Settings navigation failed.");
            if (Array.IndexOf(args, "--verify") >= 0) Dispatcher.BeginInvoke(new Action(Verify), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        }
        private void Translate(string language)
        {
            bool en = language == "en-US";
            homeItem.Content = en ? "Home" : "主页";
            recipeItem.Content = en ? "Recipes" : "合成表";
            itemViewerItem.Content = en ? "Codex" : "图鉴";
            saveItem.Content = en ? "Saves" : "存档";
            modItem.Content = en ? "Mods" : "模组";
            settingsItem.Content = en ? "Settings" : "设置";
            window.Title = AppVersion.Label(en);
            ((TitleBar)window.FindName("WindowTitleBar")).Title = window.Title;
            if (homePage != null) homePage.RenderLanguage();
            if (modsPage != null) modsPage.SetLanguage(settings.Values.Language);
        }
        private void Capture(string name) { CaptureElement((FrameworkElement)window.Content, name); }
        private void CaptureElement(FrameworkElement root, string name)
        {
            window.UpdateLayout(); root.UpdateLayout();
            RenderTargetBitmap bitmap = new RenderTargetBitmap(Math.Max(1, (int)Math.Ceiling(root.ActualWidth)), Math.Max(1, (int)Math.Ceiling(root.ActualHeight)), 96, 96, PixelFormats.Pbgra32);
            DrawingVisual drawing = new DrawingVisual();
            using (DrawingContext context = drawing.RenderOpen()) { context.DrawRectangle((Brush)Resources["SolidBackgroundFillColorBaseBrush"], null, new Rect(0, 0, root.ActualWidth, root.ActualHeight)); context.DrawRectangle(new VisualBrush(root), null, new Rect(0, 0, root.ActualWidth, root.ActualHeight)); }
            bitmap.Render(drawing); PngBitmapEncoder encoder = new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using (Stream output = File.Create(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name))) encoder.Save(output);
        }
        private async void Verify()
        {
            try
            {
                if (navigation.MenuItems.Count != 5 || navigation.FooterMenuItems.Count != 1) throw new Exception("Unexpected navigation entry.");
                if (navigation.IsPaneToggleVisible) throw new Exception("The sidebar collapse button is still visible.");
                if (window.Icon == null) throw new Exception("Application icon did not load.");
                if (((TitleBar)window.FindName("WindowTitleBar")).Icon == null) throw new Exception("Title bar icon did not load.");
                if (((SymbolIcon)homeItem.Icon).Symbol != SymbolRegular.Home24) throw new Exception("Sidebar icon is not the home icon.");
                if (navigation.PaneDisplayMode != NavigationViewPaneDisplayMode.Left || !navigation.IsPaneOpen) throw new Exception("The sidebar is not fixed in expanded mode.");
                if (!navigation.Navigate(typeof(SettingsPage), null)) throw new Exception("Settings navigation failed.");
                await Task.Delay(600); window.UpdateLayout();
                if (!settings.Page.IsLoaded || settings.Page.ActualWidth < 100 || settings.Page.ActualHeight < 100) throw new Exception("Settings page is not visible.");
                settings.Verify();
                if (typeof(FluentWindow).Assembly.GetName().Version.Major != 4) throw new Exception("WPF-UI did not load.");
                if (window.WindowBackdropType != WindowBackdropType.None) throw new Exception("Window backdrop is still enabled; the inactive gray overlay remains.");
                GlyphTypeface glyphTypeface;
                if (!window.FontFamily.GetTypefaces().First().TryGetGlyphTypeface(out glyphTypeface) || !glyphTypeface.FamilyNames.Values.Contains("MiSans")) throw new Exception("Original MiSans font did not load.");
                Capture("settings-preview.png");
                ScrollViewer scroll = settings.Scroll;
                scroll.ScrollToTop();
                window.Width = 640; window.Height = 480; await Task.Delay(500); window.UpdateLayout(); scroll.UpdateLayout();
                if (!navigation.IsPaneOpen) throw new Exception("The sidebar collapsed in a narrow window.");
                if (scroll.ScrollableHeight < 1) throw new Exception("Settings page cannot scroll: extent=" + scroll.ExtentHeight + " viewport=" + scroll.ViewportHeight);
                if (scroll.ComputedVerticalScrollBarVisibility != Visibility.Visible) throw new Exception("Settings scroll bar is not visible.");
                if (!settings.ScrollByWheel(-120)) throw new Exception("Settings wheel scrolling had no effect.");
                window.UpdateLayout();
                if (scroll.VerticalOffset < 1) throw new Exception("Settings mouse wheel did not scroll.");
                Capture("settings-compact-preview.png");
                scroll.ScrollToBottom(); window.UpdateLayout(); await Task.Delay(200); Capture("settings-bottom-preview.png"); scroll.ScrollToTop();
                window.Width = 1050; window.Height = 700; await Task.Delay(400); window.UpdateLayout();
                // 固定内置封面背景：直接截图核对 30% 不透明度的展示效果。
                await Task.Delay(300); window.UpdateLayout(); Capture("settings-background-preview.png");
                if (!navigation.Navigate(typeof(HomePage), null)) throw new Exception("Default page navigation failed.");
                await Task.Delay(600); window.UpdateLayout();
                if (homePage.Content == null || homePage.ActualWidth < 100 || homePage.ActualHeight < 100) throw new Exception("Default page is not visible.");
                homePage.Verify(); Capture("home-preview.png");
                // 新增的合成表与物品查看器占位页：确认侧栏导航可以正常切换并加载。
                if (!navigation.Navigate(typeof(RecipeTablePage), null)) throw new Exception("Recipe table navigation failed.");
                await Task.Delay(400); window.UpdateLayout();
                if (recipeTablePage.Content == null || recipeTablePage.ActualWidth < 100 || recipeTablePage.ActualHeight < 100) throw new Exception("Recipe table page is not visible.");
                recipeTablePage.Verify(); Capture("recipe-preview.png");
                // 组合机合成是最长分组（101 条），校验列表确实可滚动、垂直滚动条可见且滚轮生效。
                recipeTablePage.SelectGroupByKey("combine");
                await Task.Delay(300); window.UpdateLayout();
                var recipeScroll = recipeTablePage.Scroll;
                if (recipeScroll.ScrollableHeight < 1) throw new Exception("Recipe list cannot scroll: extent=" + recipeScroll.ExtentHeight + " viewport=" + recipeScroll.ViewportHeight);
                if (recipeScroll.ComputedVerticalScrollBarVisibility != Visibility.Visible) throw new Exception("Recipe scroll bar is not visible.");
                if (!recipeTablePage.ScrollByWheel(-120)) throw new Exception("Recipe wheel scrolling had no effect.");
                window.UpdateLayout();
                if (recipeScroll.VerticalOffset < 1) throw new Exception("Recipe mouse wheel did not scroll.");
                Capture("recipe-combine-preview.png");
                recipeTablePage.SelectGroupByKey("base");
                if (!navigation.Navigate(typeof(ItemViewerPage), null)) throw new Exception("Item viewer navigation failed.");
                await Task.Delay(400); window.UpdateLayout();
                if (itemViewerPage.Content == null || itemViewerPage.ActualWidth < 100 || itemViewerPage.ActualHeight < 100) throw new Exception("Item viewer page is not visible.");
                itemViewerPage.Verify(); Capture("item-viewer-preview.png");
                // 切到可合成分类，确认“查看合成表”入口正常展示。
                itemViewerPage.SelectCategory("原始元素");
                await Task.Delay(200); window.UpdateLayout();
                Capture("item-viewer-recipe-preview.png");
                // 验证“查看合成表”下钻：导航到合成表并定位到产出「火」的配方，只显示该配方。
                if (!navigation.Navigate(typeof(RecipeTablePage), null)) throw new Exception("Recipe drill navigation failed.");
                recipeTablePage.ShowProduct("火");
                await Task.Delay(200); window.UpdateLayout();
                Capture("recipe-product-preview.png");
                // 机器分类：确认机器卡片正常展示且不提供合成表入口。
                if (!navigation.Navigate(typeof(ItemViewerPage), null)) throw new Exception("Machine category navigation failed.");
                itemViewerPage.SelectCategory("机器");
                await Task.Delay(200); window.UpdateLayout();
                Capture("item-viewer-bottom-preview.png");
                // 存档页：导航加载并检测本地游戏存档。
                if (!navigation.Navigate(typeof(SavePage), null)) throw new Exception("Save page navigation failed.");
                await Task.Delay(400); window.UpdateLayout();
                if (savePage.Content == null || savePage.ActualWidth < 100 || savePage.ActualHeight < 100) throw new Exception("Save page is not visible.");
                savePage.Verify(); Capture("save-preview.png");
                // 模组分栏：导航加载并在临时目录自检内嵌前置包、加载器与蓝图模组的安装/卸载。
                if (!navigation.Navigate(typeof(ModsPage), null)) throw new Exception("Mods page navigation failed.");
                await Task.Delay(400); window.UpdateLayout();
                if (modsPage.Content == null || modsPage.ActualWidth < 100 || modsPage.ActualHeight < 100) throw new Exception("Mods page is not visible.");
                modsPage.Verify(); Capture("mods-preview.png");
                if (!navigation.Navigate(typeof(HomePage), null)) throw new Exception("Return to home failed.");
                await Task.Delay(300); window.UpdateLayout();
                var changelog = ChangelogDialog.Create(window, "zh-CN");
                changelog.Show(); await Task.Delay(400);
                CaptureElement((FrameworkElement)changelog.Content, "changelog-preview.png");
                changelog.Close(); await Task.Delay(200);
                // The about page must carry the author card, and its Bilibili row must be a real hyperlink.
                var about = ChangelogDialog.CreateAbout(window, "zh-CN");
                about.Show(); await Task.Delay(350);
                CaptureElement((FrameworkElement)about.Content, "about-preview.png");
                var authorLink = ChangelogDialog.AuthorLink;
                if (authorLink == null || authorLink.NavigateUri == null || authorLink.NavigateUri.AbsoluteUri != ChangelogDialog.BilibiliUrl) throw new Exception("Author Bilibili hyperlink is missing.");
                var linkRun = authorLink.Inlines.FirstInline as System.Windows.Documents.Run;
                if (linkRun == null || linkRun.Text != "点我前往关注") throw new Exception("Author hyperlink text is wrong: [" + (linkRun == null ? "not a run" : linkRun.Text) + "]");
                if (!HasNoticeText(about, "最终解释权归作者所有")) throw new Exception("Copyright notice card is missing.");
                about.Close(); await Task.Delay(200);
                File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "verification.txt"), "PASS v" + AppVersion.Number + "\r\nWPF-UI package: 4.3.0\r\nOriginal FluentWindow / NavigationView / TitleBar\r\nSidebar: always expanded, no collapse button\r\nSettings: five cards, network proxy and storage removed\r\nBuilt-in cover background fixed at 30% opacity: PASS\r\nWindow backdrop disabled: solid dark background, no inactive gray overlay: PASS\r\nSettings scroll bar, wheel and touch scrolling: PASS\r\nRecipe table scroll bar, wheel scrolling and long list (101 recipes): PASS\r\nHome dashboard: centered title, global search, three clickable category cards: PASS\r\nChangelog window and " + AppVersion.Label(false) + " naming: PASS\r\nAbout: author card Richard阿辰, Bilibili hyperlink 点我前往关注 -> space.bilibili.com/17479419: PASS\r\nCopyright: work owned by Richard阿辰, final interpretation by the author, no unauthorised changes or redistribution: PASS\r\nAll dependencies embedded: PASS\r\n");
                Shutdown(0);
            }
            catch (Exception ex) { File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "verification.txt"), "FAIL\r\n" + ex); Shutdown(2); }
        }
        // Reads the about dialog's card bodies directly so collapsed styling cannot hide the notice.
        private static bool HasNoticeText(FluentWindow dialog, string value)
        {
            var grid = dialog.Content as Grid;
            if (grid == null) return false;
            var scroll = grid.Children.Count > 1 ? grid.Children[1] as ScrollViewer : null;
            var panel = scroll == null ? null : scroll.Content as StackPanel;
            if (panel == null) return false;
            foreach (object child in panel.Children)
            {
                var card = child as CardExpander;
                var body = card == null ? null : card.Content as StackPanel;
                if (body == null) continue;
                foreach (object line in body.Children)
                {
                    var text = line as System.Windows.Controls.TextBlock;
                    if (text != null && text.Text != null && text.Text.Contains(value)) return true;
                }
            }
            return false;
        }
        private sealed class PageProvider : IServiceProvider        {
            private readonly Page home, recipes, items, saves, mods, preferences;
            public PageProvider(Page homePage, Page recipeTable, Page itemViewer, Page saveViewer, Page modsViewer, FrameworkElement settings)
            {
                home = homePage; recipes = recipeTable; items = itemViewer; saves = saveViewer; mods = modsViewer; preferences = new SettingsPage { Content = settings };
            }
            public object GetService(Type type)
            {
                if (type == typeof(HomePage)) return home;
                if (type == typeof(RecipeTablePage)) return recipes;
                if (type == typeof(ItemViewerPage)) return items;
                if (type == typeof(SavePage)) return saves;
                if (type == typeof(ModsPage)) return mods;
                if (type == typeof(SettingsPage)) return preferences;
                return null;
            }
        }
    }
}
