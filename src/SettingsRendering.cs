using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Wpf.Ui.Controls;
using MessageBox = System.Windows.MessageBox;

namespace FactoryToolbox
{
    // Settings cards built from Fluent cards, expanders, toggles and buttons.
    // Network proxy and storage sections are intentionally absent from this build.
    public sealed partial class SettingsController
    {
        // The settings page only ever shows the file name of the chosen background: no folder,
        // no drive, no long path, whatever the saved value looks like.
        internal static string ShortImageName(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return "";
            string trimmed = path.Trim().Trim('"').Trim(' ', '\t');
            while (trimmed.EndsWith("\\") || trimmed.EndsWith("/")) trimmed = trimmed.Substring(0, trimmed.Length - 1);
            string name = Path.GetFileName(trimmed);
            if (string.IsNullOrEmpty(name))
            {
                string[] segments = trimmed.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);
                name = segments.Length > 0 ? segments[segments.Length - 1] : "";
            }
            return name;
        }

        private System.Windows.Controls.TextBlock Text(string value, bool secondary)
        {
            var text = new System.Windows.Controls.TextBlock { Text = value, TextWrapping = TextWrapping.Wrap };
            text.SetResourceReference(System.Windows.Controls.TextBlock.ForegroundProperty, secondary ? "TextFillColorTertiaryBrush" : "TextFillColorPrimaryBrush");
            if (secondary) { text.FontSize = 12; text.Margin = new Thickness(0, 4, 0, 0); }
            return text;
        }
        private StackPanel Header(string title, string description)
        {
            StackPanel header = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            header.Children.Add(Text(title, false)); header.Children.Add(Text(description, true)); return header;
        }
        private void OriginalCard(string title, string description, UIElement control, SymbolRegular symbol)
        {
            SectionCount++;
            FrameworkElement element = control as FrameworkElement;
            if (element != null) element.Margin = new Thickness(16, 0, 36, 0);
            content.Children.Add(new CardControl { Margin = new Thickness(0, 0, 0, 12), Header = Header(title, description), Icon = new SymbolIcon(symbol), Content = control });
        }
        private ToggleSwitch Switch(bool value, Action<bool> changed)
        {
            var toggle = new ToggleSwitch { IsChecked = value, VerticalAlignment = VerticalAlignment.Center };
            toggle.Checked += delegate { if (!loading) changed(true); };
            toggle.Unchecked += delegate { if (!loading) changed(false); }; return toggle;
        }
        private Grid Row(string title, string description, UIElement control)
        {
            Grid row = new Grid { Margin = new Thickness(16) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(Header(title, description)); Grid.SetColumn(control, 1);
            FrameworkElement e = control as FrameworkElement; if (e != null) { e.Margin = new Thickness(16, 0, 24, 0); e.VerticalAlignment = VerticalAlignment.Center; }
            row.Children.Add(control); return row;
        }
        private System.Windows.Controls.Button FluentButton(string title, Action action)
        {
            var button = new Wpf.Ui.Controls.Button { Content = title, VerticalAlignment = VerticalAlignment.Center };
            button.Click += delegate { action(); }; return button;
        }
        private CardExpander OriginalExpander(string title, string description, SymbolRegular symbol, StackPanel body)
        {
            SectionCount++;
            var expander = new CardExpander { Header = Header(title, description), Icon = new SymbolIcon(symbol), Margin = new Thickness(0, 0, 0, 12), ContentPadding = new Thickness(0), Content = body };
            content.Children.Add(expander); return expander;
        }
        private void Divider(StackPanel parent) { parent.Children.Add(new Separator { Margin = new Thickness(-18, 0, -18, 0), BorderThickness = new Thickness(0, 1, 0, 0) }); }
        private void Render()
        {
            loading = true; content.Children.Clear(); SectionCount = 0;
            content.Margin = (Thickness)Application.Current.FindResource("PagePadding");
            Heading(L("软件设置", "Software settings"));
            ComboBox language = Combo(new[] { "简体中文", "English" }, new[] { "zh-CN", "en-US" }, settings.Language, delegate(string mode) { settings.Language = mode; Save(); translateNavigation(mode); Render(); }); language.Width = 200;
            OriginalCard(L("软件UI语言", "UI Language"), "UI Language", language, SymbolRegular.Globe24);

            OriginalCard(L("主窗口背景", "Window background"), L("内置封面图固定展示，不透明度 30%，不可更换", "Built-in cover art at a fixed 30% opacity; not configurable"), Text(L("背景为内置封面图，不透明度固定 30%。", "The background is the built-in cover art at a fixed 30% opacity."), true), SymbolRegular.Image24);

            OriginalCard(L("退出时最小化到系统托盘", "Minimize to tray on close"), L("启用后关闭窗口继续运行，右键托盘图标退出", "Close to hide; right-click the tray icon to exit"), Switch(settings.ExitToTray, delegate(bool enabled) { settings.ExitToTray = enabled; Save(); }), SymbolRegular.WindowApps24);
            Heading(L("帮助", "Help"));
            OriginalCard(L("更新日志", "Changelog"), L("当前版本 " + AppVersion.Label(false), "Current version: " + AppVersion.Label(true)), FluentButton(L("查看更新日志", "View changelog"), delegate { ChangelogDialog.Show(window, settings.Language); }), SymbolRegular.DocumentBulletList24);
            OriginalCard(L("关于万物工厂工具箱", "About Factory Toolbox"), L("查看作者资料、项目概况与许可证信息", "Author, overview and license information"), FluentButton(L("查看", "View"), delegate { ChangelogDialog.ShowAbout(window, settings.Language); }), SymbolRegular.Info24);
            loading = false;
        }
    }
}
