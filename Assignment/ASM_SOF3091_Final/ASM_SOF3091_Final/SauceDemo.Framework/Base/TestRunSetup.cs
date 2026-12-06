using ClbVo.Framework.Helpers;

namespace ClbVo.Framework;

/// <summary>Fixture cấp namespace: xuất HTML và Excel một lần sau khi toàn bộ test kết thúc.</summary>
[SetUpFixture]
public sealed class TestRunSetup
{
    [OneTimeSetUp]
    public void BatDauLuotKiemThuMoi() => TestExecutionTracker.BatDauLuotMoi();

    [OneTimeTearDown]
    public void GenerateReportsAfterAllTests() => ReportGenerator.Generate();
}
