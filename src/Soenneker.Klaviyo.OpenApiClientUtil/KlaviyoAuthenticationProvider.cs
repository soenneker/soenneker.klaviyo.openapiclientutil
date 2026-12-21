using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;

namespace Soenneker.Klaviyo.OpenApiClientUtil;

internal sealed class KlaviyoAuthenticationProvider(IConfiguration configuration, Uri baseAddress) : IAuthenticationProvider
{
    public Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object>? additionalAuthenticationContext = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Uri uri = request.URI;
        ReadOnlySpan<char> prefix = baseAddress.AbsolutePath.AsSpan().TrimEnd('/');
        string path = uri.AbsolutePath;
        if (uri.Scheme != Uri.UriSchemeHttps || !uri.Authority.Equals(baseAddress.Authority, StringComparison.OrdinalIgnoreCase) ||
            path.Length <= prefix.Length || path[prefix.Length] != '/' || !path.AsSpan().StartsWith(prefix, StringComparison.Ordinal))
            throw new InvalidOperationException("Klaviyo credentials may only be sent to the configured HTTPS API base URL.");


        string apiKey = Required("Klaviyo:ApiKey");
        request.Headers.Remove("Authorization");
        request.Headers.Add("Authorization", "Klaviyo-API-Key " + apiKey);
        request.Headers.TryAdd("revision", configuration["Klaviyo:Revision"] ?? "2026-10-15");

        return Task.CompletedTask;
    }

    private string Required(string key)
    {
        string? value = configuration[key];
        return !string.IsNullOrWhiteSpace(value) ? value
            : throw new InvalidOperationException(key + " is required.");
    }
}
