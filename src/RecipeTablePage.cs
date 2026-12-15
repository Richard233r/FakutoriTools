using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Wpf.Ui.Controls;
using Button = Wpf.Ui.Controls.Button;
using TextBlock = System.Windows.Controls.TextBlock;
using Image = System.Windows.Controls.Image;

namespace FactoryToolbox
{
    public sealed class RecipeTablePage : Page
    {
        private readonly StackPanel groupPanel;
        private readonly StackPanel recipePanel;
        private readonly TextBlock groupTitle;
        private readonly TextBlock groupDesc;
        private readonly ScrollViewer scroll;
        private readonly Grid root;
        private FrameworkElement navigationViewport;
        private RecipeGroup selectedGroup;
        private string selectedProductZh;

        // 点击原料/产物图标时抛出材料中文名，由 App 跳转图鉴详情。
        public event Action<string> OpenEntryRequested;

        public RecipeTablePage()
        {
            root = new Grid();
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(196) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var leftScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(12, 16, 6, 16)
            };
            groupPanel = new StackPanel();
            leftScroll.Content = groupPanel;
            Grid.SetColumn(leftScroll, 0);
            root.Children.Add(leftScroll);

            var right = new Grid();
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            groupTitle = new TextBlock { FontSize = 18, FontWeight = FontWeights.SemiBold, Margin = new Thickness(16, 40, 16, 2) };
            groupTitle.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            groupDesc = new TextBlock { FontSize = 12, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(16, 0, 16, 8) };
            groupDesc.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
            var headerPanel = new StackPanel();
            headerPanel.Children.Add(groupTitle);
            headerPanel.Children.Add(groupDesc);
            Grid.SetRow(headerPanel, 0);

