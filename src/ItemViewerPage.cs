using System;
using System.Collections.Generic;
using System.Linq;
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
    // 图鉴页：复刻游戏原版左右双栏与浅奶油配色。左栏按分类分组的图标方块网格，右栏按游戏上下顺序展示详情。
    public sealed class ItemViewerPage : Page
    {
        // ---- 游戏原版取色 ----
        private static readonly Brush Cream = B("#FFF3E1");      // 外框 / 右栏底
        private static readonly Brush PanelPink = B("#F5E1D4"); // 左栏底
        private static readonly Brush CardPink = B("#F8E3D6");   // 属性 / 配方 / 挑战卡
        private static readonly Brush GroupPink = B("#E9CDC1"); // 分组标题条 / 未解锁格底
        private static readonly Brush HeadPurple = B("#7C6885");// 头部紫条
        private static readonly Brush DescPurple = B("#32204D"); // 描述深紫卡
        private static readonly Brush ValueLav = B("#DCD0E0");   // 数值条
        private static readonly Brush CapsulePur = B("#7A4E82");// 分区胶囊
        private static readonly Brush BadgeDark = B("#3A2E42"); // 头部徽章圆
        private static readonly Brush TextDark = B("#3A2E42");  // 浅底主文字
        private static readonly Brush TextBrown = B("#6B5547"); // 浅底次要说明
        private static readonly Brush TextAccent = B("#8C3A5B");// 紫红强调
        private static readonly Brush TextOnDark = B("#F2EAF5");// 深紫卡文字
        private static readonly Brush BorderBrown = B("#A97E6B");
        private static readonly Brush SelectedPink = B("#D98A8A");

        private readonly Grid root;
        private readonly ScrollViewer leftScroll;
        private readonly StackPanel leftPanel;
        private readonly ScrollViewer detailScroll;
        private readonly StackPanel detailPanel;
        private FrameworkElement navigationViewport;

        private readonly Dictionary<string, Border> categoryHeaders = new Dictionary<string, Border>();
        private readonly Dictionary<string, Border> cellBorders = new Dictionary<string, Border>();

        private CodexEntry selected;
        private string selectedCategory;
        private readonly HashSet<string> craftableProducts;

        // 跳转到合成表并定位到对应材料的配方。
        public event Action<string> OpenRecipeRequested;

        public ItemViewerPage()
        {
            root = new Grid { Background = Cream };
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(340) });
            root.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // 左栏面板。
            var leftPanelBorder = new Border
            {
                Background = PanelPink,
                CornerRadius = new CornerRadius(16),
                Margin = new Thickness(12, 16, 6, 16),
                Padding = new Thickness(10)
            };
            leftScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                PanningMode = PanningMode.VerticalOnly,
                CanContentScroll = false
            };
            leftPanel = new StackPanel();
            leftScroll.Content = leftPanel;
            leftPanelBorder.Child = leftScroll;
            Grid.SetColumn(leftPanelBorder, 0);
            root.Children.Add(leftPanelBorder);

            // 右栏详情面板。
            var rightPanelBorder = new Border
            {
                Background = Cream,
                CornerRadius = new CornerRadius(16),
                Margin = new Thickness(6, 16, 12, 16),
                Padding = new Thickness(16)
            };
            detailScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                CanContentScroll = false,
                PanningMode = PanningMode.VerticalOnly
            };
            detailPanel = new StackPanel();
            detailScroll.Content = detailPanel;
            rightPanelBorder.Child = detailScroll;
            Grid.SetColumn(rightPanelBorder, 1);
            root.Children.Add(rightPanelBorder);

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
            leftScroll.PreviewMouseWheel += delegate (object sender, MouseWheelEventArgs e)
            {
                if (ScrollByWheel(leftScroll, e.Delta)) e.Handled = true;
            };
            detailScroll.PreviewMouseWheel += delegate (object sender, MouseWheelEventArgs e)
            {
                if (ScrollByWheel(detailScroll, e.Delta)) e.Handled = true;
            };

            BuildLeft();
            var firstCategory = categoryHeaders.Keys.FirstOrDefault();
            if (firstCategory != null) SelectCategory(firstCategory);
        }

        public ScrollViewer Scroll { get { return leftScroll; } }

        private static Brush B(string hex)
        {
            var color = (Color)ColorConverter.ConvertFromString(hex);
            return new SolidColorBrush(color);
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
                leftScroll.MaxHeight = viewportHeight;
                detailScroll.MaxHeight = viewportHeight;
            }
        }

        // 左栏：按图鉴数据首次出现的分类顺序分组，每组一个标题条 + 图标网格。
        private void BuildLeft()
        {
            leftPanel.Children.Clear();
            categoryHeaders.Clear();
            cellBorders.Clear();

            var categories = CodexData.Entries.Select(e => e.CatZh).Distinct().ToList();
            foreach (var cat in categories)
            {
                var entries = CodexData.Entries.Where(e => e.CatZh == cat).ToList();

                // 分类标题条：游戏居中的米粉横条。
                var titleText = new TextBlock
                {
                    Text = cat + "  ·  " + entries.Count,
                    FontSize = 13,
                    FontWeight = FontWeights.SemiBold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    TextAlignment = TextAlignment.Center,
                    Foreground = TextDark
                };
                var header = new Border
                {
                    Background = GroupPink,
                    CornerRadius = new CornerRadius(10),
                    Padding = new Thickness(12, 8, 12, 8),
                    Margin = new Thickness(0, 0, 0, 10),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Child = titleText
                };
                categoryHeaders[cat] = header;
                leftPanel.Children.Add(header);

                var wrap = new WrapPanel { Margin = new Thickness(2, 0, 2, 14) };
                foreach (var entry in entries)
                {
                    var cell = BuildCell(entry);
                    cellBorders[entry.Key] = cell;
                    wrap.Children.Add(cell);
                }
                leftPanel.Children.Add(wrap);
            }
        }

        // 方形图标格：图标居中，点击选中并在右栏展示详情。
        private Border BuildCell(CodexEntry entry)
        {
            var icon = LoadIcon(entry.Icon);
            FrameworkElement iconBox = icon != null
                ? new Image { Width = 42, Height = 42, Source = icon, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
                : BuildPlaceholder(42);

            var cell = new Border
            {
                Width = 64,
                Height = 64,
                CornerRadius = new CornerRadius(12),
                Margin = new Thickness(4),
                Padding = new Thickness(6),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Background = GroupPink,
                BorderThickness = new Thickness(1.5),
                BorderBrush = BorderBrown,
                Child = iconBox,
                Cursor = System.Windows.Input.Cursors.Hand,
                Tag = entry,
                ToolTip = entry.Zh
            };
            var captured = entry;
            cell.MouseLeftButtonUp += delegate { SelectEntry(captured); };
            return cell;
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

        // 从主页/侧栏跳转：切换到指定分类并选中其第一个条目，同时把该分组滚动到可视区。
        public void SelectCategory(string catZh)
        {
            if (!categoryHeaders.TryGetValue(catZh, out var header)) return;

            selectedCategory = catZh;
            header.BringIntoView();

            var first = CodexData.Entries.FirstOrDefault(e => e.CatZh == catZh);
            if (first != null) SelectEntry(first);
        }

        private void SelectEntry(CodexEntry entry)
        {
            var sameEntry = selected != null && ReferenceEquals(selected, entry);
            selected = entry;
            selectedCategory = entry.CatZh;

            foreach (var kv in cellBorders)
            {
                kv.Value.Background = GroupPink;
                kv.Value.BorderBrush = BorderBrown;
            }
            if (cellBorders.TryGetValue(entry.Key, out var cell))
            {
                cell.Background = CardPink;
                cell.BorderBrush = SelectedPink;
            }

            if (sameEntry) return;
            RenderDetail(entry);
        }

        private void RenderDetail(CodexEntry entry)
        {
            detailPanel.Children.Clear();

            // 1) 头部紫条：徽章圆 + 元素名 + 分类标签（与下方描述卡连成一体）。
            var headGrid = new Grid();
            headGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            headGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var badge = new Border
            {
                Width = 46,
                Height = 46,
                CornerRadius = new CornerRadius(23),
                Background = BadgeDark,
                Margin = new Thickness(0, 0, 14, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new Image { Width = 28, Height = 28, Source = LoadIcon(entry.Icon), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }
            };
            Grid.SetColumn(badge, 0);

            var name = new TextBlock
            {
                Text = entry.Zh,
                FontWeight = FontWeights.SemiBold,
                FontSize = 22,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = TextOnDark
            };
            Grid.SetColumn(name, 1);

            var categoryTag = new TextBlock
            {
                Text = entry.CatZh,
                FontSize = 14,
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = TextOnDark,
                Margin = new Thickness(12, 0, 0, 0)
            };
            Grid.SetColumn(categoryTag, 2);

            headGrid.Children.Add(badge);
            headGrid.Children.Add(name);
            headGrid.Children.Add(categoryTag);

            var headBar = new Border
            {
                Background = HeadPurple,
                CornerRadius = new CornerRadius(16, 16, 0, 0),
                Padding = new Thickness(16, 14, 16, 14),
                Child = headGrid
            };
            detailPanel.Children.Add(headBar);

            // 2) 描述深紫卡：立绘 + 白色风味描述。
            var descGrid = new Grid();
            descGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            descGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var hero = new Image
            {
                Width = 84,
                Height = 84,
                Source = LoadIcon(entry.Icon),
                Margin = new Thickness(0, 0, 18, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(hero, 0);

            var descBody = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            if (!string.IsNullOrEmpty(entry.En))
            {
                var en = new TextBlock
                {
                    Text = entry.En,
                    FontSize = 12,
                    Margin = new Thickness(0, 0, 0, 6),
                    Foreground = TextOnDark,
                    Opacity = 0.75
                };
                descBody.Children.Add(en);
            }
            if (!string.IsNullOrEmpty(entry.Desc))
            {
                var desc = new TextBlock
                {
                    Text = entry.Desc,
                    FontSize = 13,
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight = 20,
                    Foreground = TextOnDark
                };
                descBody.Children.Add(desc);
            }
            Grid.SetColumn(descBody, 1);
            descGrid.Children.Add(hero);
            descGrid.Children.Add(descBody);

            var descCard = new Border
            {
                Background = DescPurple,
                CornerRadius = new CornerRadius(0, 0, 16, 16),
                Padding = new Thickness(16, 16, 16, 16),
                Margin = new Thickness(0, 1, 0, 0),
                Child = descGrid
            };
            detailPanel.Children.Add(descCard);

            // 3) 数值条：售价 / 复杂度 / 重力。
            if (BlockProperties.TryGet(entry.Zh, out var info))
            {
                var valueGrid = new Grid();
                valueGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                valueGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var leftMeta = new WrapPanel { VerticalAlignment = VerticalAlignment.Center };
                if (info.Money > 0) leftMeta.Children.Add(BuildMetaTag("售价 " + info.Money + " 金币"));
                if (!string.IsNullOrEmpty(info.Complexity)) leftMeta.Children.Add(BuildMetaTag("复杂度 " + info.Complexity));
                Grid.SetColumn(leftMeta, 0);

                var rightMeta = new TextBlock
                {
                    Text = string.IsNullOrEmpty(info.Gravity) ? entry.IsMachine ? "机器" : "元素" : info.Gravity,
                    FontSize = 13,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = TextDark
                };
                Grid.SetColumn(rightMeta, 1);

                valueGrid.Children.Add(leftMeta);
                valueGrid.Children.Add(rightMeta);

                var valueBar = new Border
                {
                    Background = ValueLav,
                    CornerRadius = new CornerRadius(12),
                    Padding = new Thickness(14, 10, 14, 10),
                    Margin = new Thickness(0, 14, 0, 0),
                    Child = valueGrid
                };
                detailPanel.Children.Add(valueBar);
            }

            // 4) 属性区：紫色分区胶囊 + 浅米粉属性卡。
            if (info != null && info.Tags.Count > 0)
            {
                detailPanel.Children.Add(BuildCapsule("属性"));
                foreach (var tag in info.Tags)
                {
                    detailPanel.Children.Add(BuildPropCard(tag));
                }
            }

            // 5) 配方区：合成此材料 / 作为原料。
            var produced = RecipeIndex.ProducedBy(entry.Zh);
            var used = RecipeIndex.UsedIn(entry.Zh);
            if (produced.Count > 0)
            {
                detailPanel.Children.Add(BuildCapsule("配方"));
                foreach (var recipe in produced) detailPanel.Children.Add(GameRecipeCard(recipe, true));
            }
            if (used.Count > 0)
            {
                detailPanel.Children.Add(BuildCapsule("作为原料"));
                foreach (var recipe in used) detailPanel.Children.Add(GameRecipeCard(recipe, false));
            }

            // 可合成材料提供“查看合成表”入口；机器与通用方块不提供。
            if (craftableProducts.Contains(entry.Zh))
            {
                var captured = entry;
                var link = UiButtonHelper.Primary("查看合成表", () => OpenRecipeRequested?.Invoke(captured.Zh));
                link.Margin = new Thickness(0, 14, 0, 0);
                link.HorizontalAlignment = HorizontalAlignment.Left;
                detailPanel.Children.Add(link);
            }
        }

        // 紫色分区胶囊，白字左对齐。
        private Border BuildCapsule(string text)
        {
            var label = new TextBlock { Text = text, FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = TextOnDark };
            var capsule = new Border
            {
                Background = CapsulePur,
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(14, 6, 14, 6),
                Margin = new Thickness(0, 18, 0, 10),
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = label
            };
            return capsule;
        }

        private Border BuildMetaTag(string text)
        {
            var label = new TextBlock { Text = text, FontSize = 13, Foreground = TextDark };
            var tag = new Border
            {
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 3, 10, 3),
                Margin = new Thickness(0, 0, 8, 0),
                Child = label
            };
            return tag;
        }

        // 属性卡：左侧圆形图标底 + 右侧属性名（紫红粗体）与说明（深棕）。
        private Border BuildPropCard(BlockPropTag tag)
        {
            var iconCircle = new Border
            {
                Width = 40,
                Height = 40,
                CornerRadius = new CornerRadius(20),
                Background = GroupPink,
                Margin = new Thickness(0, 0, 14, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock
                {
                    Text = "◆",
                    FontSize = 16,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = TextAccent
                }
            };

            var textStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var name = new TextBlock
            {
                Text = tag.Name,
                FontWeight = FontWeights.SemiBold,
                FontSize = 13.5,
                Foreground = TextAccent
            };
            textStack.Children.Add(name);
            if (!string.IsNullOrEmpty(tag.Desc))
            {
                var desc = new TextBlock
                {
                    Text = tag.Desc,
                    FontSize = 12.5,
                    TextWrapping = TextWrapping.Wrap,
                    LineHeight = 18,
                    Margin = new Thickness(0, 3, 0, 0),
                    Foreground = TextBrown
                };
                textStack.Children.Add(desc);
            }

            var row = new Grid();
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            Grid.SetColumn(iconCircle, 0);
            Grid.SetColumn(textStack, 1);
            row.Children.Add(iconCircle);
            row.Children.Add(textStack);

            var card = new Border
            {
                Background = CardPink,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 12, 14, 12),
                Margin = new Thickness(0, 0, 0, 10),
                Child = row
            };
            return card;
        }

        // 配方卡：浅米粉圆角，完整原料 + 箭头 + 产物排版，对齐合成表页与游戏图鉴。
        private Border GameRecipeCard(RecipeView recipe, bool produced)
        {
            var stack = new StackPanel();

            var top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var ingRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            for (var i = 0; i < recipe.Ingredients.Count; i++)
            {
                if (i > 0)
                {
                    ingRow.Children.Add(new TextBlock
                    {
                        Text = "+",
                        FontSize = 16,
                        Margin = new Thickness(0, 0, 8, 0),
                        VerticalAlignment = VerticalAlignment.Center,
                        Foreground = TextBrown
                    });
                }
                ingRow.Children.Add(BuildIngredientTile(recipe.Ingredients[i]));
            }
            Grid.SetColumn(ingRow, 0);

            var arrow = new TextBlock
            {
                Text = "→",
                FontSize = 18,
                Margin = new Thickness(8, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Foreground = TextAccent
            };
            Grid.SetColumn(arrow, 1);

            var product = BuildProductTile(recipe);
            Grid.SetColumn(product, 2);
            top.Children.Add(ingRow);
            top.Children.Add(arrow);
            top.Children.Add(product);
            stack.Children.Add(top);

            if (!string.IsNullOrEmpty(recipe.ByproductZh))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = "副产物：" + recipe.ByproductZh,
                    FontSize = 12,
                    Margin = new Thickness(0, 6, 0, 0),
                    Foreground = TextBrown
                });
            }

            if (!string.IsNullOrEmpty(recipe.Type))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = recipe.Type,
                    FontSize = 11,
                    Margin = new Thickness(0, 6, 0, 0),
                    Foreground = TextBrown
                });
            }

            var card = new Border
            {
                Background = CardPink,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(14, 14, 14, 14),
                Margin = new Thickness(0, 0, 0, 10),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = RecipeIndex.CardWidthFor(recipe.Ingredients.Count),
                Child = stack
            };
            return card;
        }

        private StackPanel BuildIngredientTile(RecipeIngredientView ing)
        {
            var tile = new StackPanel { Width = 80, Margin = new Thickness(0, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            var displayName = ing.Kind == "block" ? ing.Zh : ing.Label;

            if (ing.Kind == "block")
            {
                var icon = LoadRecipeIcon(ing.Icon);
                if (icon != null)
                {
                    tile.Children.Add(new Image
                    {
                        Width = 40,
                        Height = 40,
                        Source = icon,
                        Margin = new Thickness(0, 0, 0, 4),
                        HorizontalAlignment = HorizontalAlignment.Center
                    });
                }
                else
                {
                    tile.Children.Add(BuildRecipePlaceholder(40));
                }
            }
            else if (ing.Kind == "color")
            {
                tile.Children.Add(BuildColorSwatch(40, ing.Label));
            }
            else
            {
                tile.Children.Add(BuildRecipePlaceholder(40, ing.Label));
            }

            var name = new TextBlock
            {
                Text = ing.Qty > 1 ? displayName + " ×" + ing.Qty : displayName,
                FontSize = 12,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Foreground = TextDark
            };
            tile.Children.Add(name);
            return tile;
        }

        private StackPanel BuildProductTile(RecipeView recipe)
        {
            var tile = new StackPanel { HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Center, MinWidth = 96 };
            var icon = LoadRecipeIcon(recipe.ProductIcon);
            if (icon != null)
            {
                tile.Children.Add(new Image
                {
                    Width = 48,
                    Height = 48,
                    Source = icon,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
            }
            else
            {
                tile.Children.Add(BuildRecipePlaceholder(48));
            }
            var name = new TextBlock
            {
                Text = recipe.ProductZh,
                FontWeight = FontWeights.SemiBold,
                FontSize = 13,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Foreground = TextDark
            };
            tile.Children.Add(name);
            return tile;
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
                BorderBrush = new SolidColorBrush(Color.FromArgb(60, 169, 126, 107)),
                Background = GroupPink
            };
            if (label != null && ColorSwatches.TryGetValue(label, out var swatch))
            {
                box.Background = new SolidColorBrush(swatch);
            }
            return box;
        }

        private Border BuildRecipePlaceholder(int size, string label = null)
        {
            var box = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(6),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 4),
                Background = GroupPink
            };
            if (!string.IsNullOrEmpty(label))
            {
                box.Child = new TextBlock
                {
                    Text = label,
                    FontSize = 10,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = TextBrown
                };
            }
            return box;
        }

        private Border BuildPlaceholder(int size)
        {
            var box = new Border
            {
                Width = size,
                Height = size,
                CornerRadius = new CornerRadius(6),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            box.Background = GroupPink;
            return box;
        }

        private static BitmapSource LoadIcon(string name) => IconCache.Codex(name);
        private static BitmapSource LoadRecipeIcon(string name) => IconCache.Recipe(name);

        // 与合成表页共用同一套滚轮滚动逻辑。
        internal bool ScrollByWheel(ScrollViewer scroll, int delta)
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
