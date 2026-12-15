using System.Windows.Controls;

namespace FactoryToolbox
{
    // 物品查看器页：后续用于浏览单个材料/物品的详情，当前为占位骨架，内容区留空待接入。
    public sealed class ItemViewerPage : Page
    {
        public ItemViewerPage()
        {
            Content = new Grid();
        }

        public void RenderLanguage()
        {
            // 占位页，无需文案刷新。
        }

        internal void Verify() { }
    }
}
