using System.Collections.Generic;

namespace FactoryToolbox
{
    public sealed class BlockPropTag
    {
        public string Name;
        public string Desc;
    }

    public sealed class BlockPropInfo
    {
        public string Gravity = "";
        public int Money;
        public string Complexity = "";
        public System.Collections.Generic.List<BlockPropTag> Tags = new System.Collections.Generic.List<BlockPropTag>();
    }

    // 按材料中文名映射的游戏内属性：重力状态（坠落/飘浮/上浮）、属性标签与说明、售价、复杂度。
    public static class BlockProperties
    {
        public static readonly System.Collections.Generic.Dictionary<string, BlockPropInfo> ByZh = new System.Collections.Generic.Dictionary<string, BlockPropInfo>
        {
            ["火"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 1,
                Complexity = "原始",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "燃烧", Desc = "如果拥有可燃属性的方块接触该方块，它会被转化为另一个方块。" },
                    new BlockPropTag { Name = "进化", Desc = "燃烧一定数量拥有可燃属性的方块后，该方块会发生转化。" },
                }
            },
            ["水"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 1,
                Complexity = "原始",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["土"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 1,
                Complexity = "原始",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                }
            },
            ["气"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 1,
                Complexity = "原始",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                }
            },
            ["木头"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 4,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                }
            },
            ["烟雾"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 4,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                    new BlockPropTag { Name = "有毒", Desc = "该方块位于物品栏中时，出售元素方块获得的金币减少 10%。" },
                }
            },
            ["熔岩"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 4,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "燃烧", Desc = "如果拥有可燃属性的方块接触该方块，它会被转化为另一个方块。" },
                }
            },
            ["灰尘"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 4,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "副产品", Desc = "该方块可在回收机中使用。" },
                }
            },
            ["蒸汽"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 4,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                }
            },
            ["气泡水"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 4,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["流星"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 4,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "天体", Desc = "该方块无法被机器移动，只能下落。该方块如果落到其他方块上，就会消失。" },
                    new BlockPropTag { Name = "挥发", Desc = "如果该方块连续掉落（此属性的方块会向上移动）10 格而未中断，则会消失。" },
                }
            },
            ["以太"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 6,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                    new BlockPropTag { Name = "挥发", Desc = "如果该方块连续上升 10 格而未中断，则会消失。" },
                    new BlockPropTag { Name = "瞬态", Desc = "如果该方块在一整个时钟周期内保持静止，则会变成另一种元素。" },
                }
            },
            ["煤炭"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 6,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "副产品", Desc = "该方块可在回收机中使用。" },
                }
            },
            ["石头"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 8,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                }
            },
            ["沙子"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 10,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                }
            },
            ["酸"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 10,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "溶剂", Desc = "拥有金属属性的方块接触该方块后，会被溶解。" },
                }
            },
            ["陨石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 6,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                }
            },
            ["无球粒陨石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 6,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "势不可挡", Desc = "该方块在下落时无法被机器移动。" },
                    new BlockPropTag { Name = "脆弱", Desc = "如果该方块下落至少 5 格后撞到东西，则会破碎。" },
                    new BlockPropTag { Name = "金属核心", Desc = "该方块破碎时，会转化为一种随机金属方块。" },
                }
            },
            ["铅"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 8,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "副产品", Desc = "该方块可在回收机中使用。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                    new BlockPropTag { Name = "有毒", Desc = "该方块位于物品栏中时，出售元素方块获得的金币减少 10%。" },
                }
            },
            ["铜"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 15,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["铁"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 24,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["冰"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 10,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "冷却剂", Desc = "拥有燃烧属性的方块在接触该方块后会转化为另一种元素，而该方块自身的元素会转化为水。" },
                }
            },
            ["彗星"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 15,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "天体", Desc = "该方块无法被机器移动，只能下落。该方块如果落到其他方块上，就会消失。" },
                    new BlockPropTag { Name = "挥发", Desc = "如果该方块连续掉落（此属性的方块会向上移动）10 格而未中断，则会消失。" },
                    new BlockPropTag { Name = "彗尾", Desc = "该方块在下落时，有几率在其经过的路径上生成其他方块。" },
                }
            },
            ["黑曜石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 16,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                }
            },
            ["晶洞"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 22,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "势不可挡", Desc = "该方块在下落时无法被机器移动。" },
                    new BlockPropTag { Name = "脆弱", Desc = "如果该方块下落至少 5 格后撞到东西，则会破碎。" },
                    new BlockPropTag { Name = "珠宝核心", Desc = "该方块破碎时，会转化为随机宝石方块或灰尘。" },
                }
            },
            ["血液"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 30,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "副产品", Desc = "该方块可在回收机中使用。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "腐化", Desc = "如果该方块接触拥有易腐属性的方块，该方块会被吸收。" },
                }
            },
            ["彩虹"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 30,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "多色", Desc = "该方块同时具备所有颜色；它可以代替任意有色方块使用，但每个配方中只能使用一个多色方块。" },
                }
            },
            ["石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["黑色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["蓝色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["棕色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["绿色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["灰色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["橙色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["粉色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["紫色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["红色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["白色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["黄色石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 28,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["运气"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 10,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "幸运概念", Desc = "需要运气的配方有概率产出低级方块。配方中每使用一个运气方块，产出预期方块的概率减半。" },
                }
            },
            ["魔法"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 10,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "魔法概念", Desc = "需要魔法的配方会消耗法力。配方中每使用一个魔法方块，费用就会增加 100 点法力。" },
                }
            },
            ["熵"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 10,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "熵概念", Desc = "需要熵的配方会消耗金币。配方中每使用一个熵方块，费用就会增加 100 金币。" },
                }
            },
            ["时间"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 10,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "时间概念", Desc = "需要时间的配方完成所需时间增加。配方每使用一个时间方块，都会使其持续时间增加半个时钟周期。" },
                }
            },
            ["虚空"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 1,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "虚空概念", Desc = "虚空方块接触基础概念方块后，会转化为此概念方块的复制品，且这两个方块都会被施加缥缈状态。" },
                }
            },
            ["石油"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 22,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "催化剂", Desc = "如果拥有进化属性的方块点燃该方块，就会立即进化。" },
                    new BlockPropTag { Name = "有毒", Desc = "该方块位于物品栏中时，出售元素方块获得的金币减少 10%。" },
                }
            },
            ["烟气"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 15,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                    new BlockPropTag { Name = "副产品", Desc = "该方块可在回收机中使用。" },
                    new BlockPropTag { Name = "有毒", Desc = "该方块位于物品栏中时，出售元素方块获得的金币减少 10%。" },
                }
            },
            ["宇宙噪声"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 20,
                Complexity = "基础",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "副产品", Desc = "该方块可在回收机中使用。" },
                }
            },
            ["黄焰"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 30,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "燃烧", Desc = "如果拥有可燃属性的方块接触该方块，它会被转化为另一个方块。" },
                    new BlockPropTag { Name = "进化", Desc = "燃烧一定数量拥有可燃属性的方块后，该方块会发生转化。" },
                }
            },
            ["蓝焰"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 60,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "燃烧", Desc = "如果拥有可燃属性的方块接触该方块，它会被转化为另一个方块。" },
                }
            },
            ["白焰"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 35,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "燃烧", Desc = "如果拥有可燃属性的方块接触该方块，它会被转化为另一个方块。" },
                }
            },
            ["灰焰"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 45,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "燃烧", Desc = "如果拥有可燃属性的方块接触该方块，它会被转化为另一个方块。" },
                }
            },
            ["黑焰"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 60,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "燃烧", Desc = "如果拥有可燃属性的方块接触该方块，它会被转化为另一个方块。" },
                }
            },
            ["星尘"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 25,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "挥发", Desc = "如果该方块连续掉落（此属性的方块会向上移动）10 格而未中断，则会消失。" },
                }
            },
            ["尖晶石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 50,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "精制宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 2 金币，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["紫水晶"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 50,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "精制宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 2 金币，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["托帕石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 50,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "精制宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 2 金币，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["黑玉"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 50,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "有机宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 1 金币和 1 点法力，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["琥珀"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 50,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "有机宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 1 金币和 1 点法力，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["珍珠"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 50,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "有机宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 1 金币和 1 点法力，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["珊瑚"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 50,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "有机宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 1 金币和 1 点法力，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["红宝石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 65,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "珍贵宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 3 金币，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["蓝宝石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 65,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "珍贵宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 3 金币，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["绿宝石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 65,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "珍贵宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 3 金币，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["钻石"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 65,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "珍贵宝石", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 3 金币，所得数量再乘以你物品栏中不同宝石方块的数量。" },
                }
            },
            ["电"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 45,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "通电", Desc = "该方块会对其接触的拥有导电属性的方块施加带电状态。该状态最多可向相邻的 5 个方块传导，之后该方块会消失。" },
                }
            },
            ["银"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 75,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "水银化", Desc = "如果让机器在整个时钟周期内不间断地移动这个方块，它会在之后转化为另一种元素。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["水银"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 80,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                    new BlockPropTag { Name = "有毒", Desc = "该方块位于物品栏中时，出售元素方块获得的金币减少 10%。" },
                }
            },
            ["金"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 100,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["光"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 45,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                }
            },
            ["黑暗"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 45,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                }
            },
            ["彩虹石英"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 160,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多色", Desc = "该方块同时具备所有颜色；它可以代替任意有色方块使用，但每个配方中只能使用一个多色方块。" },
                }
            },
            ["灵魂"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 75,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "多色", Desc = "该方块同时具备所有颜色；它可以代替任意有色方块使用，但每个配方中只能使用一个多色方块。" },
                    new BlockPropTag { Name = "易腐", Desc = "拥有腐化属性的方块接触该方块后，会被该方块吸收。" },
                }
            },
            ["灵质"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 35,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "副产品", Desc = "该方块可在回收机中使用。" },
                    new BlockPropTag { Name = "幽灵", Desc = "接触该方块的方块会被施加缥缈状态。" },
                }
            },
            ["塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                }
            },
            ["黑色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["蓝色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["棕色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["绿色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["灰色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["橙色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["粉色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["紫色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["红色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["白色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["黄色塑料"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 40,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "多彩", Desc = "这个方块可以是任意颜色；你可以在其配方中加入任意元素方块，产出的方块将呈现对应的颜色。如果不加入方块，或者加入没有颜色的方块，产出的方块将呈现随机一种颜色。" },
                    new BlockPropTag { Name = "可燃", Desc = "如果该方块接触拥有燃烧属性的方块，就会转化为另一种元素。" },
                    new BlockPropTag { Name = "不溶", Desc = "该方块无法被溶解，即使是拥有万能溶剂属性的方块也不行。" },
                    new BlockPropTag { Name = "多彩副产品", Desc = "该方块可在回收机中使用。材料有各种颜色，而产物的颜色会和所用材料的不同。" },
                }
            },
            ["X 物质"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 70,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "X 轴", Desc = "该方块只能向左或向右移动。" },
                }
            },
            ["Y 物质"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 70,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "Y 轴", Desc = "该方块只能向上或向下移动。" },
                }
            },
            ["Z 物质"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 70,
                Complexity = "精炼",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "Z 轴", Desc = "该方块只能向前或向后移动。遗憾的是，由于这是一款 2D 游戏，这意味着它根本无法移动。" },
                }
            },
            ["反物质"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 200,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "反物质", Desc = "任何接触该方块的元素方块都会转化为虚空方块。" },
                }
            },
            ["玫瑰金"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 250,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["琥珀金"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 300,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["星辉石"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 150,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "星辉体", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 6 点法力。如果物品栏中同时存在拥有幽影体属性的方块，该数值翻倍。" },
                }
            },
            ["幽影石"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 150,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "幽影体", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 6 点法力。如果物品栏中同时存在拥有星辉体属性的方块，该数值翻倍。" },
                }
            },
            ["万能溶剂"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 200,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "万能溶剂", Desc = "该方块会溶解所有与自身接触的元素方块，拥有不溶属性的方块除外。" },
                }
            },
            ["瘴气"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 120,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "腐化", Desc = "如果该方块接触拥有易腐属性的方块，该方块会被吸收。" },
                }
            },
            ["灵液"] = new BlockPropInfo
            {
                Gravity = "坠落",
                Money = 200,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "沉重", Desc = "该方块受重力影响，如果底下没有东西，就会掉落。" },
                    new BlockPropTag { Name = "万能溶剂", Desc = "该方块会溶解所有与自身接触的元素方块，拥有不溶属性的方块除外。" },
                }
            },
            ["白化剂"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 255,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                    new BlockPropTag { Name = "炼金精华", Desc = "拥有多彩属性的方块接触该方块后，颜色会变得与该方块相同。" },
                }
            },
            ["黑化剂"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 255,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                    new BlockPropTag { Name = "炼金精华", Desc = "拥有多彩属性的方块接触该方块后，颜色会变得与该方块相同。" },
                }
            },
            ["红化剂"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 255,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                    new BlockPropTag { Name = "炼金精华", Desc = "拥有多彩属性的方块接触该方块后，颜色会变得与该方块相同。" },
                }
            },
            ["黄水晶"] = new BlockPropInfo
            {
                Gravity = "上浮",
                Money = 255,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "上浮", Desc = "该方块受重力影响，但是会上升，而不是下落。" },
                    new BlockPropTag { Name = "炼金精华", Desc = "拥有多彩属性的方块接触该方块后，颜色会变得与该方块相同。" },
                }
            },
            ["阿达斯汀"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 160,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "星芒宝石", Desc = "该方块位于物品栏中时，流星雨的持续时间延长 0.5 秒。" },
                }
            },
            ["等离子体"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 100,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "导电", Desc = "该方块可受带电状态影响。" },
                }
            },
            ["原初幸运"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 170,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "幸运概念", Desc = "需要运气的配方有概率产出低级方块。配方中每使用一个运气方块，产出预期方块的概率减半。" },
                }
            },
            ["原初魔法"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 170,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "魔法概念", Desc = "需要魔法的配方会消耗法力。配方中每使用一个魔法方块，费用就会增加 100 点法力。" },
                }
            },
            ["原初之熵"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 170,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "熵概念", Desc = "需要熵的配方会消耗金币。配方中每使用一个熵方块，费用就会增加 100 金币。" },
                }
            },
            ["原初之时"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 170,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "时间概念", Desc = "需要时间的配方完成所需时间增加。配方每使用一个时间方块，都会使其持续时间增加半个时钟周期。" },
                }
            },
            ["三维物质"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 250,
                Complexity = "奇特",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "第三维度", Desc = "该方块位于物品栏中时，你在每个时钟周期都会获得 3 金币，所得数量再乘以该方块在物品栏中的位置编号（最左侧物品栏槽位为位置 1）。" },
                }
            },
            ["黑洞"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 600,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "不可移动", Desc = "机器无法移动该方块。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "黑洞", Desc = "所有接触该方块的元素都会被吸收。" },
                }
            },
            ["大炼金术"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 650,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "鬼斧神工", Desc = "如果该方块周围放了 4 个拥有炼金精华属性的不同方块，它们会被吸收。" },
                    new BlockPropTag { Name = "愚者之石", Desc = "拥有金属属性的方块接触该方块后，就会转化为铅。" },
                }
            },
            ["幸运萤石"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 550,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "幸运之石", Desc = "该方块会对接触到的运气方块施加超凡状态。" },
                }
            },
            ["奥秘霰石"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 550,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "魔法之石", Desc = "该方块会对接触到的魔法方块施加超凡状态。" },
                }
            },
            ["混沌铬铁矿"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 550,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "熵之石", Desc = "该方块会对接触到的熵方块施加超凡状态。" },
                }
            },
            ["永恒碧玺"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 550,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "时间之石", Desc = "该方块会对接触到的时间方块施加超凡状态。" },
                }
            },
            ["原恒星"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 500,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "赌徒之光", Desc = "该方块位于物品栏中时，从物品栏获取的资源有 5% 的几率翻倍。" },
                }
            },
            ["超立方体"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 700,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "第四维度", Desc = "该方块位于物品栏中时，其相邻方块的效果将乘以 4。" },
                }
            },
            ["疫毒薄雾"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 666,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "烟迹", Desc = "该方块在移动时，有几率在经过路径上生成烟气方块。" },
                    new BlockPropTag { Name = "有毒", Desc = "该方块位于物品栏中时，出售元素方块获得的金币减少 10%。" },
                }
            },
            ["争战宝石"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 666,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "血迹", Desc = "该方块在移动时，有几率在经过路径上生成血液方块。" },
                }
            },
            ["饥饿之石"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 666,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "尘迹", Desc = "该方块在移动时，有几率在经过路径上生成灰尘方块。" },
                }
            },
            ["死亡金属"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 666,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "金属", Desc = "该方块可被拥有溶剂属性的方块溶解。" },
                    new BlockPropTag { Name = "鬼迹", Desc = "该方块在移动时，有几率在经过路径上生成灵质方块。" },
                }
            },
            ["永恒火焰"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 600,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "魔力催化剂", Desc = "该方块会进化其周围 8 格内所有拥有进化属性的方块，每个时钟周期进化一次。" },
                }
            },
            ["永恒寒冰"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 600,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "魔力冷却剂", Desc = "该方块会冷却其周围 8 格内所有拥有燃烧属性的方块，每个时钟周期冷却一次。" },
                }
            },
            ["永恒以太"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 600,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "魔力源", Desc = "该方块会将其周围 8 格内的所有原始元素方块转化为以太方块，每个时钟周期转化一次。" },
                }
            },
            ["奇异粒子"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 555,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "奇异色彩", Desc = "元素方块接触该方块后，会消耗其对应的金币值，并将其转化为拥有缥缈状态的随机同色元素方块（从你已发现的方块中选择）。" },
                }
            },
            ["奇异物质"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 666,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "奇异性质", Desc = "元素方块接触该方块后，会消耗其对应的法力值，并将其转化为拥有缥缈状态的随机同复杂度元素方块（从你已发现的方块中选择）。" },
                }
            },
            ["奇异星"] = new BlockPropInfo
            {
                Gravity = "飘浮",
                Money = 777,
                Complexity = "唯一",
                Tags = new List<BlockPropTag>
                {
                    new BlockPropTag { Name = "失重", Desc = "该方块不受重力影响。" },
                    new BlockPropTag { Name = "唯一", Desc = "该方块只能制造一次；只有在第一个方块被转化、摧毁或出售后，才能制造第二个。" },
                    new BlockPropTag { Name = "奇异元素", Desc = "元素方块接触该方块后，会消耗其对应的金币和法力值，并将其转化为拥有缥缈状态的随机元素方块（从你已发现的元素中选择）。" },
                }
            },
        };

        public static bool TryGet(string zh, out BlockPropInfo info)
        {
            return ByZh.TryGetValue(zh ?? string.Empty, out info);
        }
    }
}
