using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Glimmer.Models;

namespace Glimmer.Services
{
    internal class ManagedClient
    {
        private readonly LLUHttpClient _client;
        private LLLULoginResponseAuthTicket? _ticket;
        private LLUUserInfo? _userInfo;

        public ManagedClient(string email, string password)
        {
            _client = new LLUHttpClient(email, password);
        }

        public async Task<BloodGlucoseReading> GetLastValueAsync()
        {
            var connections = await GetConnectionsAsync().ConfigureAwait(false);

            if (connections?.Data == null || connections.Data.Count == 0)
            {
                throw new InvalidOperationException("no patient connections found");
            }

            var measurement = connections.Data[0].GlucoseMeasurement;

            var bgr = new BloodGlucoseReading
            {
                Value = measurement.Value,
                Timestamp = measurement.Timestamp
            };

            return bgr;
        }

        public async Task<BloodGlucoseGraph> GetGraphValuesAsync()
        {
            var values = new List<BloodGlucoseReading>();

            var connections = await GetConnectionsAsync().ConfigureAwait(false);

            if (connections?.Data == null || connections.Data.Count == 0)
            {
                throw new InvalidOperationException("could not find any patient connections");
            }

            var patientId = connections.Data[0].PatientID;
            var graphResponse = await _client.GetGraphAsync(await GetAuthTicketAsync().ConfigureAwait(false), patientId).ConfigureAwait(false);

            if (graphResponse?.Data?.GraphData != null)
            {
                foreach (var item in graphResponse.Data.GraphData)
                {
                    values.Add(new BloodGlucoseReading
                    {
                        Value = item.Value,
                        Timestamp = item.Timestamp
                    });
                }
            }

            return new BloodGlucoseGraph
            {
                PatientID = patientId,
                Values = values
            };
        }

        private async Task<LLUConnectionsResponse> GetConnectionsAsync()
        {
            var ticket = await GetAuthTicketAsync().ConfigureAwait(false);

            if (_userInfo == null)
            {
                throw new InvalidOperationException("user info is not available");
            }

            var connections = await _client.GetConnectionsAsync(ticket, _userInfo.ID).ConfigureAwait(false);
            return connections ?? throw new InvalidOperationException("null response received from connections endpoint");
        }

        private async Task LoginAsync()
        {
            var lr = await _client.LoginAsync().ConfigureAwait(false);

            if (lr == null)
            {
                throw new InvalidOperationException("null response received from login endpoint");
            }

            _ticket = lr.Data.AuthTicket;
            _userInfo = lr.Data.User;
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
