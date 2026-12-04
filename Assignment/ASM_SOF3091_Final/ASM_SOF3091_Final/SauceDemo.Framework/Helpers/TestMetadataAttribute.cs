namespace ClbVo.Framework.Helpers;

/// <summary>Gắn mô tả tính năng, thao tác và kết quả mong đợi ngay tại test method.</summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
public sealed class TestMetadataAttribute : Attribute
{
    public string Feature { get; set; } = "";
    public string Steps { get; set; } = "";
    public string Expected { get; set; } = "";
}
