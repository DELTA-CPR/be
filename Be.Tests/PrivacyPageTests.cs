using System.Net;

namespace Be.Tests;

public sealed class PrivacyPageTests(GameFactory factory)
{
    [Fact]
    public async Task Privacy_notice_is_public_html_with_publisher_and_deletion_contact()
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync("/privacy.html");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/html", response.Content.Headers.ContentType?.MediaType);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("Game of Tag", html);
        Assert.Contains("DELTA", html);
        Assert.Contains("mailto:info@delta-skola.cz", html);
        Assert.Contains("výmaz", html);
    }
}
