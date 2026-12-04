using Xunit;

public class StorefrontTests
{
    [Fact]
    public void TitleContainsStoreName()
    {
        Assert.Contains("Unlimited Parts", Storefront.Title);
    }
}
