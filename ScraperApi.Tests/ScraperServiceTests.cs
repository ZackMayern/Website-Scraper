using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using ScraperApi.Services;
using Xunit;

namespace ScraperApi.Tests;

public sealed class ScraperServiceTests
{
    [Fact]
    public async Task ScrapePageAsync_RejectsInvalidPage()
    {
        var service = CreateService("{}", _ => true);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.ScrapePageAsync(0));
    }

    [Fact]
    public async Task ScrapePageAsync_ReturnsEmptyListWhenNoCardsExist()
    {
        var service = CreateService("<html><body></body></html>", _ => true);

        var result = await service.ScrapePageAsync(1);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ScrapePageAsync_ParsesAndNormalizesProductCards()
    {
        const string html = """
            <div class="product-card">
              <a class="card-header" href="/products/123">View</a>
              <h4 class="title">Racing World</h4>
              <p class="category"><span>Action</span><span>Racing</span></p>
              <p class="description">Fast cars and tracks</p>
              <div class="price-wrapper">&euro; 12,50</div>
            </div>
            """;
        var requestedUris = new List<Uri>();
        var service = CreateService(html, uri => { requestedUris.Add(uri); return true; });

        var result = await service.ScrapePageAsync(2);

        var listing = Assert.Single(result);
        Assert.Equal(123, listing.SourceId);
        Assert.Equal("Racing World", listing.Title);
        Assert.Equal(["Action", "Racing"], listing.Genres);
        Assert.Equal("Fast cars and tracks", listing.Description);
        Assert.Equal(12.50m, listing.Price);
        Assert.Equal("https://sandbox.oxylabs.io/products/123", listing.SourceUrl);
        Assert.Contains(requestedUris, uri => uri.AbsoluteUri == "https://sandbox.oxylabs.io/products?page=2");
    }

    [Fact]
    public async Task ScrapePageAsync_SkipsMalformedCards()
    {
        const string html = """
            <div class="product-card">
              <a class="card-header" href="/products/not-a-number">View</a>
              <h4 class="title">Broken</h4>
              <p class="category"><span>Test</span></p>
              <p class="description">Broken item</p>
              <div class="price-wrapper">&euro; 10,00</div>
            </div>
            """;
        var service = CreateService(html, _ => true);

        var result = await service.ScrapePageAsync(1);

        Assert.Empty(result);
    }

    private static ScraperService CreateService(string html, Func<Uri, bool> onRequest)
    {
        var handler = new StubHttpMessageHandler(async request =>
        {
            Assert.True(onRequest(request.RequestUri!));
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(html, Encoding.UTF8, "text/html")
            };
        });
        return new ScraperService(
            new HttpClient(handler),
            NullLogger<ScraperService>.Instance);
    }

    private sealed class StubHttpMessageHandler(
        Func<HttpRequestMessage, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return handler(request);
        }
    }
}
