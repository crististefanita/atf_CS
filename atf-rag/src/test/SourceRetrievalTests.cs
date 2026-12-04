using System.Security.Cryptography;
using Atf.Rag;

namespace Atf.Rag.Checks;

public sealed class SourceRetrievalTests
{
    private DirectoryInfo root = null!;

    [SetUp]
    public void CreateRoot() => root = Directory.CreateTempSubdirectory("atf-rag-");

    [TearDown]
    public void DeleteRoot() => root.Delete(recursive: true);

    [Test]
    public void CitationsBindExactBytesAndIgnoreGeneratedAndPrivateFiles()
    {
        const string file = "atf-shop/src/main/Order.cs";
        Write(file, "namespace Atf.Shop;\nclass Order { /* independent total */ }\n");
        Write("atf-shop/README.md", "Shop owns the order flow.\n");
        Write("atf-shop/src/test/OrderTest.cs", "class OrderTest {}\n");
        Write("atf-shop/bridge/private-integration.md", "independent total");
        Write("config/dotnet/Build.props", "<TargetFramework>net10.0</TargetFramework>");
        Write("config/dotnet/Packages.props", "<ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>");
        Write("config/account.local.properties", "independent total");
        Write("artifacts/runs/report.html", "independent total");
        Write("atf-shop/src/main/obj/Generated.cs", "independent total");

        Assert.That(SourceRetrieval.Inventory(root.FullName), Is.EqualTo(new[]
        {
            "atf-shop/README.md", file, "atf-shop/src/test/OrderTest.cs", "config/dotnet/Build.props",
            "config/dotnet/Packages.props"
        }));

        var citation = SourceRetrieval.Retrieve(root.FullName, "independent total", 5).Single();
        Assert.That(citation.Path, Is.EqualTo(file));
        Assert.That(citation.FirstLine, Is.EqualTo(1));
        Assert.That(citation.LastLine, Is.EqualTo(2));
        Assert.That(citation.Sha256, Is.EqualTo(Digest(file)));
        Write(file, "class Order { /* revised total */ }\n");
        Assert.That(SourceRetrieval.Retrieve(root.FullName, "total", 5).Single().Sha256, Is.Not.EqualTo(citation.Sha256));
    }

    [Test]
    public void DeclaredContextCannotSelectPrivateGeneratedOrEscapedFiles()
    {
        Write("config/public.json", "{ \"context\": \"source\" }");
        Write("config/account.local.properties", "source");
        Write("target/generated.cs", "source");

        Assert.That(SourceRetrieval.Inventory(root.FullName), Is.Empty);
        Assert.That(SourceRetrieval.Retrieve(root.FullName, "source", 1, ["config/public.json"]).Single().Path,
            Is.EqualTo("config/public.json"));
        foreach (var file in new[] { "config/account.local.properties", "target/generated.cs", "config/../outside.cs", "/other/Root.cs" })
            Assert.Throws<ArgumentException>(() => SourceRetrieval.Inventory(root.FullName, [file]));
    }

    [Test]
    public void SearchMatchesWholeWordsAndIdentifierSegments()
    {
        const string file = "src/Atf.Shop/CartTotal.cs";
        Write("docs/Glossary.md", "Cartography totals on this guide.\n");
        Write(file, "class CartTotal { /* UI amount */ }\n");

        var citation = SourceRetrieval.Retrieve(root.FullName, "cart total UI", 5).Single();
        Assert.That(citation.Path, Is.EqualTo(file));
        Assert.That(citation.Matches, Is.EqualTo(3));
        Assert.That(SourceRetrieval.Retrieve(root.FullName, "UI", 5).Single().Path, Is.EqualTo(file));
    }

    [Test]
    public void RomanizedQueryKeepsOriginalUtf8AndLineBounds()
    {
        const string file = "docs/Checkout.md";
        const string original = "Țară\nDate pentru factură";
        Write(file, original + "\n");
        foreach (string query in new[] { "țară", "TARA" })
        {
            var citation = SourceRetrieval.Retrieve(root.FullName, query, 5).Single();
            Assert.That(citation.Excerpt, Is.EqualTo(original));
            Assert.That(citation.Sha256, Is.EqualTo(Digest(file)));
            Assert.That(citation.LastLine, Is.EqualTo(2));
        }
    }

    private void Write(string file, string content)
    {
        string path = Path.Combine(root.FullName, file);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content);
    }

    private string Digest(string file) =>
        Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(root.FullName, file))));
}
