namespace LightUi.Controls;

/// <summary>
/// ListBox / TreeView 的滚动条排布附加属性。
/// <para>
/// 库自带的 <c>LightUiScrollViewerTemplate</c> 让内容区横跨滚动条的两列，条目宽度不随滚动条出现/消失变化；
/// 滚动条本身叠在内容上。
/// </para>
/// <para>
/// <see cref="GutterProperty"/> 决定条目右侧要不要留出 <c>ScrollBarGutter</c>(12) 的空白带走滚动条：
/// 默认 <c>False</c> —— 不留空白，条目铺满整宽，滚动条直接叠在条目右边缘上；
/// 写 <c>True</c> —— 条目右侧固定留出 12 的空白，滚动条叠在留白上、不压住条目。
/// 两种情况下条目宽度都不随滚动条出现/消失而变。
/// </para>
/// <code>
/// &lt;ListBox ui:ScrollViewerHelper.Gutter="True" ItemsSource="{Binding Items}" /&gt;
/// </code>
/// 可继承：写在窗口/容器上会对里面的 ListBox / TreeView 一并生效。
/// </summary>
public static class ScrollViewerHelper
{
    public static readonly DependencyProperty GutterProperty =
        DependencyProperty.RegisterAttached(
            "Gutter",
            typeof(bool),
            typeof(ScrollViewerHelper),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

    public static bool GetGutter(DependencyObject element) =>
        (bool)element.GetValue(GutterProperty);

    public static void SetGutter(DependencyObject element, bool value) =>
        element.SetValue(GutterProperty, value);
}
