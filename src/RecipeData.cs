namespace FactoryToolbox
{
    public sealed class RecipeIngredientView
    {
        public string Kind;
        public string Zh;
        public string Label;
        public string Icon;
        public int Qty;
    }

    public sealed class RecipeView
    {
        public string Type;
        public string ProductZh;
        public string ProductIcon;
        public string ByproductZh;
        public string ByproductIcon;
        public System.Collections.Generic.List<RecipeIngredientView> Ingredients;
    }

    public sealed class RecipeGroup
    {
        public string Key;
        public string Title;
        public string Desc;
        public System.Collections.Generic.List<RecipeView> Items;
    }

    public static class RecipeData
    {
        public static readonly System.Collections.Generic.List<RecipeGroup> Groups = new System.Collections.Generic.List<RecipeGroup>
        {
            new RecipeGroup {
                Key = "base", Title = "基础元素与发块机", Desc = "火、水、土、气四种基础元素由对应发块机持续生成，是全部合成的起点。",
                Items = new System.Collections.Generic.List<RecipeView> {
                    new RecipeView {
                        Type = "气发块机", ProductZh = "气", ProductIcon = "ic_001.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "气发块机", Icon = "ic_002.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "土发块机", ProductZh = "土", ProductIcon = "ic_003.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "土发块机", Icon = "ic_004.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "火发块机", ProductZh = "火", ProductIcon = "ic_005.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "火发块机", Icon = "ic_006.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "水发块机", ProductZh = "水", ProductIcon = "ic_007.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "水发块机", Icon = "ic_008.png", Qty = 1 } }
                    },
                }
            },
            new RecipeGroup {
                Key = "combine", Title = "组合机合成", Desc = "在组合机中按配方投入原料（方块、特定颜色或特定属性）得到产物。",
                Items = new System.Collections.Generic.List<RecipeView> {
                    new RecipeView {
                        Type = "组合机", ProductZh = "酸", ProductIcon = "ic_009.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "气泡水", Icon = "ic_010.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "烟雾", Icon = "ic_011.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "反物质", ProductIcon = "ic_012.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "光", Icon = "ic_013.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "黑暗", Icon = "ic_014.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "熵", Icon = "ic_015.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "铜", ProductIcon = "ic_016.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "陨石", Icon = "ic_017.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黑暗", ProductIcon = "ic_014.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "color", Label = "黑色", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "灰尘", ProductIcon = "ic_020.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "土", Icon = "ic_003.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "气", Icon = "ic_001.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "气泡水", ProductIcon = "ic_010.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "水", Icon = "ic_007.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "气", Icon = "ic_001.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "金", ProductIcon = "ic_021.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "银", Icon = "ic_022.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "黄焰", Icon = "ic_023.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "铁", ProductIcon = "ic_024.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "铜", Icon = "ic_016.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "熔岩", ProductIcon = "ic_025.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "土", Icon = "ic_003.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "光", ProductIcon = "ic_013.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "color", Label = "白色", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "魔法", ProductIcon = "ic_019.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "原始元素", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "以太", Icon = "ic_026.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "石油", ProductIcon = "ic_027.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "木头", Icon = "ic_028.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "土", Icon = "ic_003.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "等离子体", ProductIcon = "ic_030.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "燃烧", Qty = 4 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黑色石英", ProductIcon = "ic_031.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "黑色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "蓝色石英", ProductIcon = "ic_033.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "蓝色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "棕色石英", ProductIcon = "ic_034.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "棕色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "绿色石英", ProductIcon = "ic_035.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "绿色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "灰色石英", ProductIcon = "ic_036.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "灰色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "橙色石英", ProductIcon = "ic_037.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "橙色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "粉色石英", ProductIcon = "ic_038.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "粉色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "紫色石英", ProductIcon = "ic_039.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "紫色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "红色石英", ProductIcon = "ic_040.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "红色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "白色石英", ProductIcon = "ic_041.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "白色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黄色石英", ProductIcon = "ic_042.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "黄色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "石英", ProductIcon = "ic_043.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "石英", ProductIcon = "ic_043.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "任意颜色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "彩虹组合", ProductZh = "彩虹", ProductIcon = "ic_044.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "color", Label = "任意颜色", Qty = 7 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "红宝石", ProductIcon = "ic_045.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "陨石", Icon = "ic_017.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "沙子", ProductIcon = "ic_032.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石头", Icon = "ic_047.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "气", Icon = "ic_001.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "沙子", ProductIcon = "ic_032.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石头", Icon = "ic_047.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "水", Icon = "ic_007.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "银", ProductIcon = "ic_022.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "铁", Icon = "ic_024.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "黄焰", Icon = "ic_023.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "烟雾", ProductIcon = "ic_011.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "气", Icon = "ic_001.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "蒸汽", ProductIcon = "ic_048.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "水", Icon = "ic_007.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "石头", ProductIcon = "ic_047.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "熔岩", Icon = "ic_025.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "气", Icon = "ic_001.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "木头", ProductIcon = "ic_028.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "水", Icon = "ic_007.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "土", Icon = "ic_003.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "冰", ProductIcon = "ic_049.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "水", Icon = "ic_007.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "以太", Icon = "ic_026.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "白焰", ProductIcon = "ic_050.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "冰", Icon = "ic_049.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "星辉石", ProductIcon = "ic_051.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "光", Icon = "ic_013.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "黑曜石", Icon = "ic_052.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "幽影石", ProductIcon = "ic_053.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黑暗", Icon = "ic_014.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "黑曜石", Icon = "ic_052.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黑玉", ProductIcon = "ic_054.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "蓝宝石", ProductIcon = "ic_055.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黑曜石", Icon = "ic_052.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "琥珀", ProductIcon = "ic_056.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "木头", Icon = "ic_028.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "绿宝石", ProductIcon = "ic_057.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "无球粒陨石", Icon = "ic_058.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "珍珠", ProductIcon = "ic_059.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灰尘", Icon = "ic_020.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "珊瑚", ProductIcon = "ic_060.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "沙子", Icon = "ic_032.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "尖晶石", ProductIcon = "ic_061.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "陨石", Icon = "ic_017.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "紫水晶", ProductIcon = "ic_062.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黑曜石", Icon = "ic_052.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "钻石", ProductIcon = "ic_063.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石头", Icon = "ic_047.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "托帕石", ProductIcon = "ic_064.png",
                        ByproductZh = "灰尘", ByproductIcon = "ic_020.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "无球粒陨石", Icon = "ic_058.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "灵魂", ProductIcon = "ic_065.png",
                        ByproductZh = "灵质", ByproductIcon = "ic_066.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "熵", Icon = "ic_015.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "血液", ProductIcon = "ic_067.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "气泡水", Icon = "ic_010.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "铁", Icon = "ic_024.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "塑料", ProductIcon = "ic_068.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "塑料", ProductIcon = "ic_068.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "任意颜色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黑色塑料", ProductIcon = "ic_069.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "黑色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "蓝色塑料", ProductIcon = "ic_070.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "蓝色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "棕色塑料", ProductIcon = "ic_071.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "棕色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "绿色塑料", ProductIcon = "ic_072.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "绿色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "灰色塑料", ProductIcon = "ic_073.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "灰色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "橙色塑料", ProductIcon = "ic_074.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "橙色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "粉色塑料", ProductIcon = "ic_075.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "粉色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "紫色塑料", ProductIcon = "ic_076.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "紫色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "红色塑料", ProductIcon = "ic_077.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "红色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "白色塑料", ProductIcon = "ic_078.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "白色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黄色塑料", ProductIcon = "ic_079.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "黄色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "白化剂", ProductIcon = "ic_080.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "万能溶剂", Icon = "ic_081.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "白色", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黑化剂", ProductIcon = "ic_082.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "万能溶剂", Icon = "ic_081.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "黑色", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "红化剂", ProductIcon = "ic_083.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "万能溶剂", Icon = "ic_081.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "红色", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黄水晶", ProductIcon = "ic_084.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "万能溶剂", Icon = "ic_081.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "黄色", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "三维物质", ProductIcon = "ic_085.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "X 物质", Icon = "ic_086.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "Y 物质", Icon = "ic_087.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "Z 物质", Icon = "ic_088.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "熵", Icon = "ic_015.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "阿达斯汀", ProductIcon = "ic_089.png",
                        ByproductZh = "宇宙噪声", ByproductIcon = "ic_090.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "宝石", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "星尘", Icon = "ic_091.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "彩虹石英", ProductZh = "彩虹石英", ProductIcon = "ic_092.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石英", Icon = "ic_043.png", Qty = 7 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "原初之熵", ProductIcon = "ic_093.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "等离子体", Icon = "ic_030.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "熵", Icon = "ic_015.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "原初幸运", ProductIcon = "ic_094.png",
                        ByproductZh = "宇宙噪声", ByproductIcon = "ic_090.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "等离子体", Icon = "ic_030.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "原初魔法", ProductIcon = "ic_095.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "等离子体", Icon = "ic_030.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "原初之时", ProductIcon = "ic_096.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "等离子体", Icon = "ic_030.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "玫瑰金", ProductIcon = "ic_097.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "金", Icon = "ic_021.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "铜", Icon = "ic_016.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "蓝焰", Icon = "ic_098.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "琥珀金", ProductIcon = "ic_099.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "金", Icon = "ic_021.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "银", Icon = "ic_022.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "蓝焰", Icon = "ic_098.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "大炼金术", ProductIcon = "ic_100.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "白化剂", Icon = "ic_080.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "黑化剂", Icon = "ic_082.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "红化剂", Icon = "ic_083.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "黄水晶", Icon = "ic_084.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "原恒星", ProductIcon = "ic_101.png",
                        ByproductZh = "宇宙噪声", ByproductIcon = "ic_090.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "阿达斯汀", Icon = "ic_089.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "星尘", Icon = "ic_091.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "运气", Icon = "ic_046.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "永恒碧玺", ProductIcon = "ic_102.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "彩虹石英", Icon = "ic_092.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "星尘", Icon = "ic_091.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "原初之时", Icon = "ic_096.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "幸运萤石", ProductIcon = "ic_103.png",
                        ByproductZh = "宇宙噪声", ByproductIcon = "ic_090.png",
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "彩虹石英", Icon = "ic_092.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "星尘", Icon = "ic_091.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "原初幸运", Icon = "ic_094.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "混沌铬铁矿", ProductIcon = "ic_104.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "彩虹石英", Icon = "ic_092.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "星尘", Icon = "ic_091.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "原初之熵", Icon = "ic_093.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "奥秘霰石", ProductIcon = "ic_105.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "彩虹石英", Icon = "ic_092.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "星尘", Icon = "ic_091.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "原初魔法", Icon = "ic_095.png", Qty = 3 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "超立方体", ProductIcon = "ic_106.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "三维物质", Icon = "ic_085.png", Qty = 4 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "疫毒薄雾", ProductIcon = "ic_107.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灵液", Icon = "ic_108.png", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "烟气", Icon = "ic_109.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "白色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "争战宝石", ProductIcon = "ic_110.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灵液", Icon = "ic_108.png", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "血液", Icon = "ic_067.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "红色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "饥饿之石", ProductIcon = "ic_111.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灵液", Icon = "ic_108.png", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "灰尘", Icon = "ic_020.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "黑色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "死亡金属", ProductIcon = "ic_112.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灵液", Icon = "ic_108.png", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "灵质", Icon = "ic_066.png", Qty = 1 }, new RecipeIngredientView { Kind = "color", Label = "绿色", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "X 物质", ProductIcon = "ic_086.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "color", Label = "红色", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "X 物质", ProductIcon = "ic_086.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "Y 物质", Icon = "ic_087.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "Z 物质", Icon = "ic_088.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "Y 物质", ProductIcon = "ic_087.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "color", Label = "绿色", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "Y 物质", ProductIcon = "ic_087.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "X 物质", Icon = "ic_086.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "Z 物质", Icon = "ic_088.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "Z 物质", ProductIcon = "ic_088.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "color", Label = "蓝色", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "时间", Icon = "ic_029.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "Z 物质", ProductIcon = "ic_088.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "X 物质", Icon = "ic_086.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "Y 物质", Icon = "ic_087.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "石头", ProductIcon = "ic_047.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "熔岩", Icon = "ic_025.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "水", Icon = "ic_007.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "奇异粒子", ProductZh = "奇异粒子", ProductIcon = "ic_113.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "color", Label = "任意颜色", Qty = 6 }, new RecipeIngredientView { Kind = "property", Label = "唯一", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "等离子体", ProductIcon = "ic_030.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "电", Icon = "ic_114.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "虚空", Icon = "ic_115.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "熵", Icon = "ic_015.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "白化剂", ProductIcon = "ic_080.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黑化剂", Icon = "ic_082.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "银", Icon = "ic_022.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黑化剂", ProductIcon = "ic_082.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "白化剂", Icon = "ic_080.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "铅", Icon = "ic_116.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "红化剂", ProductIcon = "ic_083.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黄水晶", Icon = "ic_084.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "铜", Icon = "ic_016.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "组合机", ProductZh = "黄水晶", ProductIcon = "ic_084.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "红化剂", Icon = "ic_083.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "金", Icon = "ic_021.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "魔法", Icon = "ic_019.png", Qty = 1 } }
                    },
                }
            },
            new RecipeGroup {
                Key = "fire", Title = "燃烧与火焰演化", Desc = "可燃物放置在燃烧源旁触发燃烧；火焰会逐级进化并改变颜色。",
                Items = new System.Collections.Generic.List<RecipeView> {
                    new RecipeView {
                        Type = "燃烧", ProductZh = "煤炭", ProductIcon = "ic_018.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "木头", Icon = "ic_028.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "火焰进化", ProductZh = "黄焰", ProductIcon = "ic_023.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "火焰进化", ProductZh = "蓝焰", ProductIcon = "ic_098.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黄焰", Icon = "ic_023.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "燃烧", ProductZh = "烟气", ProductIcon = "ic_109.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "血液", Icon = "ic_067.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "燃烧", ProductZh = "烟气", ProductIcon = "ic_109.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石油", Icon = "ic_027.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "燃烧", ProductZh = "烟气", ProductIcon = "ic_109.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "不溶", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "燃烧", ProductZh = "烟气", ProductIcon = "ic_109.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "塑料", Icon = "ic_068.png", Qty = 1 } }
                    },
                }
            },
            new RecipeGroup {
                Key = "react", Title = "冷却 · 熔融 · 溶解 · 腐化", Desc = "冷却、熔融、溶解金属以及腐化吸收等相邻反应。",
                Items = new System.Collections.Generic.List<RecipeView> {
                    new RecipeView {
                        Type = "溶解", ProductZh = "电", ProductIcon = "ic_114.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "金属", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "酸", Icon = "ic_009.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "冷却", ProductZh = "熵", ProductIcon = "ic_015.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "火", Icon = "ic_005.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "冷却", ProductZh = "黑曜石", ProductIcon = "ic_052.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "熔岩", Icon = "ic_025.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "冷却", ProductZh = "灰焰", ProductIcon = "ic_117.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "白焰", Icon = "ic_050.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "冷却", ProductZh = "黑焰", ProductIcon = "ic_118.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灰焰", Icon = "ic_117.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "腐化吸收", ProductZh = "瘴气", ProductIcon = "ic_119.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "血液", Icon = "ic_067.png", Qty = 5 }, new RecipeIngredientView { Kind = "block", Zh = "灵魂", Icon = "ic_065.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "腐化吸收", ProductZh = "灵液", ProductIcon = "ic_108.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "瘴气", Icon = "ic_119.png", Qty = 5 }, new RecipeIngredientView { Kind = "block", Zh = "灵魂", Icon = "ic_065.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "溶解", ProductZh = "万能溶剂", ProductIcon = "ic_081.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "水银", Icon = "ic_120.png", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "酸", Icon = "ic_009.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "融化", ProductZh = "水", ProductIcon = "ic_007.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "冰", Icon = "ic_049.png", Qty = 1 }, new RecipeIngredientView { Kind = "property", Label = "燃烧", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "冷却", ProductZh = "火", ProductIcon = "ic_005.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黄焰", Icon = "ic_023.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "冷却", ProductZh = "黄焰", ProductIcon = "ic_023.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "蓝焰", Icon = "ic_098.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "冷却", ProductZh = "白焰", ProductIcon = "ic_050.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黑焰", Icon = "ic_118.png", Qty = 1 } }
                    },
                }
            },
            new RecipeGroup {
                Key = "celestial", Title = "天体与陨石反应", Desc = "下落、天体撞击、轨迹、虚空、黑洞与天体相关的特殊产物。",
                Items = new System.Collections.Generic.List<RecipeView> {
                    new RecipeView {
                        Type = "黑洞", ProductZh = "黑洞", ProductIcon = "ic_121.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "反物质", Icon = "ic_012.png", Qty = 9 } }
                    },
                    new RecipeView {
                        Type = "上升", ProductZh = "以太", ProductIcon = "ic_026.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "上浮", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "天体撞击", ProductZh = "运气", ProductIcon = "ic_046.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "气", Icon = "ic_001.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "快速移动", ProductZh = "水银", ProductIcon = "ic_120.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "银", Icon = "ic_022.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "天体撞击", ProductZh = "陨石", ProductIcon = "ic_017.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "土", Icon = "ic_003.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "下落", ProductZh = "流星", ProductIcon = "ic_122.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "沉重", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "静置", ProductZh = "时间", ProductIcon = "ic_029.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "以太", Icon = "ic_026.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "虚空", ProductZh = "虚空", ProductIcon = "ic_115.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "any", Label = "任意方块", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "下落", ProductZh = "彗星", ProductIcon = "ic_123.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "冰", Icon = "ic_049.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "轨迹", ProductZh = "星尘", ProductIcon = "ic_091.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "彗星", Icon = "ic_123.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "天体撞击", ProductZh = "无球粒陨石", ProductIcon = "ic_058.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "水", Icon = "ic_007.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "宝石粉尘", ProductZh = "灰尘", ProductIcon = "ic_020.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "宝石", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "幸运副产物", ProductZh = "灵质", ProductIcon = "ic_066.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灵魂", Icon = "ic_065.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "幸运副产物", ProductZh = "宇宙噪声", ProductIcon = "ic_090.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "原初幸运", Icon = "ic_094.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "阿达斯汀", Icon = "ic_089.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "幸运萤石", Icon = "ic_103.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "原恒星", Icon = "ic_101.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "类星体", ProductZh = "类星体", ProductIcon = "ic_124.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黑洞", Icon = "ic_121.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "任意元素", Icon = "ic_125.png", Qty = 1 } }
                    },
                }
            },
            new RecipeGroup {
                Key = "recycle", Title = "回收与破坏", Desc = "回收机回收既有材料；破坏方块时概率产出对应材料。",
                Items = new System.Collections.Generic.List<RecipeView> {
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "铅", ProductIcon = "ic_116.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "无球粒陨石", Icon = "ic_058.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "铜", ProductIcon = "ic_016.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "无球粒陨石", Icon = "ic_058.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "铁", ProductIcon = "ic_024.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "无球粒陨石", Icon = "ic_058.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "银", ProductIcon = "ic_022.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "无球粒陨石", Icon = "ic_058.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "金", ProductIcon = "ic_021.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "无球粒陨石", Icon = "ic_058.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "黑玉", ProductIcon = "ic_054.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "蓝宝石", ProductIcon = "ic_055.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "琥珀", ProductIcon = "ic_056.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "绿宝石", ProductIcon = "ic_057.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "珍珠", ProductIcon = "ic_059.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "珊瑚", ProductIcon = "ic_060.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "尖晶石", ProductIcon = "ic_061.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "紫水晶", ProductIcon = "ic_062.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "红宝石", ProductIcon = "ic_045.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "钻石", ProductIcon = "ic_063.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "破坏产出", ProductZh = "托帕石", ProductIcon = "ic_064.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "晶洞", Icon = "ic_126.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "晶洞", ProductIcon = "ic_126.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灰尘", Icon = "ic_020.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "石油", ProductIcon = "ic_027.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "烟气", Icon = "ic_109.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "星尘", ProductIcon = "ic_091.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "宇宙噪声", Icon = "ic_090.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "铜", ProductIcon = "ic_016.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "铅", Icon = "ic_116.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "铁", ProductIcon = "ic_024.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "血液", Icon = "ic_067.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "灵魂", ProductIcon = "ic_065.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "灵质", Icon = "ic_066.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "石英", ProductIcon = "ic_043.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "石英", Icon = "ic_043.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "塑料", ProductIcon = "ic_068.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "塑料", Icon = "ic_068.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "回收机", ProductZh = "黄焰", ProductIcon = "ic_023.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "煤炭", Icon = "ic_018.png", Qty = 1 } }
                    },
                }
            },
            new RecipeGroup {
                Key = "legendary", Title = "传奇与高阶仪式", Desc = "高阶元素与传奇方块通过仪式、转化或挑战获得的最终配方。",
                Items = new System.Collections.Generic.List<RecipeView> {
                    new RecipeView {
                        Type = "永恒方块", ProductZh = "永恒火焰", ProductIcon = "ic_127.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "蓝焰", Icon = "ic_098.png", Qty = 8 }, new RecipeIngredientView { Kind = "block", Zh = "星辉石", Icon = "ic_051.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "永恒方块", ProductZh = "永恒寒冰", ProductIcon = "ic_128.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "黑焰", Icon = "ic_118.png", Qty = 8 }, new RecipeIngredientView { Kind = "block", Zh = "幽影石", Icon = "ic_053.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "永恒以太", ProductZh = "永恒以太", ProductIcon = "ic_129.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "蓝焰", Icon = "ic_098.png", Qty = 4 }, new RecipeIngredientView { Kind = "block", Zh = "黑焰", Icon = "ic_118.png", Qty = 4 }, new RecipeIngredientView { Kind = "block", Zh = "星辉石", Icon = "ic_051.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "永恒以太", ProductZh = "永恒以太", ProductIcon = "ic_129.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "蓝焰", Icon = "ic_098.png", Qty = 4 }, new RecipeIngredientView { Kind = "block", Zh = "黑焰", Icon = "ic_118.png", Qty = 4 }, new RecipeIngredientView { Kind = "block", Zh = "幽影石", Icon = "ic_053.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "奇异物质", ProductZh = "奇异物质", ProductIcon = "ic_130.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "奇异粒子", Icon = "ic_113.png", Qty = 1 }, new RecipeIngredientView { Kind = "any", Label = "任意方块", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "奇异星", ProductZh = "奇异星", ProductIcon = "ic_131.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "奇异物质", Icon = "ic_130.png", Qty = 1 }, new RecipeIngredientView { Kind = "any", Label = "任意方块", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "第五元素仪式", ProductZh = "第五元素", ProductIcon = "ic_132.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "property", Label = "炼金精华", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "大炼金术", Icon = "ic_100.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "魔石仪式", ProductZh = "魔石", ProductIcon = "ic_133.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "永恒火焰", Icon = "ic_127.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "永恒寒冰", Icon = "ic_128.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "永恒以太", Icon = "ic_129.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "星辉石", Icon = "ic_051.png", Qty = 2 }, new RecipeIngredientView { Kind = "block", Zh = "幽影石", Icon = "ic_053.png", Qty = 2 } }
                    },
                    new RecipeView {
                        Type = "幸运星仪式", ProductZh = "幸运星", ProductIcon = "ic_134.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "原恒星", Icon = "ic_101.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "阿达斯汀", Icon = "ic_089.png", Qty = 5 } }
                    },
                    new RecipeView {
                        Type = "超方块", ProductZh = "超方块", ProductIcon = "ic_135.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "超立方体", Icon = "ic_106.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "三维物质", Icon = "ic_085.png", Qty = 4 } }
                    },
                    new RecipeView {
                        Type = "无限宝石", ProductZh = "无限宝石", ProductIcon = "ic_136.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "永恒碧玺", Icon = "ic_102.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "幸运萤石", Icon = "ic_103.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "混沌铬铁矿", Icon = "ic_104.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "奥秘霰石", Icon = "ic_105.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "虚无仪式", ProductZh = "虚无", ProductIcon = "ic_137.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "疫毒薄雾", Icon = "ic_107.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "争战宝石", Icon = "ic_110.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "饥饿之石", Icon = "ic_111.png", Qty = 1 }, new RecipeIngredientView { Kind = "block", Zh = "死亡金属", Icon = "ic_112.png", Qty = 1 } }
                    },
                    new RecipeView {
                        Type = "惊奇元素", ProductZh = "惊奇元素", ProductIcon = "ic_138.png",
                        ByproductZh = null, ByproductIcon = null,
                        Ingredients = new System.Collections.Generic.List<RecipeIngredientView> { new RecipeIngredientView { Kind = "block", Zh = "奇异星", Icon = "ic_131.png", Qty = 1 }, new RecipeIngredientView { Kind = "any", Label = "任意方块", Qty = 1 } }
                    },
                }
            },
        };
    }
}
