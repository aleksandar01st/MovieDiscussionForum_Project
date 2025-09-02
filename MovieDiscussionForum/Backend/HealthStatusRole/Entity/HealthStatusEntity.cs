using Microsoft.WindowsAzure.Storage.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HealthStatusRole.Entity
{
    public class HealthStatusEntity : TableEntity
    {
        // PartitionKey = "Check"
        // RowKey = GUID
        public string ServiceName { get; set; }   // npr. "NotificationServiceRole"
        public DateTime CheckTime { get; set; }   // UTC vreme koje si ti upisao
        public string Status { get; set; }        // "OK" ili "NOT_OK"
    }
}