using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Navigation;
using Wpf.Ui.Controls;
using TextBlock = System.Windows.Controls.TextBlock;

namespace FactoryToolbox
{
    // Same changelog window composition as the translation toolbox: FluentWindow, TitleBar,
    // scrolling stack of CardExpander entries.
    public static class ChangelogDialog
    {
        private static string language = "zh-CN";
        private static string L(string zh, string en) { return language == "en-US" ? en : zh; }

        // Author details shown on the about page; the address opens in the default browser.
        internal const string AuthorName = "Richard阿辰";
        internal const string BilibiliUrl = "https://space.bilibili.com/17479419";
        internal const string CopyrightNotice = "本作归属 Richard阿辰，最终解释权归作者所有，任何人不得随意修改、转发或魔改。";
        internal static Hyperlink AuthorLink { get; private set; }

        private static TextBlock Text(string value, bool secondary = false)
        {
            var label = new TextBlock { Text = value, TextWrapping = TextWrapping.Wrap };
            label.SetResourceReference(TextBlock.ForegroundProperty, secondary ? "TextFillColorTertiaryBrush" : "TextFillColorPrimaryBrush");
            if (secondary) label.FontSize = 12;
            return label;
        }
        private static void AddCard(StackPanel parent, string titleText, string detail, bool expanded, SymbolRegular icon, params string[] changes)
        {
            var header = new StackPanel();
            var title = Text(titleText);
            title.FontWeight = FontWeights.SemiBold;
            header.Children.Add(title);
            header.Children.Add(Text(detail, true));
            var body = new StackPanel();
            foreach (string change in changes)
            {
                var item = Text("•  " + change);
                item.Margin = new Thickness(16, 8, 18, 4);
                body.Children.Add(item);
            }
            var card = new CardExpander
            {
                Header = header,
                Icon = new SymbolIcon(icon),
                Content = body,
                ContentPadding = new Thickness(0, 4, 0, 12),
                Margin = new Thickness(0, 0, 0, 10),
                IsExpanded = expanded
            };
            parent.Children.Add(card);
        }
        // Same expander shell as AddCard, but the body is a custom element (used for the author link).
        private static void AddCardContent(StackPanel parent, string titleText, string detail, bool expanded, SymbolRegular icon, UIElement content)
        {
            var header = new StackPanel();
            var title = Text(titleText);
            title.FontWeight = FontWeights.SemiBold;
            header.Children.Add(title);
            header.Children.Add(Text(detail, true));
            var card = new CardExpander
            {
                Header = header,
                Icon = new SymbolIcon(icon),
                Content = content,
                ContentPadding = new Thickness(0, 4, 0, 12),
                Margin = new Thickness(0, 0, 0, 10),
                IsExpanded = expanded
            };
            parent.Children.Add(card);
        }
        private static void OpenAuthorLink(object sender, RequestNavigateEventArgs e)
        {
            try { Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri) { UseShellExecute = true }); } catch { }
            e.Handled = true;
        }
        private static void AddAuthorCard(StackPanel parent)
        {
            var body = new StackPanel();
            var author = Text(L("作者 ID：" + AuthorName, "Author ID: " + AuthorName));
            author.FontSize = 13;
            author.Margin = new Thickness(16, 8, 18, 4);
            body.Children.Add(author);
            // The page itself carries only the link text; the address is in the tooltip.
            var account = new TextBlock { TextWrapping = TextWrapping.Wrap, FontSize = 13, Margin = new Thickness(16, 4, 18, 4) };
            account.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            account.Inlines.Add(new Run(L("哔哩哔哩：", "Bilibili: ")));
            AuthorLink = new Hyperlink(new Run(L("点我前往关注", "Follow me on Bilibili")))
            {
                NavigateUri = new Uri(BilibiliUrl),
                ToolTip = BilibiliUrl,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            AuthorLink.RequestNavigate += OpenAuthorLink;
            account.Inlines.Add(AuthorLink);
            body.Children.Add(account);
            var hint = Text(L("点击链接会用默认浏览器打开主页。", "The link opens the page in your default browser."), true);
            hint.Margin = new Thickness(16, 4, 18, 4);
            body.Children.Add(hint);
            AddCardContent(parent, L("作者资料", "Author"), L("制作与维护", "Made and maintained by"), true, SymbolRegular.Person24, body);
        }
        private static void AddEntry(StackPanel parent, string version, string date, bool current, params string[] changes)
        {
            AddCard(parent, version + (current ? L(" · 本次更新", " · Current release") : ""), date, current,
                current ? SymbolRegular.ArrowDownload24 : SymbolRegular.History24, changes);
        }

        public static FluentWindow Create(Window owner, string uiLanguage)
        {
            language = uiLanguage == "en-US" ? "en-US" : "zh-CN";
            var dialog = new FluentWindow
            {
                Title = L("更新日志", "Changelog"),
                Width = 560,
                Height = 440,
                MinWidth = 450,
                MinHeight = 330,
                Owner = owner,
                WindowStartupLocation = WindowStartupLocation.CenterOwner,
                ExtendsContentIntoTitleBar = true,
                WindowBackdropType = WindowBackdropType.None
            };
            dialog.SetResourceReference(Control.FontFamilyProperty, "TextThemeFontFamily");
            dialog.SetResourceReference(Control.ForegroundProperty, "TextFillColorPrimaryBrush");
            dialog.SetResourceReference(Control.BackgroundProperty, "SolidBackgroundFillColorBaseBrush");
            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            var titleBar = new TitleBar { Title = dialog.Title };
            grid.Children.Add(titleBar);
            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Visible, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, PanningMode = PanningMode.VerticalOnly };
            Grid.SetRow(scroll, 1);
            var panel = new StackPanel { Margin = new Thickness(24, 16, 24, 24) };
            var intro = Text(L("查看本次更新内容及之前版本的改动。", "Review this release and earlier changes."), true);
            intro.Margin = new Thickness(0, 0, 0, 16);
            panel.Children.Add(intro);
            AddEntry(panel, "v15.3.0", "2026-12-25", true,
                L("新增「模组」独立分栏：内置 BepInEx 前置包、蓝图框选无上限模组，以及第三方 FakutoriModLoader 加载器与 FactoryBlueprints 蓝图扩容，开关一键安装 / 卸载，两套前置互斥切换时会先确认。", "New standalone Mods sidebar entry: bundled BepInEx prerequisite, unlimited-blueprint mod, plus the third-party FakutoriModLoader loader and FactoryBlueprints expansion; toggles install / uninstall with one click, and the two prerequisites replace each other after confirmation."),
                L("模组页支持拖入或选择 .zip 模组压缩包，自动识别是否为本游戏模组并列出已识别条目；游戏目录可自动探测，也可手动指定。", "The mods page accepts dropped or picked .zip packages, recognises Fakutori mods and lists them; the game folder is auto-detected or can be chosen manually."));
            AddEntry(panel, "v15.2.1", "2026-12-23", false,
                L("单实例运行：同一版本重复打开时不再另开新窗口，而是直接前置聚焦已打开的窗口，新进程自动退出。", "Single instance: reopening the same version focuses the existing window instead of starting a new one; the second process exits."),
                L("版本顶替：启动时若检测到更低版本的旧实例在运行，会自动关闭旧版本并由当前新版本接管；已有同版本或更高版本在运行时，则激活已有窗口。", "Version takeover: an older running instance is closed when the newer version starts; an existing same/newer instance is activated instead."));
            AddEntry(panel, "v15.2", "2026-12-21", false,
                L("图鉴分类按游戏原版数据校正：魔石、虚无归入魔法，超方块归入杂项；各分类成员与游戏完全一致，组内顺序按游戏图鉴排列对齐。", "Codex categories are corrected against the original game data: Magicite and Nihilium belong to Magical, Hypercube to Misc; every category matches the game members, and tiles are ordered as in the original compendium."));
            AddEntry(panel, "v15.1", "2026-12-21", false,
                L("图鉴详情配方卡改为完整排版：原料图标 + 加号 + 箭头 + 产物图标，颜色原料出色块、数量 ×N；所有合成配方在图鉴完整展示。", "Codex detail recipe cards now use the full layout: ingredient icons plus signs, arrow and product icon; color ingredients render as swatches with counts ×N, and every recipe shows completely in the codex."));
            AddEntry(panel, "v15", "2026-12-21", false,
                L("图鉴改为游戏原版双栏布局：左栏按分类分组排列图标方块网格，右栏按游戏顺序展示头部、描述、数值、属性与配方。", "The codex now uses the original two-column layout: the left groups icon tiles by category, while the right shows header, description, values, properties and recipes in the game order."),
                L("详情区配色对齐游戏原版浅奶油风格：奶油白面板、灰紫头部条、深紫描述卡、浅紫数值条、紫色分区胶囊与浅米粉属性/配方卡，文字对比清晰。", "The detail area adopts the original cream palette: cream panel, gray-purple header bar, dark-purple description card, lavender value bar, purple section capsules and light-pink property/recipe cards with clear contrast."));
            AddEntry(panel, "v14", "2026-12-20", false,
                L("存档页样式对齐存档管理器：内容占宽 80% 居中、左右各 10% 内缩；条目卡片操作按钮右对齐，「打开目录」与「删除」拉开间距；保留列表星号行限高，条目超出可视高度可正常滚动。", "Align the save page styling with the save manager: content is 80% width and centered with 10% side margins; action buttons are right-aligned with spacing between Open Folder and Delete; the list keeps its star-row height limit and scrolls once entries exceed the visible height."),
                L("图鉴详情头部的图标与名称可点击，跳转合成表并定位到合成出该材料的配方；不存在合成配方的材料不会空切页面。", "The icon and name in the codex detail header are clickable, jumping to the recipe table and locating the recipe that produces that material; materials with no crafting recipe do not trigger an empty navigation."));
            AddEntry(panel, "v13", "2026-12-18", false,
                L("修复存档页滚动条缺失：列表区改为 Grid 星号行布局，存档条目超出可视高度后可正常上下滚动查看，后续存档不再被裁剪。", "Fix the missing scrollbar on the save page: the list area now uses a Grid star-row layout, so entries scroll vertically once they exceed the visible height and are no longer clipped."));
            AddEntry(panel, "v12", "2026-12-15", false,
                L("图鉴详情的属性卡片保持同一列宽（以最长文字卡片为准），整组左对齐不占满整列，说明文字单行完整展示、不截断。", "Codex detail property cards share one column width (based on the widest card), left-aligned without filling the column, with descriptions kept on one line and untruncated."),
                L("四合一及以上配方卡片按原料数量放宽宽度，原料与产物保持单行排列，不再被三合一基准宽度挤压折行。", "Recipes with four or more ingredients widen their card by ingredient count; ingredients and product stay on one row, no longer squeezed by the three-ingredient baseline."));
            AddEntry(panel, "v11", "2026-12-15", false,
                L("图鉴详情的属性卡片左对齐、按内容收缩，最大宽度 360px，较长说明在该宽度内自动换行。", "Codex detail property cards are left-aligned and shrink to content, capped at 360px with long descriptions wrapping."));
            AddEntry(panel, "v10", "2026-12-15", false,
                L("合成表左侧栏收窄为小侧边栏，只保留分组点击切换；配方卡片统一固定宽度，原料与产物间距收紧，背景不再占满整行。", "The recipe sidebar is slimmed to a small sidebar with only group switching; recipe cards use a fixed uniform width with tighter ingredient/arrow spacing and no full-width background."));
            AddEntry(panel, "v9", "2026-12-15", false,
                L("修复图鉴分类与材料连续切换时的卡顿：图标只解码一次并缓存，重复点击不再重建列表和详情。", "Fix lag when switching codex categories and items continuously: icons are decoded once and cached, repeated clicks no longer rebuild the list and detail."));
            AddEntry(panel, "v8", "2026-12-15", false,
                L("配方卡片内的原料、产物材料在卡片背景中保持上下垂直居中。", "Ingredient and product materials in recipe cards are vertically centered within the card background."));
            AddEntry(panel, "v7", "2026-12-15", false,
                L("合成表中的原料、产物图标均可点击，直接跳转到对应材料的图鉴详情页。", "Ingredient and product icons in the recipe table are now clickable and open the matching codex detail page."),
                L("详情页新增坠落/飘浮/上浮状态、复杂度、售价与属性标签，并列出全部相关配方（合成此材料 / 作为原料），按图鉴顺序排列。", "The detail page shows gravity state, complexity, sell price and property tags, plus all related recipes (crafted from / used in), ordered by the codex."));
            AddEntry(panel, "v6", "2026-12-14", false,
                L("图鉴页改为左侧分类小侧栏，点击分类即可切换查看。", "The codex page now uses a category sidebar on the left; click a category to switch."),
                L("中间为当前分类条目，右侧展示详情；可合成材料保留合成表入口。", "The middle list shows items of the selected category, details on the right; craftable items keep the recipe entry."));
            scroll.Content = panel;
            grid.Children.Add(scroll);
            dialog.Content = grid;
            return dialog;
        }

        public static FluentWindow CreateAbout(Window owner, string uiLanguage)
        {
            // Reuse the changelog's exact FluentWindow, TitleBar, ScrollViewer and card composition.
            var dialog = Create(owner, uiLanguage);
            dialog.Title = L("关于万物工厂工具箱", "About Factory Toolbox");
            var grid = (Grid)dialog.Content;
            ((TitleBar)grid.Children[0]).Title = dialog.Title;
            var scroll = (ScrollViewer)grid.Children[1];
            var panel = (StackPanel)scroll.Content;
            panel.Children.Clear();
            var intro = Text(L("查看万物工厂工具箱的版本、项目概况与界面说明。", "Version, overview and interface notes."), true);
            intro.Margin = new Thickness(0, 0, 0, 16);
            panel.Children.Add(intro);
            AddAuthorCard(panel);
            AddCard(panel, L("版权归属", "Copyright"), L("归属作者所有", "All rights reserved by the author"), true, SymbolRegular.Shield24,
                L("本作归属 " + AuthorName + "，最终解释权归作者所有。", "This work belongs to " + AuthorName + "; the author holds the final right of interpretation."),
                L("任何人不得随意修改、转发或魔改本作及其衍生版本。", "No one may modify, redistribute or rework this work or its derivatives without permission."),
                L("转载、引用或二次分发请先征得作者同意，并保留作者署名与来源。", "Quoting or redistributing requires the author's consent, with the author credit and source kept."),
                L("作者主页：哔哩哔哩 " + BilibiliUrl, "Author page: Bilibili " + BilibiliUrl));
            AddCard(panel, AppVersion.Label(language), L("项目概况", "Overview"), false, SymbolRegular.AppGeneric24,
                L("独立万物工厂工具箱，界面使用 Fluent 深色风格。", "A standalone toolbox with a Fluent dark interface."),
                L("侧边栏包含主页与设置两个入口。", "The sidebar contains the home page and settings entries."),
                L("默认页为静态占位，不内置任何业务数据或表格，可在此扩展自己的内容。", "The default page is a static placeholder with no embedded business data or table; extend your own content here."));
            AddCard(panel, L("界面来源与许可", "Interface and licenses"), L("控件与字体", "Controls and fonts"), false, SymbolRegular.LockClosed24,
                L("使用 WPF-UI 4.3.0 控件、Fluent 图标与侧栏选中动画。", "Uses WPF-UI 4.3.0 controls, Fluent icons and the sidebar selection animation."),
                L("WPF-UI 遵循 MIT 许可；MiSans 字体版权归北京小米移动软件有限公司所有。", "WPF-UI follows the MIT license; the MiSans font is copyright Beijing Xiaomi Mobile Software Co., Ltd."),
                L("运行需要 Windows .NET Framework 4.8。", "Requires Windows .NET Framework 4.8."));
            return dialog;
        }

        public static void Show(Window owner, string uiLanguage) { Create(owner, uiLanguage).ShowDialog(); }
        public static void ShowAbout(Window owner, string uiLanguage) { CreateAbout(owner, uiLanguage).ShowDialog(); }
    }
}
