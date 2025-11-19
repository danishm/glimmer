using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Glimmer.Models;
using Windows.Storage;
using System.Text.Json;

namespace Glimmer.Services
{
    public interface ITokenCacheService
    {
        Task SaveTokenAsync(LLLULoginResponseAuthTicket ticket, string email, string userId = "");
        Task<(LLLULoginResponseAuthTicket? Ticket, string? Email, string? UserId)> LoadTokenAsync();
        Task ClearTokenAsync();
        bool HasValidToken();
    }

    public class TokenCacheService : ITokenCacheService
    {
        private const string TokenKey = "cached_token";
        private const string EmailKey = "cached_email";
        private const string UserIdKey = "cached_user_id";
        
        private readonly ApplicationDataContainer _settings;
        private LLLULoginResponseAuthTicket? _cachedTicket;
        private string? _cachedEmail;
        private string? _cachedUserId;

        public TokenCacheService()
        {
            _settings = ApplicationData.Current.LocalSettings;
        }

        public async Task SaveTokenAsync(LLLULoginResponseAuthTicket ticket, string email, string userId = "")
        {
            try
            {
                var ticketJson = JsonSerializer.Serialize(ticket);
                _settings.Values[TokenKey] = ticketJson;
                _settings.Values[EmailKey] = email;
                if (!string.IsNullOrEmpty(userId))
                {
                    _settings.Values[UserIdKey] = userId;
                }
                
                _cachedTicket = ticket;
                _cachedEmail = email;
                _cachedUserId = userId;
                
                Debug.WriteLine($"Token cached successfully for {email} with userId: {userId}");
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to save token: {ex}");
                throw;
            }
        }

        public async Task<(LLLULoginResponseAuthTicket? Ticket, string? Email, string? UserId)> LoadTokenAsync()
        {
            try
            {
                // Check memory cache first
                if (_cachedTicket != null && _cachedEmail != null)
                {
                    Debug.WriteLine($"Returning token from memory cache for {_cachedEmail}");
                    return (_cachedTicket, _cachedEmail, _cachedUserId);
                }

                // Try to load from storage
                if (_settings.Values.TryGetValue(TokenKey, out var tokenObj) &&
                    _settings.Values.TryGetValue(EmailKey, out var emailObj))
                {
                    var ticketJson = tokenObj as string;
                    var email = emailObj as string;

                    if (!string.IsNullOrEmpty(ticketJson) && !string.IsNullOrEmpty(email))
                    {
                        var ticket = JsonSerializer.Deserialize<LLLULoginResponseAuthTicket>(ticketJson);
                        if (ticket != null)
                        {
                            _cachedTicket = ticket;
                            _cachedEmail = email;
                            
                            // Try to load user ID if available
                            if (_settings.Values.TryGetValue(UserIdKey, out var userIdObj))
                            {
                                _cachedUserId = userIdObj as string;
                            }
                            
                            // If no userId in cache, clear the cache since it's in old format
                            if (string.IsNullOrEmpty(_cachedUserId))
                            {
                                Debug.WriteLine($"Old cache format detected (no userId), clearing cache");
                                await ClearTokenAsync();
                                return (null, null, null);
                            }
                            
                            Debug.WriteLine($"Token loaded from storage for {email} with userId: {_cachedUserId}");
                            return (ticket, email, _cachedUserId);
                        }
                    }
                }

                Debug.WriteLine("No cached token found");
                return (null, null, null);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to load token: {ex}");
                return (null, null, null);
            }
        }

        public async Task ClearTokenAsync()
        {
            try
            {
                _settings.Values.Remove(TokenKey);
                _settings.Values.Remove(EmailKey);
                _settings.Values.Remove(UserIdKey);
                _cachedTicket = null;
                _cachedEmail = null;
                _cachedUserId = null;
                
                Debug.WriteLine("Token cache cleared");
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to clear token: {ex}");
            }
        }

        public bool HasValidToken()
        {
            if (_cachedTicket == null)
            {
                return false;
            }

            // Token is valid if >= 1 day to expiry
            bool isValid = _cachedTicket.DaysToExpiry() >= 1;
            Debug.WriteLine($"Token validity check: {isValid} (days to expiry: {_cachedTicket.DaysToExpiry()})");
            return isValid;
        }

        public string? GetCachedUserId()
        {
            return _cachedUserId;
        }
    }
}
