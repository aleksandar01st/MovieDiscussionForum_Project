using HealthStatusRole.Entity;
using Microsoft.WindowsAzure.Storage.Table;
using Microsoft.WindowsAzure.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Azure;

namespace HealthStatusRole.Repository
{
    public class HealthStatusRepository
    {
        private readonly CloudTable _table;

        public HealthStatusRepository()
        {
            var storageAccount = CloudStorageAccount.Parse(
                CloudConfigurationManager.GetSetting("DataConnectionString"));

            var client = storageAccount.CreateCloudTableClient();
            _table = client.GetTableReference("HealthCheck"); // naziv tvoje tabele
            _table.CreateIfNotExists();
        }

        /// <summary>
        /// Vraća sve slogove iz poslednjih 'hours' sati.
        /// Opcioni filter po ServiceName. Sortira DESC po CheckTime.
        /// </summary>
        public async Task<IList<HealthStatusEntity>> GetLastHoursAsync(int hours = 2, string serviceName = null)
        {
            var since = DateTimeOffset.UtcNow.AddHours(-hours);

            // Filtriramo po PartitionKey i Timestamp (jer je to indexirano),
            // a zatim opcioni filter po ServiceName u memoriji.
            var pkFilter = TableQuery.GenerateFilterCondition("PartitionKey", QueryComparisons.Equal, "Check");
            var tsFilter = TableQuery.GenerateFilterConditionForDate("Timestamp", QueryComparisons.GreaterThanOrEqual, since);
            var filter = TableQuery.CombineFilters(pkFilter, TableOperators.And, tsFilter);

            var query = new TableQuery<HealthStatusEntity>().Where(filter);

            var results = new List<HealthStatusEntity>();
            TableContinuationToken token = null;

            do
            {
                var segment = await _table.ExecuteQuerySegmentedAsync(query, token);
                results.AddRange(segment.Results);
                token = segment.ContinuationToken;
            } while (token != null);

            if (!string.IsNullOrWhiteSpace(serviceName))
            {
                results = results
                    .Where(r => string.Equals(r.ServiceName, serviceName, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            // Sortiraj po CheckTime (ako je prazno, fallback na Timestamp)
            return results
                .OrderByDescending(r => r.CheckTime == default(DateTime) ? r.Timestamp.UtcDateTime : r.CheckTime)
                .ToList();
        }
    }
}