// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class QueryAppDatabaseRecordsRequest : TeaModel {
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        [NameInMap("Cursor")]
        [Validation(Required=false)]
        public Dictionary<string, object> Cursor { get; set; }

        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Filters { get; set; }

        [NameInMap("Include")]
        [Validation(Required=false)]
        public List<string> Include { get; set; }

        [NameInMap("IncludeDeleted")]
        [Validation(Required=false)]
        public bool? IncludeDeleted { get; set; }

        [NameInMap("IncludeDeletedChildren")]
        [Validation(Required=false)]
        public bool? IncludeDeletedChildren { get; set; }

        [NameInMap("NeedTotal")]
        [Validation(Required=false)]
        public bool? NeedTotal { get; set; }

        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> OrderBy { get; set; }

        [NameInMap("Page")]
        [Validation(Required=false)]
        public int? Page { get; set; }

        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        [NameInMap("PaginationMode")]
        [Validation(Required=false)]
        public string PaginationMode { get; set; }

        [NameInMap("Select")]
        [Validation(Required=false)]
        public List<string> Select { get; set; }

        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
