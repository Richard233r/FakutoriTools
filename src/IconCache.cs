using System.Collections.Generic;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace FactoryToolbox
{
    // 内嵌图标解码缓存：同一张 PNG 只解码一次并冻结，避免每次切换分类/材料都重复解码。
    public static class IconCache
    {
        private static readonly Dictionary<string, BitmapSource> CodexIcons = new Dictionary<string, BitmapSource>();
        private static readonly Dictionary<string, BitmapSource> RecipeIcons = new Dictionary<string, BitmapSource>();

        public static BitmapSource Codex(string name) => Get("CodexIcons.", CodexIcons, name);

        public static BitmapSource Recipe(string name) => Get("RecipeIcons.", RecipeIcons, name);

        private static BitmapSource Get(string prefix, Dictionary<string, BitmapSource> cache, string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            if (cache.TryGetValue(name, out var hit)) return hit;

            var asm = Assembly.GetExecutingAssembly();
            BitmapSource bitmap;
            using (var stream = asm.GetManifestResourceStream(prefix + name))
            {
                if (stream == null) return null;
                bitmap = BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
            }
            if (bitmap.CanFreeze) bitmap.Freeze();
            cache[name] = bitmap;
            return bitmap;
        }
    }
}
