using Atf.NUnit;
using NUnit.Framework;

namespace Atf.Shop.Checks;

[SetUpFixture, NonParallelizable]
public sealed class ShopReportSession : UiReportSession
{
    protected override string ReportTitle => "Practice Shop";
}
