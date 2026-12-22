// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ListLogicalTablesRequest : TeaModel {
        /// <summary>
        /// <para>Optional. Default value: PROD. In basic mode, only PROD (production environment) is used. In standard mode, you can select DEV (development environment) or PROD (production environment). Use the same environment for list and detail queries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DEV</para>
        /// </summary>
        [NameInMap("Env")]
        [Validation(Required=false)]
        public string Env { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpTenantId")]
        [Validation(Required=false)]
        public long? OpTenantId { get; set; }

        /// <summary>
        /// <para>The operator ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30001011</para>
        /// </summary>
        [NameInMap("OpUserId")]
        [Validation(Required=false)]
        public string OpUserId { get; set; }

        /// <summary>
        /// <para>Required. The ID of the target project that you have view permissions for. Reuse this ID when querying details.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7308813864180736</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>Optional. Pass pagination and filter conditions as a JSON object. If omitted, the first page is queried with 20 entries per page. Example: {&quot;TableType&quot;:&quot;FACT&quot;,&quot;SubTypes&quot;:[&quot;TRANSACTION_FACT&quot;],&quot;Page&quot;:1,&quot;PageSize&quot;:20}.</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public ListLogicalTablesRequestQuery Query { get; set; }
        public class ListLogicalTablesRequestQuery : TeaModel {
            /// <summary>
            /// <para>Optional. Pass an array of positive integer IDs for data domains to retain only tables in the selected data domains. If omitted or set to [], no data domain filtering is applied.</para>
            /// </summary>
            [NameInMap("DataDomainIds")]
            [Validation(Required=false)]
            public List<long?> DataDomainIds { get; set; }

            /// <summary>
            /// <para>Optional. Pass an array of development statuses. Valid values: DRAFT (draft), DEVELOPING (developing), SUBMITTING (submitting), and SUBMITTED (submitted). Example: [&quot;DRAFT&quot;,&quot;DEVELOPING&quot;]. If omitted or set to [], no status restriction is applied.</para>
            /// </summary>
            [NameInMap("DevStatuses")]
            [Validation(Required=false)]
            public List<string> DevStatuses { get; set; }

            /// <summary>
            /// <para>Optional. Enter a part of the English or Chinese name for fuzzy match. If omitted or only blank spaces are passed, no name filtering is applied.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c21c3ac0a</para>
            /// </summary>
            [NameInMap("Keyword")]
            [Validation(Required=false)]
            public string Keyword { get; set; }

            /// <summary>
            /// <para>Optional. The page number, starting from 1. Default value: 1. Increment Page by 1 for each subsequent page while keeping other filter conditions unchanged.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public int? Page { get; set; }

            /// <summary>
            /// <para>Optional. The number of entries per page. Default value: 20. Both Page and PageSize must be positive integers, and their product must not exceed 2147483647.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>Optional. Pass an array of period type strings. Valid values: DAY (day), HOUR (hour), and MINUTE (minute). Example: [&quot;DAY&quot;,&quot;HOUR&quot;]. If omitted or set to [], no period type filtering is applied.</para>
            /// </summary>
            [NameInMap("PeriodTypes")]
            [Validation(Required=false)]
            public List<string> PeriodTypes { get; set; }

            /// <summary>
            /// <para>Optional. Pass an array of subtype strings. For DIM, valid values are NORMAL_DIM (normal), ENUM_DIM (enumeration), and VIRTUAL_DIM (virtual). For FACT, valid values are TRANSACTION_FACT (transaction), SNAPSHOT_FACT (snapshot), and ACCUMULATING_FACT (accumulating). If TableType is specified at the same time, all elements must belong to that type. If omitted or set to [], no subtype filtering is applied. Filtering by hierarchy dimension is not supported.</para>
            /// </summary>
            [NameInMap("SubTypes")]
            [Validation(Required=false)]
            public List<string> SubTypes { get; set; }

            /// <summary>
            /// <para>Optional. Set to DIM to query dimension tables, or FACT to query fact tables. If omitted, both types of tables are returned. Pass enum names in uppercase.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DIM</para>
            /// </summary>
            [NameInMap("TableType")]
            [Validation(Required=false)]
            public string TableType { get; set; }

        }

    }

}
