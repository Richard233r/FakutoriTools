using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using TextBlock = System.Windows.Controls.TextBlock;
using Image = System.Windows.Controls.Image;

namespace FactoryToolbox
{
    // 资料查看页：左侧分类侧栏（标题在列表上方），右侧按分类展示材料卡片；
    // 可合成的材料卡片可跳转合成表查看对应配方。
    public sealed class ItemViewerPage : Page
    {
        private readonly StackPanel railPanel;
        private readonly WrapPanel itemPanel;
        private readonly TextBlock railHeader;
        private readonly TextBlock contentTitle;
        private readonly TextBlock contentCount;
        private readonly ScrollViewer scroll;
        private readonly Grid root;
        private FrameworkElement navigationViewport;
        private string selectedCat;
        private readonly HashSet<string> craftableProducts;

        // 跳转到合成表并定位到对应材料的配方。
        public event Action<string> OpenRecipeRequested;

        public ItemViewerPage()
        {
            root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // 左侧分类侧栏：标题位于分类列表上方。
            var leftScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(12, 16, 6, 16)
            };
            railPanel = new StackPanel();
            railHeader = new TextBlock { Text = "材料分类", FontSize = 13, FontWeight = FontWeights.SemiBold, Margin = new Thickness(4, 0, 4, 12) };
            railHeader.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            railPanel.Children.Add(railHeader);
            leftScroll.Content = railPanel;
            Grid.SetColumn(leftScroll, 0);
            root.Children.Add(leftScroll);

            // 右侧内容区：分类标题 + 材料卡片。
            var right = new Grid();
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            contentTitle = new TextBlock { FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(16, 16, 16, 2) };
            contentTitle.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            contentCount = new TextBlock { FontSize = 12, Margin = new Thickness(16, 0, 16, 8) };
            contentCount.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
            var headerPanel = new StackPanel();
            headerPanel.Children.Add(contentTitle);
            headerPanel.Children.Add(contentCount);
            Grid.SetRow(headerPanel, 0);

            scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                CanContentScroll = false,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(16, 0, 16, 16)
            };
            itemPanel = new WrapPanel();
            scroll.Content = itemPanel;
            Grid.SetRow(scroll, 1);

            right.Children.Add(headerPanel);
            right.Children.Add(scroll);
            Grid.SetColumn(right, 1);
            root.Children.Add(right);

            Content = root;

            // 可合成产物集合：材料名与配方产物名一致时才展示“查看合成表”。
            craftableProducts = new HashSet<string>();
            foreach (var group in RecipeData.Groups)
            {
                foreach (var recipe in group.Items)
                {
                    if (!string.IsNullOrEmpty(recipe.ProductZh)) craftableProducts.Add(recipe.ProductZh);
                }
            }

            Loaded += delegate { ApplyViewportHeight(); };
            scroll.PreviewMouseWheel += delegate (object sender, MouseWheelEventArgs e)
            {
                if (ScrollByWheel(e.Delta)) e.Handled = true;
            };

