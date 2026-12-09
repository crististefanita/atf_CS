using Atf.NUnit;
using NUnit.Framework;

[SetUpFixture, NonParallelizable]
public sealed class ShopReportSession : UiReportSession
{
    protected override string ReportTitle => "Practice Shop";
}
