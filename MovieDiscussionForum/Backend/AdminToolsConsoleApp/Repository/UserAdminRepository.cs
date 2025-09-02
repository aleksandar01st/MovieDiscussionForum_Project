using AdminToolsConsoleApp.Entities;
using Microsoft.Azure;
using Microsoft.WindowsAzure.Storage;
using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminToolsConsoleApp.Repository
{
    public class UserAdminRepository
    {
        private readonly CloudTable _table;

        public UserAdminRepository()
        {
            var storageAccount = CloudStorageAccount.Parse(
                CloudConfigurationManager.GetSetting("DataConnectionString"));

            var client = storageAccount.CreateCloudTableClient();
            _table = client.GetTableReference("Users");   // isto ime kao u web roli
            _table.CreateIfNotExists();
        }

        public async Task<UserTableEntity> GetByEmailAsync(string email)
        {
            // Tražimo po Email property-ju (ne po RowKey) da bismo bili agnostični na ključ
            var filter = TableQuery.GenerateFilterCondition("Email", QueryComparisons.Equal, email);
            var query = new TableQuery<UserTableEntity>().Where(filter);

            TableContinuationToken token = null;
            do
            {
                var segment = await _table.ExecuteQuerySegmentedAsync(query, token);
                var user = segment.Results.FirstOrDefault();
                if (user != null) return user;
                token = segment.ContinuationToken;
            } while (token != null);

            return null;
        }

        public async Task<bool> VerifyAuthorByEmailAsync(string email)
        {
            var user = await GetByEmailAsync(email);
            if (user == null) return false;

            if (!user.IsAuthor)
            {
                user.IsAuthor = true;
                var merge = TableOperation.Merge(user);
                await _table.ExecuteAsync(merge);
            }
            return true;
        }
    }
}
