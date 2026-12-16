// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class QueryAppDatabaseRecordsRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Specify a site that the current account has permissions to manage and that has standard CMS initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The starting point for cursor pagination. Do not specify this parameter for the first query. For subsequent queries, pass the NextCursor value returned from the previous page exactly as it is, retaining the six decimal places for the UTC time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;UpdatedAt&quot;:&quot;2026-12-15T08:30:20.123456Z&quot;,&quot;Id&quot;:&quot;c45ac3e8-e885-4b8f-91c9-b5b9a3103c21&quot;}</para>
        /// </summary>
        [NameInMap("Cursor")]
        [Validation(Required=false)]
        public Dictionary<string, object> Cursor { get; set; }

        /// <summary>
        /// <para>The list of filter conditions. Each condition specifies a field, an operator, and a comparison value.</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Filters { get; set; }

        /// <summary>
        /// <para>The associated data to return together with the main records. For products, you can expand product_skus and product_category_links.</para>
        /// </summary>
        [NameInMap("Include")]
        [Validation(Required=false)]
        public List<string> Include { get; set; }

        /// <summary>
        /// <para>Specifies whether to include soft-deleted primary records. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeDeleted")]
        [Validation(Required=false)]
        public bool? IncludeDeleted { get; set; }

        /// <summary>
        /// <para>Specifies whether to include soft-deleted child records when expanding associated data. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludeDeletedChildren")]
        [Validation(Required=false)]
        public bool? IncludeDeletedChildren { get; set; }

        /// <summary>
        /// <para>Specifies whether to calculate the total number of records that match the filter conditions. By default, this is calculated for offset pagination but not for cursor pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("NeedTotal")]
        [Validation(Required=false)]
        public bool? NeedTotal { get; set; }

        /// <summary>
        /// <para>The sorting rules for offset paging. The Direction property can be set to asc or desc. Cursor paging always sorts records by update time and primary key in ascending order.</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> OrderBy { get; set; }

        /// <summary>
        /// <para>The page number for offset pagination. Pages start from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Page")]
        [Validation(Required=false)]
        public int? Page { get; set; }

        /// <summary>
        /// <para>The number of records per page. Default value: 20. The maximum value is 200 for offset pagination and 500 for cursor pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The pagination mode. Set the value to offset to query by page number, or cursor to query by cursor. Default value: offset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>offset</para>
        /// </summary>
        [NameInMap("PaginationMode")]
        [Validation(Required=false)]
        public string PaginationMode { get; set; }

        /// <summary>
        /// <para>The list of field names to return. When synchronizing versioned records, include id, revision, and updated_at.</para>
        /// </summary>
        [NameInMap("Select")]
        [Validation(Required=false)]
        public List<string> Select { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use lowercase letters for the table name. The valid values depend on the operation. For example, products represents products.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
