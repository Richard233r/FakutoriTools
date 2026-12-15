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
    // 图鉴页：左侧为全部元素/机器列表（按游戏内分类分组），右侧展示所选项的详情。
    // 可合成的材料在详情区提供“查看合成表”入口，跳转合成表并定位对应配方。
    public sealed class ItemViewerPage : Page
    {
        private readonly StackPanel listPanel;
        private readonly StackPanel detailPanel;
        private readonly ScrollViewer scroll;
        private readonly Grid root;
        private FrameworkElement navigationViewport;
        private CodexEntry selected;
        private readonly Dictionary<string, Button> rowButtons = new Dictionary<string, Button>();
        private readonly HashSet<string> craftableProducts;

        // 跳转到合成表并定位到对应材料的配方。
        public event Action<string> OpenRecipeRequested;

        public ItemViewerPage()
        {
            root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(220) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // 左侧全部列表：分类标题 + 条目行。
            var leftScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(12, 16, 6, 16)
            };
            listPanel = new StackPanel();
            leftScroll.Content = listPanel;
            Grid.SetColumn(leftScroll, 0);
            root.Children.Add(leftScroll);

            // 右侧详情区。
            var rightScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                CanContentScroll = false,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(16, 16, 16, 16)
            };
            detailPanel = new StackPanel { Margin = new Thickness(4, 4, 4, 4) };
            rightScroll.Content = detailPanel;
            Grid.SetColumn(rightScroll, 1);
            root.Children.Add(rightScroll);

            scroll = rightScroll;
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

            BuildList();
            var first = CodexData.Entries.FirstOrDefault();
            if (first != null) SelectEntry(first);
        }

        public ScrollViewer Scroll { get { return scroll; } }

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

        private void BuildList()
        {
            listPanel.Children.Clear();
            rowButtons.Clear();

            string currentCat = null;
            foreach (var entry in CodexData.Entries)
            {
                if (entry.CatZh != currentCat)
                {
                    currentCat = entry.CatZh;
                    var header = new TextBlock
                    {
                        Text = currentCat,
                        FontSize = 12,
                        FontWeight = FontWeights.SemiBold,
                        Margin = new Thickness(8, 10, 8, 6),
                        TextWrapping = TextWrapping.Wrap
                    };
                    header.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                    listPanel.Children.Add(header);
                }

                var row = BuildRow(entry);
                rowButtons[entry.Key] = row;
                listPanel.Children.Add(row);
            }
        }

        private Button BuildRow(CodexEntry entry)
        {
            var icon = LoadIcon(entry.Icon);
            FrameworkElement iconBox = icon != null
                ? new Image { Width = 32, Height = 32, Source = icon, Margin = new Thickness(0, 0, 10, 0), VerticalAlignment = VerticalAlignment.Center }
                : BuildPlaceholder(32);

            var name = new TextBlock
            {
                Text = entry.Zh,
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            name.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");

            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(iconBox);
            row.Children.Add(name);

            var btn = new Button
            {
                Content = row,
                Appearance = ControlAppearance.Transparent,
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Padding = new Thickness(10, 9, 10, 9),
                Margin = new Thickness(0, 0, 0, 4),
                HorizontalContentAlignment = HorizontalAlignment.Left,
                Tag = entry
            };
            var captured = entry;
            btn.Click += delegate { SelectEntry(captured); };
            return btn;
        }

        public void SelectCategory(string catZh)
        {
            var entry = CodexData.Entries.FirstOrDefault(e => e.CatZh == catZh);
            if (entry != null) SelectEntry(entry);
        }

        private void SelectEntry(CodexEntry entry)
        {
            selected = entry;
            foreach (var kv in rowButtons)
            {
                kv.Value.SetResourceReference(BackgroundProperty, "Transparent");
            }
            if (rowButtons.TryGetValue(entry.Key, out var btn))
            {
                btn.SetResourceReference(BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            }
            RenderDetail(entry);
        }

        private void RenderDetail(CodexEntry entry)
        {
            detailPanel.Children.Clear();

            // 头部：大图标 + 中文名 + 英文名 + 分类/类型标签。
            var header = new Grid();
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var icon = LoadIcon(entry.Icon);
            FrameworkElement hero = icon != null
                ? new Image { Width = 72, Height = 72, Source = icon, Margin = new Thickness(0, 0, 18, 0), VerticalAlignment = VerticalAlignment.Center }
                : BuildPlaceholder(72);
            Grid.SetColumn(hero, 0);

            var rightStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };

            var name = new TextBlock
            {
                Text = entry.Zh,
                FontWeight = FontWeights.SemiBold,
                FontSize = 20,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            name.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            rightStack.Children.Add(name);

            if (!string.IsNullOrEmpty(entry.En))
            {
                var en = new TextBlock
                {
                    Text = entry.En,
                    FontSize = 12,
                    Margin = new Thickness(0, 2, 0, 0),
                    TextTrimming = TextTrimming.CharacterEllipsis
                };
                en.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                rightStack.Children.Add(en);
            }

            var tagTexts = new List<string> { entry.IsMachine ? "机器" : "元素", entry.CatZh };
            var tags = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
            foreach (var tagText in tagTexts.Distinct())
            {
                tags.Children.Add(BuildTag(tagText));
            }
            rightStack.Children.Add(tags);

            Grid.SetColumn(rightStack, 1);
            header.Children.Add(hero);
            header.Children.Add(rightStack);
            detailPanel.Children.Add(header);

            // 描述正文。
            if (!string.IsNullOrEmpty(entry.Desc))
            {
                var desc = new TextBlock
                {
                    Text = entry.Desc,
                    FontSize = 13,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 16, 0, 0),
                    LineHeight = 20
                };
                desc.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorSecondaryBrush");
                detailPanel.Children.Add(desc);
            }

            // 可合成材料提供“查看合成表”入口；机器与通用方块不提供。
            if (craftableProducts.Contains(entry.Zh))
            {
                var captured = entry;
                var link = UiButtonHelper.Primary("查看合成表", () => OpenRecipeRequested?.Invoke(captured.Zh));
                link.Margin = new Thickness(0, 12, 0, 0);
                link.HorizontalAlignment = HorizontalAlignment.Left;
                detailPanel.Children.Add(link);
            }
        }

        private Border BuildTag(string text)
        {
            var tag = new Border
            {
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 4, 10, 4),
                Margin = new Thickness(0, 0, 8, 0)
            };
            tag.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            var label = new TextBlock { Text = text, FontSize = 11.5 };
            label.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorSecondaryBrush");
            tag.Child = label;
            return tag;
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
