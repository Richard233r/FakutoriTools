using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Wpf.Ui.Controls;
using TextBox = Wpf.Ui.Controls.TextBox;
using TextBlock = System.Windows.Controls.TextBlock;
using Image = System.Windows.Controls.Image;

namespace FactoryToolbox
{
    // 主页：全局搜索 + 分类入口卡片。标题与搜索框居中，卡片可点击跳转。
    public sealed class HomePage : Page
    {
        private readonly TextBox searchBox;
        private readonly WrapPanel resultPanel;
        private readonly WrapPanel sectionPanel;
        private readonly TextBlock resultCount;
        private readonly ScrollViewer homeScroll;
        private FrameworkElement navigationViewport;

        public event Action<Type> NavigateRequested;
        public event Action<string> OpenRecipeRequested;

        private sealed class Section
        {
            public string Title;
            public string Subtitle;
            public SymbolRegular Icon;
            public Type Target;
        }

        private sealed class Element
        {
            public RecipeView Recipe;
            public RecipeGroup Group;
        }

        private static readonly List<Section> Sections = new List<Section>
        {
            new Section { Title = "合成表", Subtitle = "177 条配方", Icon = SymbolRegular.Table24, Target = typeof(RecipeTablePage) },
            new Section { Title = "图鉴", Subtitle = "元素与机器详情", Icon = SymbolRegular.Cube24, Target = typeof(ItemViewerPage) },
            new Section { Title = "存档", Subtitle = "游戏存档管理", Icon = SymbolRegular.Save24, Target = typeof(SavePage) },
        };

        private readonly List<Element> elements = new List<Element>();

        public HomePage()
        {
            foreach (var group in RecipeData.Groups)
            {
                foreach (var recipe in group.Items)
                {
                    elements.Add(new Element { Recipe = recipe, Group = group });
                }
            }

            homeScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Visible,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                VerticalAlignment = VerticalAlignment.Stretch,
                CanContentScroll = false
            };
            homeScroll.PreviewMouseWheel += delegate (object sender, MouseWheelEventArgs e)
            {
                if (ScrollByWheel(e.Delta)) e.Handled = true;
            };
            var panel = new StackPanel { Margin = (Thickness)Application.Current.FindResource("PagePadding") };

            // 居中大标题。
            var title = new TextBlock
            {
                Text = "万物工厂工具箱",
                FontSize = 26,
                FontWeight = FontWeights.SemiBold,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 16)
            };
            title.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");

