// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class QueryAppDatabaseRecordsShrinkRequest : TeaModel {
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        [NameInMap("Cursor")]
        [Validation(Required=false)]
        public string CursorShrink { get; set; }

        [NameInMap("Filters")]
        [Validation(Required=false)]
        public string FiltersShrink { get; set; }

        [NameInMap("Include")]
        [Validation(Required=false)]
        public string IncludeShrink { get; set; }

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
        public string OrderByShrink { get; set; }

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
        public string SelectShrink { get; set; }

        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
