using Atf.ShopContracts;

namespace Atf.ShopContracts.Checks;

public sealed class OrderExpectationTests
{
    [Test]
    public void TotalsAreFixedBeforeTheCreatedOrderIsObserved()
    {
        var order = OrderExpectation.FromUi("12.35", 2);
        Assert.That(order.Total, Is.EqualTo(24.70m));
        Assert.That(OrderExpectation.Money("$24.70", order.Total), Is.True);
        foreach (var invalid in new[] { "$24.71", "24.70", "$2,470", "$24.70 extra" })
            Assert.That(OrderExpectation.Money(invalid, order.Total), Is.False);
        Assert.Throws<InvalidDataException>(() => OrderExpectation.FromUi("1,234.50", 2));
        Assert.Throws<ArgumentOutOfRangeException>(() => OrderExpectation.FromUi("0.00", 2));
    }

    [Test]
    public void InvoiceTokensRejectPrefixesAmbiguityAndDamagedIdentifiers()
    {
        Assert.That(OrderExpectation.Invoice("Thanks for your order! INV-202600001."), Is.EqualTo("INV-202600001"));
        foreach (var invalid in new[] { "INV-", "prefixINV-123", "X-INV-123", "INV-1/extra", "INV-1 INV-2", "Thanks for your order!" })
            Assert.That(OrderExpectation.Invoice(invalid), Is.Empty, invalid);
    }
}
