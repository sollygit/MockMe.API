using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MockMe.API.Settings;
using MockMe.Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace MockMe.API.Services
{
    public interface IBookOwnerService
    {
        Task<IReadOnlyCollection<BookOwner>> GetAllAsync();
    }

    public class BookOwnerService : IBookOwnerService
    {
        private readonly ILogger<BookOwnerService> _logger;
        private readonly IMemoryCache _cache;
        private readonly IOptions<BupaSettings> _settings;
        private readonly IHttpClientFactory _httpClientFactory;

        public BookOwnerService(
            ILogger<BookOwnerService> logger,
            IMemoryCache cache,
            IOptions<BupaSettings> settings,
            IHttpClientFactory httpClientFactory)
        {
            (_logger, _cache, _settings, _httpClientFactory) = (
                logger ?? throw new ArgumentNullException(nameof(logger)),
                cache ?? throw new ArgumentNullException(nameof(cache)),
                settings ?? throw new ArgumentNullException(nameof(settings)),
                httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory)));
        }

        public Task<IReadOnlyCollection<BookOwner>> GetAllAsync()
        {
            // Cache items
            return _cache.GetOrCreateAsync("BookOwners", async entry =>
            {
                entry.SlidingExpiration = TimeSpan.FromMinutes(_settings.Value.Cache);
                return await CacheAllAsync();
            });
        }

        private async Task<IReadOnlyCollection<BookOwner>> CacheAllAsync(CancellationToken cancellationToken = default)
        {
            var httpClient = _httpClientFactory.CreateClient("BupaClient");

            using var response = await httpClient.GetAsync("v1/bookowners", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to retrieve book owners. StatusCode: {StatusCode}", response.StatusCode);
                throw new ServiceException(response.StatusCode, $"GetAllAsync StatusCode: {response.StatusCode}");
            }

            var jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            jsonOptions.Converters.Add(new JsonStringEnumConverter());
            var bookOwners = await response.Content.ReadFromJsonAsync<List<BookOwner>>(jsonOptions, cancellationToken) ?? [];

            _logger.LogDebug("Retrieved {Count} book owners", bookOwners.Count);

            return bookOwners;
        }
    }
}
