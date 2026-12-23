// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CacheLoadTaskInfo : TeaModel {
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        [NameInMap("completedFiles")]
        [Validation(Required=false)]
        public long? CompletedFiles { get; set; }

        [NameInMap("database")]
        [Validation(Required=false)]
        public string Database { get; set; }

        [NameInMap("enumeratedFiles")]
        [Validation(Required=false)]
        public long? EnumeratedFiles { get; set; }

        [NameInMap("enumerationDone")]
        [Validation(Required=false)]
        public bool? EnumerationDone { get; set; }

        [NameInMap("extraOptions")]
        [Validation(Required=false)]
        public Dictionary<string, string> ExtraOptions { get; set; }

        [NameInMap("failedFiles")]
        [Validation(Required=false)]
        public long? FailedFiles { get; set; }

        [NameInMap("lastError")]
        [Validation(Required=false)]
        public string LastError { get; set; }

        [NameInMap("loadedBytes")]
        [Validation(Required=false)]
        public long? LoadedBytes { get; set; }

        [NameInMap("path")]
        [Validation(Required=false)]
        public string Path { get; set; }

        [NameInMap("startedAt")]
        [Validation(Required=false)]
        public long? StartedAt { get; set; }

        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        [NameInMap("table")]
        [Validation(Required=false)]
        public string Table { get; set; }

        [NameInMap("taskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        [NameInMap("taskUpdatedAt")]
        [Validation(Required=false)]
        public long? TaskUpdatedAt { get; set; }

        [NameInMap("totalBytes")]
        [Validation(Required=false)]
        public long? TotalBytes { get; set; }

        [NameInMap("totalFiles")]
        [Validation(Required=false)]
        public long? TotalFiles { get; set; }

    }

}