            BuildRail();
            var firstCat = Categories.FirstOrDefault();
            if (firstCat != null) SelectCategory(firstCat);
        }

        public ScrollViewer Scroll { get { return scroll; } }

        private List<string> Categories
        {
            get
            {
                var cats = new List<string>();
                foreach (var entry in CodexData.Entries)
                {
                    if (!cats.Contains(entry.CatZh)) cats.Add(entry.CatZh);
                }
                return cats;
            }
        }

        private void ApplyViewportHeight()
        {
            if (navigationViewport == null)
            {
                navigationViewport = (FrameworkElement)Window.GetWindow(this)?.FindName("RootNavigation");
                if (navigationViewport != null)
                {
                    navigationViewport.SizeChanged += delegate { ApplyViewportHeight(); };
                }
            }
            if (navigationViewport != null && navigationViewport.ActualHeight > 1)
            {
                var viewportHeight = navigationViewport.ActualHeight;
                root.MaxHeight = viewportHeight;
                scroll.MaxHeight = viewportHeight;
            }
        }

        private void BuildRail()
        {
            var buttons = new List<Button>();
            foreach (var cat in Categories)
            {
                var count = CodexData.Entries.Count(e => e.CatZh == cat);
                var title = new TextBlock { Text = cat, FontSize = 13, TextWrapping = TextWrapping.Wrap };
                title.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
                var countText = new TextBlock { Text = count + " 项", FontSize = 11 };
                countText.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                var stack = new StackPanel();
                stack.Children.Add(title);
                stack.Children.Add(countText);

                var btn = new Button
                {
                    Content = stack,
                    Appearance = ControlAppearance.Transparent,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Padding = new Thickness(12, 10, 12, 10),
                    Margin = new Thickness(0, 0, 0, 6),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Tag = cat
                };
                btn.Click += delegate { SelectCategory(cat, btn); };
                buttons.Add(btn);
                railPanel.Children.Add(btn);
            }
        }

        public void SelectCategory(string catZh) { SelectCategory(catZh, null); }

        private void SelectCategory(string catZh, Button button = null)
        {
            selectedCat = catZh;
            foreach (var child in railPanel.Children.OfType<Button>())
            {
                child.SetResourceReference(BackgroundProperty, "Transparent");
            }
            if (button != null)
            {
                button.SetResourceReference(BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            }

            var entries = CodexData.Entries.Where(e => e.CatZh == catZh).ToList();
            contentTitle.Text = catZh;
            contentCount.Text = "共 " + entries.Count + " 种" + (entries.All(e => e.IsMachine) ? "机器" : "元素与机器");

            itemPanel.Children.Clear();
            foreach (var entry in entries)
            {
                itemPanel.Children.Add(BuildCard(entry));
            }
            scroll.ScrollToTop();
        }

        private Border BuildCard(CodexEntry entry)
        {
            var card = new Border
            {
                Width = 320,
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 14, 14)
            };
            card.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");

            var stack = new StackPanel();

            var top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var icon = LoadIcon(entry.Icon);
            FrameworkElement iconBox = icon != null
                ? new Image { Width = 48, Height = 48, Source = icon, Margin = new Thickness(0, 0, 12, 0), VerticalAlignment = VerticalAlignment.Center }
                : BuildPlaceholder(48);
            Grid.SetColumn(iconBox, 0);

            var right = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var name = new TextBlock { Text = entry.Zh, FontWeight = FontWeights.SemiBold, FontSize = 14, TextTrimming = TextTrimming.CharacterEllipsis };
            name.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            right.Children.Add(name);

            var typeTag = new TextBlock
            {
                Text = entry.IsMachine ? "机器" : "元素",
                FontSize = 11,
                Margin = new Thickness(0, 4, 0, 0)
            };
            typeTag.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorSecondaryBrush");
            right.Children.Add(typeTag);

            Grid.SetColumn(right, 1);
            top.Children.Add(iconBox);
            top.Children.Add(right);
            stack.Children.Add(top);

            if (!string.IsNullOrEmpty(entry.Desc))
            {
                var desc = new TextBlock
                {
                    Text = entry.Desc,
                    FontSize = 12,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 8, 0, 0)
                };
                desc.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorSecondaryBrush");
                stack.Children.Add(desc);
            }

            // 可合成的材料提供“查看合成表”入口；机器与通用方块不提供。
            if (craftableProducts.Contains(entry.Zh))
            {
                var link = new Button
                {
                    Content = "查看合成表",
                    Appearance = ControlAppearance.Transparent,
                    Padding = new Thickness(0, 8, 0, 0),
                    Margin = new Thickness(0, 8, 0, 0),
                    HorizontalAlignment = HorizontalAlignment.Left,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    FontSize = 12
                };
                var captured = entry;
                link.Click += delegate { OpenRecipeRequested?.Invoke(captured.Zh); };
                stack.Children.Add(link);
            }

            card.Child = stack;
            return card;
        }

        private Border BuildPlaceholder(int size)
        {
            var box = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(6),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
            box.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            return box;
        }

        private static BitmapSource LoadIcon(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            var asm = Assembly.GetExecutingAssembly();
            using (var stream = asm.GetManifestResourceStream("CodexIcons." + name))
            {
                if (stream == null) return null;
                return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
        }

        // 与合成表页共用同一套滚轮滚动逻辑。
        internal bool ScrollByWheel(int delta)
        {
            if (scroll.ScrollableHeight <= 0) return false;
            double targetOffset = Math.Max(0, Math.Min(scroll.ScrollableHeight, scroll.VerticalOffset - delta));
            if (Math.Abs(targetOffset - scroll.VerticalOffset) <= 0.1) return false;
            scroll.ScrollToVerticalOffset(targetOffset);
            return true;
        }

        public void RenderLanguage()
        {
            // 当前为中文界面，暂无文案需要随语言刷新。
        }

        internal void Verify() { }
    }
}
