using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TextBlock = System.Windows.Controls.TextBlock;
using Image = System.Windows.Controls.Image;

namespace FactoryToolbox
{
    // 配方双向索引：按产物名 / 原料名检索全部相关配方，产物按图鉴（CodexData 条目）顺序排列。
    public static class RecipeIndex
    {
        private static readonly Dictionary<string, List<RecipeView>> _produced = new Dictionary<string, List<RecipeView>>();
        private static readonly Dictionary<string, List<RecipeView>> _used = new Dictionary<string, List<RecipeView>>();
        private static readonly Dictionary<string, int> _order = new Dictionary<string, int>();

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

        static RecipeIndex()
        {
            foreach (var entry in CodexData.Entries)
            {
                if (!_order.ContainsKey(entry.Zh)) _order[entry.Zh] = _order.Count;
            }

            foreach (var group in RecipeData.Groups)
            {
                foreach (var recipe in group.Items)
                {
                    Add(_produced, recipe.ProductZh, recipe);
                    foreach (var ingredient in recipe.Ingredients)
                    {
                        if (ingredient.Kind == "block") Add(_used, ingredient.Zh, recipe);
                    }
                }
            }

            foreach (var list in _produced.Values) list.Sort(CompareByProduct);
            foreach (var list in _used.Values) list.Sort(CompareByProduct);
        }

        private static void Add(Dictionary<string, List<RecipeView>> map, string zh, RecipeView recipe)
        {
            if (string.IsNullOrEmpty(zh)) return;
            if (!map.TryGetValue(zh, out var list))
            {
                list = new List<RecipeView>();
                map[zh] = list;
            }
            list.Add(recipe);
        }

        private static int CompareByProduct(RecipeView a, RecipeView b)
        {
            int oa = _order.TryGetValue(a.ProductZh, out var xa) ? xa : int.MaxValue;
            int ob = _order.TryGetValue(b.ProductZh, out var yb) ? yb : int.MaxValue;
            return oa.CompareTo(ob);
        }

        public static List<RecipeView> ProducedBy(string zh) =>
            _produced.TryGetValue(zh ?? string.Empty, out var list) ? list : new List<RecipeView>();

        public static List<RecipeView> UsedIn(string zh) =>
            _used.TryGetValue(zh ?? string.Empty, out var list) ? list : new List<RecipeView>();

        public static BitmapSource LoadRecipeIcon(string name) => IconCache.Recipe(name);

        // 配方卡片基准宽度：以三种材料合成一种材料的卡片为准，二合一卡片保持相同宽度。
        public const double CardWidth = 480;

        // 按原料数量计算卡片宽度：三合一及以内用基准宽度；四合一及以上按材料数量放宽，原料行保持单行。
        // 槽位（实测）：原料格 90；加号 20；产物格 98；箭头 18；卡片内边距 24；余量 16。
        public static double CardWidthFor(int ingredientCount)
        {
            if (ingredientCount <= 3) return CardWidth;
            return ingredientCount * 90 + (ingredientCount - 1) * 20 + 98 + 18 + 24 + 16;
        }

        // 详情页静态配方卡片：原料 + 箭头 + 产物，不携带点击跳转（点击行为由列表页负责）。
        public static Border BuildRecipeCard(RecipeView recipe)
        {
            var card = new Border
            {
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 10),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = CardWidthFor(recipe.Ingredients.Count)
            };
            card.SetResourceReference(Border.BackgroundProperty, "SolidBackgroundFillColorSecondaryBrush");

            var stack = new StackPanel();
            var top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var ingRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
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
                    ingRow.Children.Add(plus);
                }
                ingRow.Children.Add(BuildIngredientTile(recipe.Ingredients[i]));
            }
            Grid.SetColumn(ingRow, 0);

            var arrow = new TextBlock
            {
                Text = "→",
                FontSize = 18,
                Margin = new Thickness(8, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            arrow.SetResourceReference(TextBlock.ForegroundProperty, "TextFillColorTertiaryBrush");
            Grid.SetColumn(arrow, 1);

            var product = BuildProductTile(recipe);
            Grid.SetColumn(product, 2);

            top.Children.Add(ingRow);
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

        private static StackPanel BuildIngredientTile(RecipeIngredientView ing)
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
            return tile;
        }

        private static StackPanel BuildProductTile(RecipeView recipe)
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
            return tile;
        }

        private static Border BuildColorSwatch(int size, string label)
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

        private static Border BuildPlaceholder(int size, string label = null)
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
                box.Child = new TextBlock
                {
                    Text = label,
                    FontSize = 10,
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextWrapping = TextWrapping.Wrap
                };
            }
            return box;
        }
    }
}
