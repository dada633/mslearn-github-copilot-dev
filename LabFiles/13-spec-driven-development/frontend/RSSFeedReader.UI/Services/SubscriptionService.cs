using System.Net.Http.Json;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionService(HttpClient httpClient)
{
    public async Task<List<string>> AddAsync(string url)
    {
        var trimmedUrl = url?.Trim();
        if (string.IsNullOrWhiteSpace(trimmedUrl)
            || !Uri.TryCreate(trimmedUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Enter a valid HTTP or HTTPS feed URL.", nameof(url));
        }

        var response = await httpClient.PostAsJsonAsync("subscriptions", new { url = trimmedUrl });
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<string>>() ?? [];
    }
}
