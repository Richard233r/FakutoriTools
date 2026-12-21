namespace FactoryToolbox
{
    internal static class AppVersion
    {
        internal const string Number = "15.2";
        internal const string AssemblyVersion = "15.2.0.0";
        internal static string Label(bool english) { return (english ? "Factory Toolbox v" : "万物工厂工具箱 v") + Number; }
        internal static string Label(string language) { return Label(language == "en-US"); }
    }
}