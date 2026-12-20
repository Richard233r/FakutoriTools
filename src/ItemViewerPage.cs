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
    // 图鉴页三栏：左侧分类小侧栏（点击切换分类），中间当前分类的条目列表，右侧展示所选项详情。
    // 可合成的材料在详情区提供“查看合成表”入口，跳转合成表并定位对应配方。
    public sealed class ItemViewerPage : Page
    {
        private readonly Grid root;
        private readonly ScrollViewer categoryScroll;
        private readonly StackPanel categoryPanel;
        private readonly ScrollViewer itemScroll;
        private readonly StackPanel itemPanel;
        private readonly ScrollViewer detailScroll;
        private readonly StackPanel detailPanel;
        private FrameworkElement navigationViewport;

        private readonly Dictionary<string, Button> categoryButtons = new Dictionary<string, Button>();
        private readonly Dictionary<string, Button> itemButtons = new Dictionary<string, Button>();

        private CodexEntry selected;
        private string selectedCategory;
        private readonly HashSet<string> craftableProducts;

        // 跳转到合成表并定位到对应材料的配方。
        public event Action<string> OpenRecipeRequested;

        public ItemViewerPage()
        {
            root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(180) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(230) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // 左侧分类小侧栏。
            categoryScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(12, 16, 6, 16)
            };
            categoryPanel = new StackPanel();
            categoryScroll.Content = categoryPanel;
            Grid.SetColumn(categoryScroll, 0);
            root.Children.Add(categoryScroll);

            // 中间当前分类条目列表。
            itemScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(6, 16, 6, 16)
            };
            itemPanel = new StackPanel();
            itemScroll.Content = itemPanel;
            Grid.SetColumn(itemScroll, 1);
            root.Children.Add(itemScroll);

            // 右侧详情区。
            detailScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                CanContentScroll = false,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(16, 16, 16, 16)
            };
            detailPanel = new StackPanel { Margin = new Thickness(4, 4, 4, 4) };
            detailScroll.Content = detailPanel;
            Grid.SetColumn(detailScroll, 2);
            root.Children.Add(detailScroll);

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
            detailScroll.PreviewMouseWheel += delegate (object sender, MouseWheelEventArgs e)
            {
                if (ScrollByWheel(e.Delta)) e.Handled = true;
            };

            BuildCategories();
            var firstCategory = categoryButtons.Keys.FirstOrDefault();
            if (firstCategory != null) SelectCategory(firstCategory);
        }

        public ScrollViewer Scroll { get { return detailScroll; } }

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
                detailScroll.MaxHeight = viewportHeight;
            }
        }

        private void BuildCategories()
        {
            categoryPanel.Children.Clear();
            categoryButtons.Clear();

            var categories = CodexData.Entries.Select(e => e.CatZh).Distinct().ToList();
            foreach (var cat in categories)
            {
                var count = CodexData.Entries.Count(e => e.CatZh == cat);

                var title = new TextBlock
                {
                    Text = cat,
                    FontSize = 13,
                    TextWrapping = TextWrapping.Wrap
                };
                title.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");

                var badge = new TextBlock
                {
                    Text = count + " 个",
                    FontSize = 11,
                    Margin = new Thickness(0, 2, 0, 0)
                };
                badge.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");

                var stack = new StackPanel();
                stack.Children.Add(title);
                stack.Children.Add(badge);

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
                var captured = cat;
                btn.Click += delegate { SelectCategory(captured); };
                categoryButtons[cat] = btn;
                categoryPanel.Children.Add(btn);
            }
        }

        // 从合成表图标点击跳转：按材料中文名定位并选中对应图鉴条目。
        public void SelectByZh(string zh)
        {
            if (string.IsNullOrEmpty(zh)) return;
            var entry = CodexData.Entries.FirstOrDefault(e => e.Zh == zh);
            if (entry == null) return;
            if (entry.CatZh != selectedCategory) SelectCategory(entry.CatZh);
            else SelectEntry(entry);
        }

        // 从主页/侧栏跳转：切换到指定分类并选中其第一个条目。
        public void SelectCategory(string catZh)
        {
            if (!categoryButtons.TryGetValue(catZh, out var activeBtn)) return;
            // 重复点击当前分类时不重建列表与详情，避免连续切换时做无效布局。
            if (catZh == selectedCategory) return;

            selectedCategory = catZh;
            foreach (var kv in categoryButtons)
            {
                kv.Value.SetResourceReference(BackgroundProperty, "Transparent");
            }
            activeBtn.SetResourceReference(BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");

            BuildItems(catZh);
            var first = CodexData.Entries.FirstOrDefault(e => e.CatZh == catZh);
            if (first != null) SelectEntry(first);
        }

        private void BuildItems(string catZh)
        {
            itemPanel.Children.Clear();
            itemButtons.Clear();

            foreach (var entry in CodexData.Entries.Where(e => e.CatZh == catZh))
            {
                var row = BuildItemRow(entry);
                itemButtons[entry.Key] = row;
                itemPanel.Children.Add(row);
            }
        }

        private Button BuildItemRow(CodexEntry entry)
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

        private void SelectEntry(CodexEntry entry)
        {
            var sameEntry = selected != null && ReferenceEquals(selected, entry);
            selected = entry;
            foreach (var kv in itemButtons)
            {
                kv.Value.SetResourceReference(BackgroundProperty, "Transparent");
            }
            if (itemButtons.TryGetValue(entry.Key, out var btn))
            {
                btn.SetResourceReference(BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            }
            // 重复点击当前材料时不重建详情，仅保持选中高亮。
            if (sameEntry) return;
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
            // 详情头部图标与名称整体可点击：跳转合成表并定位到合成出该材料的配方。
            var headerButton = MakeRecipeButton(header, entry.Zh, HorizontalAlignment.Left);
            detailPanel.Children.Add(headerButton);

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

            // 材料属性：重力状态、复杂度、售价与属性标签。
            if (BlockProperties.TryGet(entry.Zh, out var info))
            {
                var meta = new WrapPanel { Margin = new Thickness(0, 12, 0, 0) };
                if (!string.IsNullOrEmpty(info.Gravity)) meta.Children.Add(BuildTag(info.Gravity));
                if (!string.IsNullOrEmpty(info.Complexity)) meta.Children.Add(BuildTag("复杂度：" + info.Complexity));
                if (info.Money > 0) meta.Children.Add(BuildTag("售价：" + info.Money + " 金币"));
                detailPanel.Children.Add(meta);

                if (info.Tags.Count > 0)
                {
                    // 单列 Auto Grid：属性卡片共享同一列宽（以最长文字卡片为基准等宽），整组左对齐、不占满整列。
                    var tagGrid = new Grid
                    {
                        Margin = new Thickness(0, 12, 0, 0),
                        HorizontalAlignment = HorizontalAlignment.Left
                    };
                    tagGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    foreach (var tag in info.Tags)
                    {
                        tagGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                        var card = BuildPropTagCard(tag);
                        Grid.SetRow(card, tagGrid.RowDefinitions.Count - 1);
                        tagGrid.Children.Add(card);
                    }
                    detailPanel.Children.Add(tagGrid);
                }
            }

            // 全部相关配方：合成此材料 / 作为原料，按图鉴顺序排列。
            var produced = RecipeIndex.ProducedBy(entry.Zh);
            var used = RecipeIndex.UsedIn(entry.Zh);
            if (produced.Count > 0) detailPanel.Children.Add(BuildRecipeSection("合成此材料", produced));
            if (used.Count > 0) detailPanel.Children.Add(BuildRecipeSection("作为原料", used));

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

        private StackPanel BuildRecipeSection(string title, List<RecipeView> recipes)
        {
            var section = new StackPanel { Margin = new Thickness(0, 16, 0, 0) };
            var head = new TextBlock
            {
                Text = title + "（" + recipes.Count + "）",
                FontWeight = FontWeights.SemiBold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 8)
            };
            head.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            section.Children.Add(head);
            foreach (var recipe in recipes)
            {
                section.Children.Add(RecipeIndex.BuildRecipeCard(recipe));
            }
            return section;
        }

        private Border BuildPropTagCard(BlockPropTag tag)
        {
            var card = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 8)
            };
            card.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");

            var stack = new StackPanel();
            if (!string.IsNullOrEmpty(tag.Name))
            {
                var name = new TextBlock { Text = tag.Name, FontWeight = FontWeights.SemiBold, FontSize = 12.5 };
                name.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
                stack.Children.Add(name);
            }
            if (!string.IsNullOrEmpty(tag.Desc))
            {
                var desc = new TextBlock
                {
                    Text = tag.Desc,
                    FontSize = 12,
                    TextWrapping = TextWrapping.NoWrap,
                    Margin = new Thickness(0, 4, 0, 0),
                    LineHeight = 18
                };
                desc.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorSecondaryBrush");
                stack.Children.Add(desc);
            }
            card.Child = stack;
            return card;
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

        // 透明外观的可点击材料按钮，点击抛出材料中文名跳转合成表；不改变原有图标排版。
        private Button MakeRecipeButton(FrameworkElement content, string zh, HorizontalAlignment alignment)
        {
            var button = new Button
            {
                Content = content,
                Appearance = ControlAppearance.Transparent,
                Padding = new Thickness(0),
                Background = System.Windows.Media.Brushes.Transparent,
                HorizontalAlignment = alignment,
                VerticalAlignment = VerticalAlignment.Center,
                Cursor = System.Windows.Input.Cursors.Hand
            };
            var captured = zh;
            button.Click += delegate { OpenRecipeRequested?.Invoke(captured); };
            return button;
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

        private static BitmapSource LoadIcon(string name) => IconCache.Codex(name);

        // 与合成表页共用同一套滚轮滚动逻辑。
        internal bool ScrollByWheel(int delta)
        {
            if (detailScroll.ScrollableHeight <= 0) return false;
            double targetOffset = Math.Max(0, Math.Min(detailScroll.ScrollableHeight, detailScroll.VerticalOffset - delta));
            if (Math.Abs(targetOffset - detailScroll.VerticalOffset) <= 0.1) return false;
            detailScroll.ScrollToVerticalOffset(targetOffset);
            return true;
        }

        public void RenderLanguage()
        {
            // 当前为中文界面，暂无文案需要随语言刷新。
        }

        internal void Verify() { }
    }
}