            // 与设置页一致的可滚动配置：关闭横向滚动、按像素平滑滚动、仅垂直触摸平移。
            scroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                CanContentScroll = false,
                PanningMode = PanningMode.VerticalOnly,
                Margin = new Thickness(16, 12, 16, 16)
            };
            recipePanel = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, MaxWidth = 760, Margin = new Thickness(0, 16, 0, 0) };
            var recipeHost = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, MaxWidth = 760 };
            recipeHost.Children.Add(recipePanel);
            scroll.Content = recipeHost;
            Grid.SetRow(scroll, 1);

            right.Children.Add(headerPanel);
            right.Children.Add(scroll);
            Grid.SetColumn(right, 1);
            root.Children.Add(right);

            Content = root;

            Loaded += delegate { ApplyViewportHeight(); };
            // 滚轮在卡片上冒泡到页面本身时，由页面滚动条统一响应，避免被外层导航容器拦截。
            scroll.PreviewMouseWheel += delegate (object sender, MouseWheelEventArgs e)
            {
                if (ScrollByWheel(e.Delta)) e.Handled = true;
            };

            BuildGroupButtons();
            if (RecipeData.Groups.Count > 0)
            {
                SelectGroup(RecipeData.Groups[0], (Button)groupPanel.Children[0]);
            }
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

        private void BuildGroupButtons()
        {
            groupPanel.Children.Clear();
            foreach (var g in RecipeData.Groups)
            {
                var title = new TextBlock { Text = g.Title, FontSize = 13, TextWrapping = TextWrapping.Wrap };
                title.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
                var count = new TextBlock { Text = g.Items.Count + " 条配方", FontSize = 11 };
                count.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                var stack = new StackPanel();
                stack.Children.Add(title);
                stack.Children.Add(count);

                var btn = new Button
                {
                    Content = stack,
                    Appearance = ControlAppearance.Transparent,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Padding = new Thickness(12, 10, 12, 10),
                    Margin = new Thickness(0, 0, 0, 6),
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Tag = g
                };
                btn.Click += (sender, args) => SelectGroup(g, btn);
                groupPanel.Children.Add(btn);
            }
        }

        public void SelectGroupByKey(string key)
        {
            for (var i = 0; i < RecipeData.Groups.Count; i++)
            {
                if (RecipeData.Groups[i].Key == key)
                {
                    SelectGroup(RecipeData.Groups[i], (Button)groupPanel.Children[i]);
                    return;
                }
            }
        }

        private void SelectGroup(RecipeGroup group, Button button, string highlightProduct = null)
        {
            selectedGroup = group;
            selectedProductZh = highlightProduct;
            foreach (var child in groupPanel.Children)
            {
                var b = (Button)child;
                b.SetResourceReference(BackgroundProperty, "Transparent");
            }
            button.SetResourceReference(BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            groupTitle.Text = group.Title;
            groupDesc.Text = group.Desc;
            recipePanel.Children.Clear();
            foreach (var recipe in group.Items)
            {
                recipePanel.Children.Add(BuildCard(recipe));
            }
            if (!string.IsNullOrEmpty(highlightProduct))
            {
                ScrollToCard(highlightProduct);
            }
            else
            {
                scroll.ScrollToTop();
            }
        }

        // 从主页/图鉴跳转：定位到产出指定材料的分组，展示全部配方，并高亮滚动到对应材料。
        public void ShowProduct(string productZh)
        {
            if (string.IsNullOrEmpty(productZh)) return;
            for (var i = 0; i < RecipeData.Groups.Count; i++)
            {
                var group = RecipeData.Groups[i];
                if (group.Items.Any(r => r.ProductZh == productZh))
                {
                    SelectGroup(group, (Button)groupPanel.Children[i], productZh);
                    return;
                }
            }
        }

        private void ScrollToCard(string productZh)
        {
            foreach (var child in recipePanel.Children)
            {
                var card = child as Border;
                if (card != null && (string)card.Tag == productZh)
                {
                    card.BringIntoView();
                    return;
                }
            }
        }

        // 与设置页共用同一套滚轮滚动逻辑。
        internal bool ScrollByWheel(int delta)
        {
            if (scroll.ScrollableHeight <= 0) return false;
            double targetOffset = Math.Max(0, Math.Min(scroll.ScrollableHeight, scroll.VerticalOffset - delta));
            if (Math.Abs(targetOffset - scroll.VerticalOffset) <= 0.1) return false;
            scroll.ScrollToVerticalOffset(targetOffset);
            return true;
        }

        private Border BuildCard(RecipeView recipe)
        {
            var card = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 10),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Tag = recipe.ProductZh
            };
            if (recipe.ProductZh == selectedProductZh)
            {
                card.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorTertiaryBrush");
                card.SetResourceReference(Border.BorderBrushProperty, "SystemAccentColorBrush");
                card.BorderThickness = new Thickness(1.5);
            }
            else
            {
                card.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            }

            var stack = new StackPanel();

            var top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var ingWrap = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
            for (var i = 0; i < recipe.Ingredients.Count; i++)
            {
                if (i > 0)
                {
                    var plus = new TextBlock
                    {
                        Text = "+",
                        FontSize = 16,
                        Margin = new Thickness(0, 0, 8, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    plus.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                    ingWrap.Children.Add(plus);
                }
                ingWrap.Children.Add(BuildIngredientTile(recipe.Ingredients[i]));
            }
            Grid.SetColumn(ingWrap, 0);

            var arrow = new TextBlock
            {
                Text = "→",
                FontSize = 18,
                Margin = new Thickness(12, 0, 12, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            arrow.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
            Grid.SetColumn(arrow, 1);

            var product = BuildProductTile(recipe);
            Grid.SetColumn(product, 2);

            top.Children.Add(ingWrap);
            top.Children.Add(arrow);
            top.Children.Add(product);
            stack.Children.Add(top);

            if (!string.IsNullOrEmpty(recipe.ByproductZh))
            {
                var by = new TextBlock
                {
                    Text = "副产物：" + recipe.ByproductZh,
                    FontSize = 12,
                    Margin = new Thickness(0, 6, 0, 0)
                };
                by.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                stack.Children.Add(by);
            }

            if (!string.IsNullOrEmpty(recipe.Type))
            {
                var tag = new TextBlock
                {
                    Text = recipe.Type,
                    FontSize = 11,
                    Margin = new Thickness(0, 6, 0, 0)
                };
                tag.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
                stack.Children.Add(tag);
            }

            card.Child = stack;
            return card;
        }

        private FrameworkElement BuildIngredientTile(RecipeIngredientView ing)
        {
            var tile = new StackPanel { Width = 80, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            var displayName = ing.Kind == "block" ? ing.Zh : ing.Label;

            if (ing.Kind == "block")
            {
                var icon = LoadIcon(ing.Icon);
                if (icon != null)
                {
                    var img = new Image
                    {
                        Width = 40,
                        Height = 40,
                        Source = icon,
                        Margin = new Thickness(0, 0, 0, 4),
                        HorizontalAlignment = HorizontalAlignment.Center
                    };
                    tile.Children.Add(img);
                }
                else
                {
                    tile.Children.Add(BuildPlaceholder(40));
                }
            }
            else if (ing.Kind == "color")
            {
                tile.Children.Add(BuildColorSwatch(40, ing.Label));
            }
            else
            {
                tile.Children.Add(BuildPlaceholder(40, ing.Label));
            }

            var name = new TextBlock
            {
                Text = ing.Qty > 1 ? displayName + " ×" + ing.Qty : displayName,
                FontSize = 12,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            name.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            tile.Children.Add(name);

            if (ing.Kind == "block")
            {
                var zh = ing.Zh;
                var button = MakeEntryButton(tile, zh, HorizontalAlignment.Left);
                return button;
            }
            return tile;
        }

        private FrameworkElement BuildProductTile(RecipeView recipe)
        {
            var tile = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, MinWidth = 96 };
            var icon = LoadIcon(recipe.ProductIcon);
            if (icon != null)
            {
                var img = new Image { Width = 48, Height = 48, Source = icon, HorizontalAlignment = HorizontalAlignment.Center };
                tile.Children.Add(img);
            }
            else
            {
                tile.Children.Add(BuildPlaceholder(48));
            }
            var name = new TextBlock
            {
                Text = recipe.ProductZh,
                FontWeight = FontWeights.SemiBold,
                FontSize = 13,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap
            };
            name.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorPrimaryBrush");
            tile.Children.Add(name);
            return MakeEntryButton(tile, recipe.ProductZh, HorizontalAlignment.Right);
        }

        // 透明外观的可点击材料按钮，点击抛出材料中文名；不改变原有图标排版。
        private Button MakeEntryButton(FrameworkElement content, string zh, HorizontalAlignment alignment)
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
            button.Click += delegate { OpenEntryRequested?.Invoke(captured); };
            return button;
        }

        private static readonly Dictionary<string, Color> ColorSwatches = new Dictionary<string, Color>
        {
            { "黑色", Color.FromRgb(0x26, 0x26, 0x26) },
            { "白色", Color.FromRgb(0xf2, 0xf2, 0xf2) },
            { "蓝色", Color.FromRgb(0x3f, 0x8f, 0xdd) },
            { "棕色", Color.FromRgb(0x8b, 0x5a, 0x2b) },
            { "绿色", Color.FromRgb(0x4c, 0xaf, 0x50) },
            { "灰色", Color.FromRgb(0x9e, 0x9e, 0x9e) },
            { "橙色", Color.FromRgb(0xff, 0x98, 0x00) },
            { "粉色", Color.FromRgb(0xff, 0x9e, 0xb5) },
            { "紫色", Color.FromRgb(0x9c, 0x6a, 0xde) },
            { "红色", Color.FromRgb(0xe0, 0x53, 0x53) },
            { "黄色", Color.FromRgb(0xff, 0xd2, 0x3f) }
        };

        private Border BuildColorSwatch(int size, string label)
        {
            var box = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(6),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255))
            };
            if (label != null && ColorSwatches.TryGetValue(label, out var swatch))
            {
                box.Background = new SolidColorBrush(swatch);
            }
            else
            {
                box.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            }
            return box;
        }

        private Border BuildPlaceholder(int size, string label = null)
        {
            var box = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(6),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4)
            };
            box.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");
            if (!string.IsNullOrEmpty(label))
            {
                var text = new TextBlock
                {
                    Text = label,
                    FontSize = 10,
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };
                box.Child = text;
            }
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

        internal void Verify() { }
    }
}
