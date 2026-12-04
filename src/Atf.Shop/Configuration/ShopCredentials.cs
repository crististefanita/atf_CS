using System.Text;

namespace Atf.Shop.Configuration;

/// <summary>Local synthetic Shop credentials with a redacted diagnostic representation.</summary>
public sealed class ShopCredentials
{
    public string Email { get; }
    public string Password { get; }
    public string FirstName { get; }
    public string LastName { get; }

    private ShopCredentials(string email, string password, string firstName, string lastName)
    {
        if (!email.Contains('@') || password.Length < 8 || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new InvalidDataException("Shop fixture credentials are incomplete. Credential values are withheld.");
        Email = SingleLine(email);
        Password = SingleLine(password);
        FirstName = SingleLine(firstName);
        LastName = SingleLine(lastName);
    }

    public static ShopCredentials Synthetic()
    {
        var token = Guid.NewGuid().ToString("N");
        return new ShopCredentials($"atf-shop-{token}@example.test", "Atf!" + token, "ATF", "Customer");
    }

    public static ShopCredentials Load(string path)
    {
        if (!File.Exists(path))
            throw new InvalidOperationException("Run the explicit Shop fixture bootstrap before existing-account qualification.");
        var settings = ShopProperties.Read(path);
        return new ShopCredentials(ShopProperties.Require(settings, "email"), ShopProperties.Require(settings, "password"),
            ShopProperties.Require(settings, "firstName"), ShopProperties.Require(settings, "lastName"));
    }

    public void SaveNew(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        using var output = new StreamWriter(new FileStream(path, FileMode.CreateNew, FileAccess.Write), new UTF8Encoding(false));
        output.WriteLine("email=" + Email);
        output.WriteLine("password=" + Password);
        output.WriteLine("firstName=" + FirstName);
        output.WriteLine("lastName=" + LastName);
    }

    public override string ToString() => "Synthetic Shop credentials [redacted]";

    private static string SingleLine(string value) => value.Contains('\r') || value.Contains('\n')
        ? throw new InvalidDataException("Shop credentials must use single-line values.")
        : value;
}
