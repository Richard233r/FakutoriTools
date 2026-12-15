namespace FactoryToolbox
{
    public sealed class CodexEntry
    {
        public string Key;
        public string Zh;
        public string En;
        public bool IsMachine;
        public string Cat;
        public string CatZh;
        public string Icon;
        public string Desc;
    }

    public static class CodexData
    {
        public static readonly System.Collections.Generic.List<CodexEntry> Entries = new System.Collections.Generic.List<CodexEntry>
        {
            new CodexEntry {
                Key = "anything", Zh = "任意元素", En = "Anything", IsMachine = false, Cat = "", CatZh = "其他", Icon = "anything.png", Desc = "可代表任意元素的通配方块，在配方中不指定具体材料。",
            },
            new CodexEntry {
                Key = "fire", Zh = "火", En = "Fire 1", IsMachine = false, Cat = "raw", CatZh = "原始元素", Icon = "fire.png", Desc = "代表转化、毁灭与重生的元素。与普遍认知相反，以火灭火并不怎么管用；大多数时候，只能让火势燃烧得更猛。",
            },
            new CodexEntry {
                Key = "water", Zh = "水", En = "Water", IsMachine = false, Cat = "raw", CatZh = "原始元素", Icon = "water.png", Desc = "代表生命、方向与流动的元素。尽管它也算是最常见的元素，却总是被土、风、火元素抢走风头。也许这就是世界的常态吧……",
            },
            new CodexEntry {
                Key = "earth", Zh = "土", En = "Earth", IsMachine = false, Cat = "raw", CatZh = "原始元素", Icon = "earth.png", Desc = "代表稳定、静止与力量的元素。据说最先发现它的领班，选择用自己的母星为其命名。",
            },
            new CodexEntry {
                Key = "air", Zh = "气", En = "Air", IsMachine = false, Cat = "raw", CatZh = "原始元素", Icon = "air.png", Desc = "代表无常、自由与变化的元素。它在太空中极为罕见，这倒也不奇怪，毕竟肉眼本来就很难看到空气。",
            },
            new CodexEntry {
                Key = "lava", Zh = "熔岩", En = "Lava", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "lava.png", Desc = "一种由岩石组成的矿物质。这种岩石觉得自己热得能流动，而且还真做到了。尽管熔岩看起来很好吃，但它尝起来就像是岩石，再加上烧焦的味蕾。",
            },
            new CodexEntry {
                Key = "dust", Zh = "灰尘", En = "Dust", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "dust.png", Desc = "灰尘通常被视为毫无价值之物，但它可能是全宇宙中唯一永远无法摆脱的东西。你以为它消失了，可只要你一移开视线，它就会再次出现。",
            },
            new CodexEntry {
                Key = "stone", Zh = "石头", En = "Stone", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "stone.png", Desc = "石头这种元素比你想的要活泼；在漫长的岁月中，它可以移动很远的距离——至少地质学家是这么说的，但他们可不会被自己的样本穷追不舍……",
            },
            new CodexEntry {
                Key = "sand", Zh = "沙子", En = "Sand", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "sand.png", Desc = "沙子和石头的区别就是大小，所以沙堡比石堡小得多。同理，装满沙子的沙漏可以计量秒数，而装满石头的沙漏则能计量永恒。",
            },
            new CodexEntry {
                Key = "obsidian", Zh = "黑曜石", En = "Obsidian", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "obsidian.png", Desc = "黑曜石是熔岩迅速冷却后形成的火山玻璃。它可以打磨成极为锋利的刀刃，对付魔法生物时，效果几乎不逊于银制武器。对于预算有限的怪物猎人来说，绝对值得入手！",
            },
            new CodexEntry {
                Key = "geode", Zh = "晶洞", En = "Geode", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "geode.png", Desc = "大地的馈赠：打开它后，或许会发现里面装满了宝石与珠玉！但更多时候，里面只有灰尘。大地的馈赠也不是回回都靠谱。",
            },
            new CodexEntry {
                Key = "quartz", Zh = "石英", En = "Quartz", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartz.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzBlack", Zh = "黑色石英", En = "Quartz black", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzBlack.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzBlue", Zh = "蓝色石英", En = "Quartz blue", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzBlue.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzBrown", Zh = "棕色石英", En = "Quartz brown", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzBrown.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzGreen", Zh = "绿色石英", En = "Quartz green", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzGreen.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzGrey", Zh = "灰色石英", En = "Quartz grey", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzGrey.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzOrange", Zh = "橙色石英", En = "Quartz orange", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzOrange.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzPink", Zh = "粉色石英", En = "Quartz pink", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzPink.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzPurple", Zh = "紫色石英", En = "Quartz purple", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzPurple.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzRed", Zh = "红色石英", En = "Quartz red", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzRed.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzWhite", Zh = "白色石英", En = "Quartz white", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzWhite.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "quartzYellow", Zh = "黄色石英", En = "Quartz yellow", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "quartzYellow.png", Desc = "石英是一种常见的晶体矿物，有多种颜色。在以岩石为食的物种眼里，它可是难得的美味。据它们所称，每种颜色的石英都有独特的味道。",
            },
            new CodexEntry {
                Key = "rainbowQuartz", Zh = "彩虹石英", En = "Rainbow quartz", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "rainbowQuartz.png", Desc = "曾经，巫师经常把彩虹困在水晶里，造出美丽的彩色石英。他们实在干得太过火了，差点导致彩虹灭绝。",
            },
            new CodexEntry {
                Key = "apocalypseBlockFamine", Zh = "饥饿之石", En = "Apocalypse block famine", IsMachine = false, Cat = "mineral", CatZh = "矿物", Icon = "apocalypseBlockFamine.png", Desc = "“来吧！”我抬眼望去，只见一个黑色的方块。它空洞且贫瘠。在四者之中，我听到仿佛有声音在说“一金币抵水，四金币抵灰尘”。",
            },
            new CodexEntry {
                Key = "spinel", Zh = "尖晶石", En = "Spinel", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "spinel.png", Desc = "黯淡逊钻石，\n苍白输红玉\n纵使心有愿，\n终究梦难圆",
            },
            new CodexEntry {
                Key = "amethyst", Zh = "紫水晶", En = "Amethyst", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "amethyst.png", Desc = "奇石披紫衣，\n华美可称奇。\n珍宝虽无数，\n芳华难相匹。",
            },
            new CodexEntry {
                Key = "topaz", Zh = "托帕石", En = "Topaz", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "topaz.png", Desc = "色如漠中沙，\n灼灼纳炎阳。\n炎似盛夏日，\n璀璨胜晴光。",
            },
            new CodexEntry {
                Key = "jet", Zh = "黑玉", En = "Jet", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "jet.png", Desc = "往日沐浴骄阳，\n如今藏身黑夜\n厚土深埋躯壳，\n光明遗忘辉煌",
            },
            new CodexEntry {
                Key = "amber", Zh = "琥珀", En = "Amber", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "amber.png", Desc = "古树参天昔时立，\n今成顽石无生息。\n永世沉寂形微细，\n千载沧桑一粟粒。",
            },
            new CodexEntry {
                Key = "pearl", Zh = "珍珠", En = "Pearl", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "pearl.png", Desc = "静默之灵耐心琢，\n倾心精雕匠心藏。\n奈何巧艺终成刃，\n反教造者尽沦亡。",
            },
            new CodexEntry {
                Key = "coral", Zh = "珊瑚", En = "Coral", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "coral.png", Desc = "海城众生筑，\n深海藏奇珍\n贪客争相夺，\n绝艳困凡尘",
            },
            new CodexEntry {
                Key = "ruby", Zh = "红宝石", En = "Ruby", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "ruby.png", Desc = "沸焰腾怒意，\n火中生此石\n赤光灼灿灿，\n恰似怒火炽",
            },
            new CodexEntry {
                Key = "sapphire", Zh = "蓝宝石", En = "Sapphire", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "sapphire.png", Desc = "一片天穹坠落尘，\n深蓝辉光流转间。\n流光熠熠美无度，\n恰因绝色引忧患。",
            },
            new CodexEntry {
                Key = "emerald", Zh = "绿宝石", En = "Emerald", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "emerald.png", Desc = "繁色生机盎，\n世人赞无双。\n奇珍虽无数，\n翠绿难相仿。",
            },
            new CodexEntry {
                Key = "diamond", Zh = "钻石", En = "Diamond", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "diamond.png", Desc = "宝石白无瑕，\n莹润胜星芒\n群星妒心起，\n谁教难争光",
            },
            new CodexEntry {
                Key = "adastrine", Zh = "阿达斯汀", En = "Adastrine", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "adastrine.png", Desc = "来历不明的宇宙宝石，偶尔会在太空中飘荡。尽管体积小巧，却能发出极其耀眼的光芒；据说大多数星座中都至少有一颗这样的宝石，只是它们看起来与普通星辰无异。",
            },
            new CodexEntry {
                Key = "infiniteStoneLuck", Zh = "幸运萤石", En = "Infinite stone luck", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "infiniteStoneLuck.png", Desc = "四颗无限原石之一，可让持有者掌控运气。不过它的历任主人很快便认识到：绝对的好运并不存在；厄运总在转角伺机而动，随时都会扑上来。",
            },
            new CodexEntry {
                Key = "infiniteStoneMagic", Zh = "奥秘霰石", En = "Infinite stone magic", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "infiniteStoneMagic.png", Desc = "四颗无限原石之一，可让持有者掌控魔法。借助它的力量，你甚至可以使宇宙中的魔法彻底消失。但要注意：这个决定是不可逆转的，因为这颗石头本身也需要魔法才能存在。",
            },
            new CodexEntry {
                Key = "infiniteStoneEntropy", Zh = "混沌铬铁矿", En = "Infinite stone entropy", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "infiniteStoneEntropy.png", Desc = "四颗无限原石之一，可让持有者掌控熵。如果落入别有用心之人手中，它有可能将无穷无尽的混乱释放到整个宇宙之中——有人认为此事已经发生过了。",
            },
            new CodexEntry {
                Key = "infiniteStoneTime", Zh = "永恒碧玺", En = "Infinite stone time", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "infiniteStoneTime.png", Desc = "四颗无限原石之一，可让持有者掌控时间。没人知道它是否曾被使用过——或许在某个时刻，时间曾加速流逝，亦或放慢了速度，甚至可能朝着相反的方向流动。",
            },
            new CodexEntry {
                Key = "apocalypseBlockWar", Zh = "争战宝石", En = "Apocalypse block war", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "apocalypseBlockWar.png", Desc = "“来吧！”又出来一个红色的方块。它能够夺走世间安宁，所到之处，必有流血事件发生。",
            },
            new CodexEntry {
                Key = "infinityGem", Zh = "无限宝石", En = "Infinity gem", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "infinityGem.png", Desc = "只有集齐熵、运气、魔法和时间四颗无限原石，才能创造出这颗宝石。它按理可以让持有者掌控“无限”这一概念的力量。然而，无限之所以为无限，恰恰在于它永远无法真正获得。",
            },
            new CodexEntry {
                Key = "magicite", Zh = "魔石", En = "Magicite", IsMachine = false, Cat = "gem", CatZh = "宝石", Icon = "magicite.png", Desc = "无尽的魔法之源，也是所有神秘术士梦寐以求的至宝。它由白昼与黑夜、烈焰与寒冰、秩序与混沌交融而成，拥有化梦境为现实，又将现实化作幻想的力量。",
            },
            new CodexEntry {
                Key = "lead", Zh = "铅", En = "Lead", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "lead.png", Desc = "妖精聪明得很，知道要远离铁；同样，狼人也不敢靠近银。铅对人类有毒，而人类却忍不住把铅加进各种东西里，这足以说明很多问题了吧？",
            },
            new CodexEntry {
                Key = "copper", Zh = "铜", En = "Copper", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "copper.png", Desc = "铜的硬度低于铁，导电性又不如银，更没有金那么闪亮。但它很好加工，因此非常适合作为初级文明的入门金属。",
            },
            new CodexEntry {
                Key = "iron", Zh = "铁", En = "Iron", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "iron.png", Desc = "虽然铁常被用来象征力量，但纯铁其实相当柔软，而且容易生锈。既然如此，“拥有钢铁般的意志”岂不是应该意味着“容易放弃”？",
            },
            new CodexEntry {
                Key = "silver", Zh = "银", En = "Silver", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "silver.png", Desc = "银是一种闪亮的金属，以神秘属性而闻名。据说狼人害怕银制子弹，不过他们可能只是怕中枪而已——毕竟谁不怕中枪啊。",
            },
            new CodexEntry {
                Key = "mercury", Zh = "水银", En = "Mercury", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "mercury.png", Desc = "唯一在室温下呈液态的金属。其他金属最好离它远点，因为水银会吸收它们，融为一体，之后别想分离开。难怪它背负着有毒的名声。",
            },
            new CodexEntry {
                Key = "gold", Zh = "金", En = "Gold", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "gold.png", Desc = "尽管这种金属本身无毒，但在历史上，由它引发的狂热制造了无数麻烦，因此应该被视为最危险的元素。",
            },
            new CodexEntry {
                Key = "roseGold", Zh = "玫瑰金", En = "Rose gold", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "roseGold.png", Desc = "玫瑰金是金与铜的合金，泛着粉红色光泽。在有些人眼中，它比纯金更加迷人。和大多数合金一样，它的价值远超其组成金属价值的简单相加。",
            },
            new CodexEntry {
                Key = "electrum", Zh = "琥珀金", En = "Electrum", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "electrum.png", Desc = "一种由金与银组成的合金，因其独特色泽而常被称为“绿金”。人们曾认为，它是唯一能够跨越生者与死者世界界限的金属。因此，古人经常用这种琥珀金铸成的钱币陪葬。",
            },
            new CodexEntry {
                Key = "apocalypseBlockDeath", Zh = "死亡金属", En = "Apocalypse block death", IsMachine = false, Cat = "metal", CatZh = "金属", Icon = "apocalypseBlockDeath.png", Desc = "“来吧！”我抬眼望去，只见一个灰白的方块。它的名字叫作“死亡”，所有死于瘟疫、刀剑和饥饿的亡魂都紧随其后。",
            },
            new CodexEntry {
                Key = "wood", Zh = "木头", En = "Wood", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "wood.png", Desc = "我们的祖先曾将木头称为“树肉”，那时他们还会去狩猎如今已经灭绝的奔跑树木。它们那些不能动的远亲现在虽仍存活于世，但这种木头吃起来可就费牙多了。",
            },
            new CodexEntry {
                Key = "smoke", Zh = "烟雾", En = "Smoke", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "smoke.png", Desc = "一种很稀薄的物质，由悬浮微粒和气体组成，比空气更轻。烟雾常被用来向远方传递信息，而传递的内容通常是“这儿有东西着火了”。",
            },
            new CodexEntry {
                Key = "coal", Zh = "煤炭", En = "Coal", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "coal.png", Desc = "一种易燃物，能以多种方式使行星升温。其主要成分为碳，不过这没什么了不起的：大多数不到 6 万年历史的东西里，多少都含点碳。",
            },
            new CodexEntry {
                Key = "blood", Zh = "血液", En = "Blood", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "blood.png", Desc = "一种浓稠黏腻的液体，工友们多年来始终没能研究明白它的性质。不知为何，之前的领班似乎都不肯在自己的工厂里生产这种东西；有些领班甚至连看都不肯看上一眼。",
            },
            new CodexEntry {
                Key = "oil", Zh = "石油", En = "Oil", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "oil.png", Desc = "纵观历史，石油有许多名字：石脑油、岩油、原油、黑金……考虑到它是由有机物化石形成的燃料，它还可以被称为“恐龙汁”。",
            },
            new CodexEntry {
                Key = "fumes", Zh = "烟气", En = "Fumes", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "fumes.png", Desc = "一团由纯粹污染物质构成的黑云，是工业生产的糟糕副产品。最好的办法是一开始就别把它造出来，可惜工厂总得扩张……",
            },
            new CodexEntry {
                Key = "plastic", Zh = "塑料", En = "Plastic", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plastic.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticBlack", Zh = "黑色塑料", En = "Plastic black", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticBlack.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticBlue", Zh = "蓝色塑料", En = "Plastic blue", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticBlue.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticBrown", Zh = "棕色塑料", En = "Plastic brown", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticBrown.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticGreen", Zh = "绿色塑料", En = "Plastic green", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticGreen.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticGrey", Zh = "灰色塑料", En = "Plastic grey", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticGrey.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticOrange", Zh = "橙色塑料", En = "Plastic orange", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticOrange.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticPink", Zh = "粉色塑料", En = "Plastic pink", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticPink.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticPurple", Zh = "紫色塑料", En = "Plastic purple", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticPurple.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticRed", Zh = "红色塑料", En = "Plastic red", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticRed.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticWhite", Zh = "白色塑料", En = "Plastic white", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticWhite.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "plasticYellow", Zh = "黄色塑料", En = "Plastic yellow", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "plasticYellow.png", Desc = "这是一种用途极其广泛的材料，可惜对所有生物都极具危害性。一旦某个文明开始生产塑料，用不了多久，塑料便会渗入万事万物之中——无论活物还是死物。",
            },
            new CodexEntry {
                Key = "apocalypseBlockPestilence", Zh = "疫毒薄雾", En = "Apocalypse block pestilence", IsMachine = false, Cat = "organic", CatZh = "有机", Icon = "apocalypseBlockPestilence.png", Desc = "“来吧！”我抬眼望去，只见一个白色的方块。它被烟雾笼罩着，戴有一顶铅冠，瘟疫和疾病紧随其后。",
            },
            new CodexEntry {
                Key = "steam", Zh = "蒸汽", En = "Steam", IsMachine = false, Cat = "energy", CatZh = "能量", Icon = "steam.png", Desc = "蒸汽是水的气态形式，常用于产生能量。曾经有一段时间，连计算机都是靠蒸汽运行的，不过现在一般是在电脑上运行蒸汽。",
            },
            new CodexEntry {
                Key = "yellowFire", Zh = "黄焰", En = "Fire 2", IsMachine = false, Cat = "energy", CatZh = "能量", Icon = "yellowFire.png", Desc = "这就是给火喂太多燃料的后果：它会不断膨胀，染上陌生的新色彩，还会不断渴求更多燃料。到了那时，所有东西在它眼里都是燃料，包括你在内……",
            },
            new CodexEntry {
                Key = "blueFire", Zh = "蓝焰", En = "Fire 3", IsMachine = false, Cat = "energy", CatZh = "能量", Icon = "blueFire.png", Desc = "蓝焰已经进化到了最后阶段，现在的温度高到让人根本不敢靠近。不管艺术家怎么说，反正蓝色不一定是冷色吧？",
            },
            new CodexEntry {
                Key = "electricity", Zh = "电", En = "Electricity", IsMachine = false, Cat = "energy", CatZh = "能量", Icon = "electricity.png", Desc = "电是一种非常方便的能源。甚至有人用电来哄骗石头去思考——就是我们所说的“计算机”。",
            },
            new CodexEntry {
                Key = "antimatter", Zh = "反物质", En = "Antimatter", IsMachine = false, Cat = "energy", CatZh = "能量", Icon = "antimatter.png", Desc = "这是一种来自异次元的物质。那里的所有粒子在一时兴起之下，反转了自己的电荷。它会瓦解自己触碰到的一切——这算是巨大的“正”面影响呢，还是只是微不足道的“负”面影响？",
            },
            new CodexEntry {
                Key = "plasma", Zh = "等离子体", En = "Plasma", IsMachine = false, Cat = "energy", CatZh = "能量", Icon = "plasma.png", Desc = "等离子体是物质的第四种状态，由电离粒子构成，混乱得如同一锅沸腾的浓汤。既然它占了所有现存物质的 99.9%，为什么制造起来还这么难？也许宇宙比你更适合当领班……",
            },
            new CodexEntry {
                Key = "shootingStar", Zh = "流星", En = "Shooting star", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "shootingStar.png", Desc = "陨石进入大气层时，会燃烧成一道光芒，成为流星。这通常意味着好运——除非它变得越来越大，那样的话就谈不上好运了。",
            },
            new CodexEntry {
                Key = "meteorite", Zh = "陨石", En = "Meteorite", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "meteorite.png", Desc = "一块来自陨石的未经精炼金属，某天决定在坚实的地面上安家。如果有人问起流星雨后长年不见天日的寒冬，那可跟它一点关系都没有！",
            },
            new CodexEntry {
                Key = "achondrite", Zh = "无球粒陨石", En = "Achondrite", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "achondrite.png", Desc = "一颗游历了太空的陨石，里面全是金属。只有在砸开陨石后，你才能知道它给你带来了哪一种金属。算是宇宙版盲盒吧！",
            },
            new CodexEntry {
                Key = "comet", Zh = "彗星", En = "Comet", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "comet.png", Desc = "这是一个冰冷的星际天体，经过恒星附近时会释放尘埃和气体，在身后拖出一条朦胧的尾巴。如果你突发奇想，去挡它的道，它才会成为不祥之兆。",
            },
            new CodexEntry {
                Key = "rainbow", Zh = "彩虹", En = "Rainbow", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "rainbow.png", Desc = "彩虹曾经有第 8 种颜色——蓝紫色，但为了图省事，这个颜色被去掉了。没什么大不了的，反正只有某些种类的蜜蜂和咖啡因摄入过多的平面设计师才能看见它。",
            },
            new CodexEntry {
                Key = "cosmicNoise", Zh = "宇宙噪声", En = "Cosmic noise", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "cosmicNoise.png", Desc = "来自遥远太空物体的电磁辐射，可以通过无线电接收器收听。有人声称，宇宙正在通过这种随机杂音向我们传递信息。但愿它没在等着我们回复！",
            },
            new CodexEntry {
                Key = "stardust", Zh = "星尘", En = "Stardust", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "stardust.png", Desc = "宇宙中的所有物质都由这种元素构成。我们来自星尘，终将回归星尘，在浩瀚宇宙这件装置上，积成一层薄薄的尘埃。",
            },
            new CodexEntry {
                Key = "blackHole", Zh = "黑洞", En = "Black hole", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "blackHole.png", Desc = "黑洞的另一边是什么，你有没有想过？遗憾的是，一旦进入黑洞，就不可能再出来。所以就算有人知道，也无法将答案告知世人；你只能自己去一探究竟了。",
            },
            new CodexEntry {
                Key = "protostar", Zh = "原恒星", En = "Protostar", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "protostar.png", Desc = "一颗新生的恒星，体积尚小，温度也相对较低，却蕴藏着无限潜能。等它出现在夜空中之后，或许就会成为某个全新星座的一员……",
            },
            new CodexEntry {
                Key = "luckyStar", Zh = "幸运星", En = "Lucky star", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "luckyStar.png", Desc = "这是一颗神出鬼没的星辰，每隔 777 个夜晚才会在天空中出现一次，据说能给目睹它的人带来好运。有幸在它的光辉下出生的人，一生都将受到好运眷顾。",
            },
            new CodexEntry {
                Key = "quasar", Zh = "类星体", En = "Quasar", IsMachine = false, Cat = "celestial", CatZh = "天体", Icon = "quasar.png", Desc = "现存最明亮的光源，由黑洞的无限能量驱动。它向浩瀚虚空投射出两束光，就像一座星际灯塔，为旅人指引方向，警示着他们远离宇宙边缘。",
            },
            new CodexEntry {
                Key = "whiteFire", Zh = "白焰", En = "White fire", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "whiteFire.png", Desc = "巫师学徒有一门常见的功课：创造“一朵永不熄灭的白色火焰”。有名学徒交上了一幅火焰的画像。导师欣赏他的机灵，便把他变成了学徒的画像。",
            },
            new CodexEntry {
                Key = "greyFire", Zh = "灰焰", En = "Grey fire", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "greyFire.png", Desc = "一种暗淡的灰色火焰，只要注入足够法力，就能永远燃烧。它虽然无法灼伤你的身体，却能吞噬你的精神与灵魂——这可严重多了。",
            },
            new CodexEntry {
                Key = "blackFire", Zh = "黑焰", En = "Black fire", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "blackFire.png", Desc = "这是一种破坏性极强的奥术火焰，能点燃周围万物的魔法精华。一旦火焰开始蔓延，即使是法师也很难将其熄灭。",
            },
            new CodexEntry {
                Key = "light", Zh = "光", En = "Light", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "light.png", Desc = "光的本质一直是科学界争论不休的话题。它究竟是粒子，还是波？曾有位科学家提出，光是由一群习惯沿直线飞行的微小萤火虫组成的。难得的是，这一次所有人都达成了一致：把此人赶出讨论现场。",
            },
            new CodexEntry {
                Key = "darkness", Zh = "黑暗", En = "Darkness", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "darkness.png", Desc = "光竭尽全力想要成为宇宙中最快的存在……可无论它去往何处，黑暗总是先一步抵达。光该有多沮丧啊！",
            },
            new CodexEntry {
                Key = "soul", Zh = "灵魂", En = "Soul", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "soul.png", Desc = "每一个生命体的精神核心。倾注了浓厚爱意与心血创造而出的物品，会蕴含创造者的一小部分灵魂，因此具有了滋养他人灵魂的能力。",
            },
            new CodexEntry {
                Key = "ectoplasm", Zh = "灵质", En = "Ectoplasm", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "ectoplasm.png", Desc = "围绕在死者灵魂周围形成的精神物质，通常会呈现出灵魂生前肉身的形态——鬼魂正是由此显现于世。",
            },
            new CodexEntry {
                Key = "astralite", Zh = "星辉石", En = "Astralite", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "astralite.png", Desc = "无论何时触摸这块魔法石头，都能感受到它恒久不散的温热。据一些法术典籍记载，它由石化的阳光制成。然而，魔法师写下的东西向来如此——光有说法，却拿不出半点证据。",
            },
            new CodexEntry {
                Key = "umbralite", Zh = "幽影石", En = "Umbralite", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "umbralite.png", Desc = "一种能抵御阳光的魔法石。在白天，这块石头周围会环绕着淡蓝色光晕。本来只有在月光下才能生长的植物，在幽影石碎片周围也会茁壮成长。",
            },
            new CodexEntry {
                Key = "miasma", Zh = "瘴气", En = "Miasma", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "miasma.png", Desc = "一种遭到诅咒的幽灵物质，会侵染那些发生过骇人罪行的地方。如果任其滋长，它会腐蚀靠近之人的心灵，诱使其犯下种种恶行。",
            },
            new CodexEntry {
                Key = "ichor", Zh = "灵液", En = "Ichor", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "ichor.png", Desc = "据说，这种酷似黄金的物质是某种早已灭绝的宇宙生物留下的血液。如今，它被用作许多药剂的原料——不过它们无一是用来造福世人的。",
            },
            new CodexEntry {
                Key = "eternalFlame", Zh = "永恒火焰", En = "Eternal fire", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "eternalFlame.png", Desc = "这种魔法火焰永远不会熄灭。无论是浇水、吹风，还是燃料耗尽，都不会对其产生影响。即使抽干周围所有法力，它也依然燃烧不止。这一迹象表明，它可以自行产生法力。",
            },
            new CodexEntry {
                Key = "eternalIce", Zh = "永恒寒冰", En = "Eternal ice", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "eternalIce.png", Desc = "这是一个永远不会融化的魔法冰方块。只要注入足够法力，它周围的一切就会持续降温，寒意还会向越来越广的范围蔓延。目前尚无已知方法可以逆转这一过程。",
            },
            new CodexEntry {
                Key = "eternalEther", Zh = "永恒以太", En = "Eternal ether", IsMachine = false, Cat = "magical", CatZh = "魔法", Icon = "eternalEther.png", Desc = "一种似乎永不枯竭的以太来源。原因倒也简单：它不产生以太，而是将周围的一切转化为以太。要是没有好用的防魔手套，千万别碰它！",
            },
            new CodexEntry {
                Key = "ether", Zh = "以太", En = "Ether", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "ether.png", Desc = "一种天然纯净的冰冷物质，于高海拔地区形成。几个世纪以来，炼金术士们一直都在试图掌控以太的魔法属性，但收效甚微。如果说炼金术士有什么不擅长的事，那就是炼金术。",
            },
            new CodexEntry {
                Key = "alkahest", Zh = "万能溶剂", En = "Alkahest", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "alkahest.png", Desc = "制造这种万能溶剂并不困难，难的是找到一个不会被它溶解的容器。对于炼金术士而言，千疮百孔的地板就是最好的荣誉勋章。",
            },
            new CodexEntry {
                Key = "albedo", Zh = "白化剂", En = "Albedo", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "albedo.png", Desc = "这是白色的精华，也是炼金术“鬼斧神工”的其中一步。它的象征是鸽子；考虑到炼金术士的行事作风，大概真有几只鸽子在提取过程中遭了殃。",
            },
            new CodexEntry {
                Key = "niredo", Zh = "黑化剂", En = "Niredo", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "niredo.png", Desc = "这是黑色的精华，也是炼金术“鬼斧神工”的其中一步。为了得到它，炼金术士把所有能弄到手的东西统统烧掉，结果引发了一场又一场火灾，炼出的黑化剂却寥寥无几。",
            },
            new CodexEntry {
                Key = "rubedo", Zh = "红化剂", En = "Rubedo", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "rubedo.png", Desc = "这是红色的精华，也是炼金术“鬼斧神工”的其中一步。炼金术士经常用血液炼制红化剂，但他们的笔记中没有具体说明这些血液从何而来。",
            },
            new CodexEntry {
                Key = "citrino", Zh = "黄水晶", En = "Citrino", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "citrino.png", Desc = "这是黄色的精华，也是炼金术“鬼斧神工”的其中一步。一位炼金术士提到，他们在炼制过程中使用了“一种令人作呕的黄色液体”，但没有具体说明是什么。",
            },
            new CodexEntry {
                Key = "magnumOpus", Zh = "大炼金术", En = "Magnum opus", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "magnumOpus.png", Desc = "大炼金术指的是炼制贤者之石的过程——而这块石头至今仍未被炼金术士成功炼成。谁能想到，他们那套随手乱试的法子，居然也会有失灵的一天？",
            },
            new CodexEntry {
                Key = "quintessence", Zh = "第五元素", En = "Quintessence", IsMachine = false, Cat = "alchemic", CatZh = "炼金", Icon = "quintessence.png", Desc = "贤者之石，一种传说中的宝石，据说能将铅转化为黄金，治愈百病，甚至能让人永生不死。显然，炼金术士们始终没能将它炼成，毕竟他们全都已经不在人世了……",
            },
            new CodexEntry {
                Key = "luck", Zh = "运气", En = "Luck", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "luck.png", Desc = "凡事皆藏着几分运气。它存在于每一次未知的步伐中，存在于每一个勇敢的决定中，也存在于每一次对新事物的尝试中。它无处不在，除了赌场——那里不欢迎运气。",
            },
            new CodexEntry {
                Key = "magic", Zh = "魔法", En = "Magic", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "magic.png", Desc = "如果你去问魔法师什么是施展魔法，他们会告诉你：施展魔法就是对宇宙撒谎，再让宇宙信以为真。这算是精确的定义吗？不算。难道其中蕴含着真理？也没有。",
            },
            new CodexEntry {
                Key = "entropy", Zh = "熵", En = "Entropy", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "entropy.png", Desc = "熵，意味着无序、混乱与不确定。如果没有熵，宇宙会平静得多——平静到什么都不会发生。大爆炸恐怕只会简单地翻个身，接着倒头睡去。如此一来，我们倒也能省去不少麻烦。",
            },
            new CodexEntry {
                Key = "time", Zh = "时间", En = "Time", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "time.png", Desc = "时间是第四维度，不过大多数人不知道还有第五维度（魅力）、第六维度（市场价值）以及即将推出的第七维度（再多一点空间）。",
            },
            new CodexEntry {
                Key = "void", Zh = "虚空", En = "Void", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "void.png", Desc = "虚空方块并非简单的“虚无”，而是宇宙结构中的一个方形缺口。那里原本存在过什么，如今已无从忆起；唯有留下的空缺本身，提醒着人们那里曾失去过什么。",
            },
            new CodexEntry {
                Key = "primordialLuck", Zh = "原初幸运", En = "Primordial luck", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "primordialLuck.png", Desc = "宇宙初生之时，一切皆可预测。因果循环，周而复始。后来，运气出现了，随之而来的是意外、惊喜，以及各种令人兴奋的事物。",
            },
            new CodexEntry {
                Key = "primordialMagic", Zh = "原初魔法", En = "Primordial magic", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "primordialMagic.png", Desc = "有些人认为，“魔法”是在宇宙诞生初期最后出现的概念。毕竟，所有规则都已确立之际，唯一欠缺的，就是无视这些规则的手段。",
            },
            new CodexEntry {
                Key = "primordialEntropy", Zh = "原初之熵", En = "Primordial entropy", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "primordialEntropy.png", Desc = "在宇宙诞生之初，大家都认为它蕴藏着巨大潜力——至少可折腾的空间大得很。可直到熵出现，万事万物才真正开始运转——至于是好是坏，那就另当别论了。",
            },
            new CodexEntry {
                Key = "primordialTime", Zh = "原初之时", En = "Primordial time", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "primordialTime.png", Desc = "这一元素重现了宇宙最初诞生的瞬间——那些凭空出现、短暂得几乎无法察觉的最初时刻，也正是永恒的开端。",
            },
            new CodexEntry {
                Key = "hypercube", Zh = "超方块", En = "Hypercube", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "hypercube.png", Desc = "一个正方体能装下多少个正方形？一个超正方体又能装下多少个正方体？只要增加一个维度，空间就会变得更加广阔，而这种元素就能帮你实现这一点。",
            },
            new CodexEntry {
                Key = "nihilium", Zh = "虚无", En = "Nihilium", IsMachine = false, Cat = "concept", CatZh = "概念", Icon = "nihilium.png", Desc = "这种元素仅存在于灭亡世界的废墟中，而且数量极其稀少。没人知道它究竟会带来毁灭，还是仅仅预示着毁灭，但似乎只需它的一个原子，就足以令整个文明走向毁灭。",
            },
            new CodexEntry {
                Key = "fizzyWater", Zh = "气泡水", En = "Fizzy water", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "fizzyWater.png", Desc = "既然你已经知道怎么做气泡水了，只要再倒点霉就能喝上美味的柠檬水了。这不是很棒吗？",
            },
            new CodexEntry {
                Key = "acid", Zh = "酸", En = "Acid", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "acid.png", Desc = "一种慷慨的元素，总是乐于分享自己的质子。讽刺的是，它在图鉴里居然被归类为基础元素……",
            },
            new CodexEntry {
                Key = "ice", Zh = "冰", En = "Ice", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "ice.png", Desc = "也许有人会写道，这种元素“凉得像黄瓜”，或者称它为“全场最冷的方块”……但这个图鉴里的双关语，理应内容更加扎实才对。",
            },
            new CodexEntry {
                Key = "xMatter", Zh = "X 物质", En = "X matter", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "xMatter.png", Desc = "来自一维宇宙的物质。在那里，万物只能向左或向右移动。一些勇敢的探险家试图探索这个奇怪的宇宙，但其探险很快就偏离了正轨。",
            },
            new CodexEntry {
                Key = "yMatter", Zh = "Y 物质", En = "Y matter", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "yMatter.png", Desc = "来自一维宇宙的物质。在那里，万物只能向上或向下移动。这个宇宙最终可能会彻底消失：行右生谬误，行左不可留。",
            },
            new CodexEntry {
                Key = "zMatter", Zh = "Z 物质", En = "Z matter", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "zMatter.png", Desc = "来自一维宇宙的物质。在那里，万物只能向前或向后移动。对于生活在二维宇宙中的生灵来说，这种事基本上无法想象。",
            },
            new CodexEntry {
                Key = "3dMatter", Zh = "三维物质", En = "3D matter", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "3dMatter.png", Desc = "这是一种奇特的物质，本该只存在于三维宇宙中。位于这个二维世界里的这个方块，诡异得令人难以直视，更别说想象了。",
            },
            new CodexEntry {
                Key = "tesseract", Zh = "超立方体", En = "Tesseract", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "tesseract.png", Desc = "一个奇特无比的立方体，只能在四维空间中观察到。它在三维空间中只能呈现出自己的投影，而在二维空间中则只能呈现投影的投影。",
            },
            new CodexEntry {
                Key = "strangeParticle", Zh = "奇异粒子", En = "Strange particle", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "strangeParticle.png", Desc = "众所周知，万物都是由夸克构成的——夸克是一种微小的亚微粒子，共有五种类型：锯齿、转角、泡泡糖、魅惑和奇异。这种特定粒子完全由奇异夸克组成，而奇异夸克只有通过人工手段才能制造出来。",
            },
            new CodexEntry {
                Key = "strangeMatter", Zh = "奇异物质", En = "Strange matter", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "strangeMatter.png", Desc = "一种怪异物质，完全由无法归类的奇异粒子构成：倘若有人想把所有元素编成一张周期表，这种元素恐怕得被单独挂到另一面墙上——还得隔上三间屋子那么远。",
            },
            new CodexEntry {
                Key = "strangeStar", Zh = "奇异星", En = "Strange star", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "strangeStar.png", Desc = "一颗完全由奇异物质构成的恒星，其光芒能够转化任何事物。若要在夜空中找到它，请寻找一个形如问号的星座；那颗星就是问号中的点。",
            },
            new CodexEntry {
                Key = "elementOfSurprise", Zh = "惊奇元素", En = "Element of surprise", IsMachine = false, Cat = "misc", CatZh = "杂项", Icon = "elementOfSurprise.png", Desc = "这种元素一旦现身，就会在多元宇宙的边界上打开一道缺口。这道门通往无尽发现、无穷惊喜以及永恒未知，另一侧会有各种意想不到的存在。",
            },
            new CodexEntry {
                Key = "generatorFire", Zh = "火发块机", En = "Generator fire", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "generatorFire.png", Desc = "这台机器可以生产火方块。",
            },
            new CodexEntry {
                Key = "generatorWater", Zh = "水发块机", En = "Generator water", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "generatorWater.png", Desc = "这台机器可以生产水方块。",
            },
            new CodexEntry {
                Key = "generatorEarth", Zh = "土发块机", En = "Generator earth", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "generatorEarth.png", Desc = "这台机器可以生产土方块。",
            },
            new CodexEntry {
                Key = "generatorAir", Zh = "气发块机", En = "Generator air", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "generatorAir.png", Desc = "这台机器可以生产气方块。",
            },
            new CodexEntry {
                Key = "wall", Zh = "墙壁", En = "Wall", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "wall.png", Desc = "墙壁可用于阻挡方块元素，也可以用来装饰。",
            },
            new CodexEntry {
                Key = "backwall", Zh = "背景墙", En = "Backwall", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "backwall.png", Desc = "背景墙可用于装饰工厂。",
            },
            new CodexEntry {
                Key = "conveyor", Zh = "传送带", En = "Conveyor", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "conveyor.png", Desc = "传送带可以让你向任意方向移动元素方块。",
            },
            new CodexEntry {
                Key = "combiner", Zh = "组合机", En = "Combiner", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "combiner.png", Desc = "这台机器可以将方块组合成更复杂的元素。",
            },
            new CodexEntry {
                Key = "disassembler", Zh = "分解机", En = "Disassembler", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "disassembler.png", Desc = "分解机可以自动出售元素方块。",
            },
            new CodexEntry {
                Key = "pusher", Zh = "推推机", En = "Pusher", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "pusher.png", Desc = "可以通过设置推推机来推动符合其条件的元素方块。",
            },
            new CodexEntry {
                Key = "puller", Zh = "拉拉机", En = "Puller", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "puller.png", Desc = "可以通过设置拉拉机来拉取符合其条件的元素方块。",
            },
            new CodexEntry {
                Key = "beacon", Zh = "信标", En = "Beacon", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "beacon.png", Desc = "信标可作为导航菜单中的路径点。",
            },
            new CodexEntry {
                Key = "conveyorToggle", Zh = "转向传送带", En = "Conveyor alternate", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "conveyorToggle.png", Desc = "转向传送带可用于将传送带一分为二。",
            },
            new CodexEntry {
                Key = "conveyorCross", Zh = "交叉传送带", En = "Cross conveyor", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "conveyorCross.png", Desc = "交叉传送带可以让你交叉两条传送带的路线。",
            },
            new CodexEntry {
                Key = "recycler", Zh = "回收机", En = "Recycler", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "recycler.png", Desc = "回收机可以利用副产品方块。",
            },
            new CodexEntry {
                Key = "compactor", Zh = "压缩机", En = "Compactor", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "compactor.png", Desc = "压缩机能提高方块的压缩度，从而提升其在物品栏中的效果。",
            },
            new CodexEntry {
                Key = "teleporter", Zh = "传送机", En = "Teleporter", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "teleporter.png", Desc = "传送机可以短距离传送元素方块。",
            },
            new CodexEntry {
                Key = "gravityPad", Zh = "重力板", En = "Gravity pad", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "gravityPad.png", Desc = "重力板可以改变元素方块所受重力的方向。",
            },
            new CodexEntry {
                Key = "duplicator", Zh = "复制机", En = "Duplicator", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "duplicator.png", Desc = "复制机可以消耗金币来复制某些元素方块。",
            },
            new CodexEntry {
                Key = "miracleMachine", Zh = "奇迹机", En = "Miracle machine", IsMachine = true, Cat = "machine", CatZh = "机器", Icon = "miracleMachine.png", Desc = "奇迹机做的事情有些神秘，不过肯定管用。",
            },
        };
    }
}