            // 居中搜索框，置于标题下方。
            searchBox = new TextBox
            {
                Width = 420,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 16)
            };
            searchBox.PlaceholderText = "全局搜索分类、材料、配方…";
            searchBox.TextChanged += delegate { Refresh(); };

            resultCount = new TextBlock { Margin = new Thickness(0, 0, 0, 10) };
            resultCount.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
            resultPanel = new WrapPanel { Margin = new Thickness(0, 8, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };
            sectionPanel = new WrapPanel { Margin = new Thickness(0, 8, 0, 0), HorizontalAlignment = HorizontalAlignment.Center };

            panel.Children.Add(title);
            panel.Children.Add(searchBox);
            panel.Children.Add(resultCount);
            panel.Children.Add(resultPanel);
            panel.Children.Add(sectionPanel);
            homeScroll.Content = panel;
            Content = homeScroll;

            Loaded += delegate { ApplyViewportHeight(); };
            Refresh();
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
                homeScroll.MaxHeight = viewportHeight;
            }
        }

        private void Refresh()
        {
            var query = (searchBox.Text ?? string.Empty).Trim();
            resultPanel.Children.Clear();
            sectionPanel.Children.Clear();

            var matchedSections = string.IsNullOrEmpty(query)
                ? Sections
                : Sections.Where(s => s.Title.Contains(query) || (s.Subtitle != null && s.Subtitle.Contains(query))).ToList();

            var matchedElements = string.IsNullOrEmpty(query)
                ? new List<Element>()
                : elements
                    .Select(e => new { Element = e, Tier = MatchTier(e, query) })
                    .Where(x => x.Tier >= 0)
                    .OrderBy(x => x.Tier)
                    .Select(x => x.Element)
                    .ToList();

            if (matchedSections.Count > 0)
            {
                foreach (var section in matchedSections)
                {
                    sectionPanel.Children.Add(BuildSectionCard(section));
                }
            }

            if (matchedElements.Count > 0)
            {
                resultCount.Text = $"共找到 {matchedElements.Count} 条结果";
                foreach (var element in matchedElements)
                {
                    resultPanel.Children.Add(BuildElementCard(element));
                }
            }
            else
            {
                resultCount.Text = string.Empty;
            }

            if (matchedSections.Count == 0 && matchedElements.Count == 0)
            {
                var empty = new TextBlock
                {
                    Text = "未找到匹配「" + query + "」的分类或材料",
                    Margin = new Thickness(4, 16, 4, 0),
                    FontSize = 13
                };
                empty.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                resultPanel.Children.Add(empty);
            }
        }

        // 匹配层级：0 产物名直接命中 > 1 分组名命中 > 2 原料名命中；未命中返回 -1。
        private static int MatchTier(Element element, string query)
        {
            var r = element.Recipe;
            if (r.ProductZh != null && r.ProductZh.Contains(query)) return 0;
            if (element.Group.Title.Contains(query)) return 1;
            foreach (var ing in r.Ingredients)
            {
                var name = ing.Kind == "block" ? ing.Zh : ing.Label;
                if (name != null && name.Contains(query)) return 2;
            }
            return -1;
        }

        // 分类入口卡片：图标 + 标题在头部，副标题/条数在内容区，点击跳转到对应页面。
        private CardControl BuildSectionCard(Section section)
        {
            var icon = new SymbolIcon(section.Icon) { FontSize = 22, Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center };

            var headText = new TextBlock { Text = section.Title, FontWeight = FontWeights.SemiBold, FontSize = 14, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            headText.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");

            var headRow = new StackPanel { Orientation = Orientation.Horizontal };
            headRow.Children.Add(icon);
            headRow.Children.Add(headText);

            var countText = new TextBlock
            {
                Text = section.Subtitle,
                FontSize = 11.5,
                TextWrapping = TextWrapping.Wrap,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            countText.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorSecondaryBrush");

            var card = new CardControl { Width = 246, Margin = new Thickness(0, 0, 14, 14), Header = headRow, Content = countText };
            card.Cursor = System.Windows.Input.Cursors.Hand;
            var captured = section;
            card.Click += delegate { NavigateRequested?.Invoke(captured.Target); };
            return card;
        }

        // 材料/配方卡片：图标 + 名称在头部，原料摘要与分组标签在内容区，点击跳转到合成表。
        private CardControl BuildElementCard(Element element)
        {
            var r = element.Recipe;
            var productIcon = LoadIcon(r.ProductIcon);
            FrameworkElement headIcon = productIcon != null
                ? new Image { Width = 32, Height = 32, Source = productIcon, Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center }
                : BuildPlaceholder(32);

            var name = new TextBlock { Text = r.ProductZh, FontWeight = FontWeights.SemiBold, FontSize = 14, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis };
            name.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");

            var headRow = new StackPanel { Orientation = Orientation.Horizontal };
            headRow.Children.Add(headIcon);
            headRow.Children.Add(name);

            var summary = string.Join(" + ", r.Ingredients.Select(i => i.Kind == "block" ? i.Zh : i.Label));
            var meta = new TextBlock { Text = summary, TextWrapping = TextWrapping.Wrap, FontSize = 12 };
            meta.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorSecondaryBrush");

            var groupTag = new TextBlock { Text = element.Group.Title, FontSize = 11, Margin = new Thickness(0, 6, 0, 0) };
            groupTag.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");

            var body = new StackPanel();
            body.Children.Add(meta);
            body.Children.Add(groupTag);

            var card = new CardControl { Width = 320, Margin = new Thickness(0, 0, 14, 14), Header = headRow, Content = body };
            card.Cursor = System.Windows.Input.Cursors.Hand;
            var captured = r.ProductZh;
            card.Click += delegate { OpenRecipeRequested?.Invoke(captured); };
            return card;
        }

        private Border BuildPlaceholder(int size)
        {
            var box = new Border { Width = size, Height = size, CornerRadius = new CornerRadius(6), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 4) };
            box.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            return box;
        }

        private static BitmapSource LoadIcon(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            var asm = Assembly.GetExecutingAssembly();
            using (var stream = asm.GetManifestResourceStream("RecipeIcons." + name))
            {
                if (stream == null) return null;
                return BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
        }

        // 与合成表/图鉴页共用同一套滚轮滚动逻辑。
        internal bool ScrollByWheel(int delta)
        {
            if (homeScroll.ScrollableHeight <= 0) return false;
            double targetOffset = Math.Max(0, Math.Min(homeScroll.ScrollableHeight, homeScroll.VerticalOffset - delta));
            if (Math.Abs(targetOffset - homeScroll.VerticalOffset) <= 0.1) return false;
            homeScroll.ScrollToVerticalOffset(targetOffset);
            return true;
        }

        public void RenderLanguage()
        {
            // 当前为中文界面，暂无文案需要随语言刷新。
        }

        internal void Verify() { }
    }
}
