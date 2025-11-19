using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Glimmer.Models;

namespace Glimmer.Services
{
    internal class ManagedClient
    {
        private readonly LLUHttpClient? _client;
        private readonly ITokenCacheService _tokenCache;
        private LLLULoginResponseAuthTicket? _ticket;
        private LLUUserInfo? _userInfo;
        private string? _email;

        /// <summary>
        /// Create a ManagedClient with email and password credentials
        /// </summary>
        public ManagedClient(string email, string password, ITokenCacheService tokenCache)
        {
            _email = email;
            _client = new LLUHttpClient(email, password);
            _tokenCache = tokenCache;
        }

        /// <summary>
        /// Create a ManagedClient with a pre-loaded token
        /// </summary>
        public ManagedClient(LLLULoginResponseAuthTicket ticket, string email, string userId, ITokenCacheService tokenCache)
        {
            _ticket = ticket ?? throw new ArgumentNullException(nameof(ticket));
            _email = email;
            _userInfo = new LLUUserInfo { ID = userId };
            _tokenCache = tokenCache;
            
            // Create a dummy HTTP client for making API calls with the cached token
            // We don't need real credentials since we already have a valid token
            // The account-id header will be calculated from the userId, not the dummy credentials
            _client = new LLUHttpClient("dummy@example.com", "dummy");
        }

        public async Task<BloodGlucoseReading> GetLastValueAsync()
        {
            var connections = await GetConnectionsAsync().ConfigureAwait(false);

            if (connections?.Data == null || connections.Data.Count == 0)
            {
                throw new InvalidOperationException("no patient connections found");
            }

            var measurement = connections.Data[0].GlucoseMeasurement;

            var bgr = new BloodGlucoseReading(measurement);
            return bgr;
        }

        private async Task<LLUConnectionsResponse> GetConnectionsAsync()
        {
            var ticket = await GetAuthTicketAsync().ConfigureAwait(false);

            if (_userInfo == null)
            {
                throw new InvalidOperationException("user info is not available");
            }

            if (_client == null)
            {
                throw new InvalidOperationException("HTTP client is not available");
            }

            var connections = await _client.GetConnectionsAsync(ticket, _userInfo.ID).ConfigureAwait(false);
            return connections ?? throw new InvalidOperationException("null response received from connections endpoint");
        }

        private async Task LoginAsync()
        {
            if (_client == null)
            {
                throw new InvalidOperationException("Cannot login without credentials");
            }

            var lr = await _client.LoginAsync().ConfigureAwait(false);

            if (lr == null)
            {
                throw new InvalidOperationException("null response received from login endpoint");
            }

            _ticket = lr.Data.AuthTicket;
            _userInfo = lr.Data.User;

            // Cache the token for future use
            if (_email != null)
            {
                await _tokenCache.SaveTokenAsync(_ticket, _email, _userInfo?.ID ?? "").ConfigureAwait(false);
            }
        }

        private async Task<LLLULoginResponseAuthTicket> GetAuthTicketAsync()
        {
            var expired = true;

            if (_ticket != null)
            {
                // consider ticket expired if <= 1 day to expiry (same logic as Go code)
                expired = _ticket.DaysToExpiry() <= 1;
            }

            if (!expired && _ticket != null)
            {
                return _ticket;
            }

            await LoginAsync().ConfigureAwait(false);

            if (_ticket == null)
            {
                throw new InvalidOperationException("failed to obtain auth ticket");
            }

            return _ticket;
        }
    }
}
