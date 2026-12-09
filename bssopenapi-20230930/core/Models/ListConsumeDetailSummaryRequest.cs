// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListConsumeDetailSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The list of bill filter conditions. Each item specifies a field, a matching method, and candidate values. Multiple fields can be combined for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;FilterField&quot;:&quot;ProductCode&quot;,&quot;Operation&quot;:&quot;IN&quot;,&quot;Values&quot;:[&quot;ecs&quot;]}]</para>
        /// </summary>
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public List<ListConsumeDetailSummaryRequestCommonFilters> CommonFilters { get; set; }
        public class ListConsumeDetailSummaryRequestCommonFilters : TeaModel {
            /// <summary>
            /// <para>The name of the filter field. For example, use ProductCode to filter cloud products and CommodityCode to filter commodities. For optional fields and operations, refer to the supplementary description of request parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ProductCode</para>
            /// </summary>
            [NameInMap("FilterField")]
            [Validation(Required=false)]
            public string FilterField { get; set; }

            /// <summary>
            /// <para>The matching method. The operator is case-insensitive. IN indicates including any candidate value, which is the default value. NOT indicates excluding candidate values. PREFIX indicates matching a specified prefix. For operations supported by each field, refer to the supplementary description of request parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IN</para>
            /// </summary>
            [NameInMap("Operation")]
            [Validation(Required=false)]
            public string Operation { get; set; }

            /// <summary>
            /// <para>The candidate values for the field. The elements are strings. For example, pass in product codes when filtering by cloud product.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;ecs&quot;]</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>The summary dimension. BILLING_ITEM summarizes by billing item, which is the default value. RESOURCE summarizes by resource. PRODUCT summarizes by product. ACCOUNT summarizes by account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BILLING_ITEM</para>
        /// </summary>
        [NameInMap("DimensionType")]
        [Validation(Required=false)]
        public string DimensionType { get; set; }

        /// <summary>
        /// <para>The enterprises and their accounts to query. If omitted or an empty list is passed, the current account is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EcId&quot;:&quot;100001&quot;,&quot;AccountIds&quot;:[1234567890123456]}]</para>
        /// </summary>
        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public List<ListConsumeDetailSummaryRequestEcIdAccountIds> EcIdAccountIds { get; set; }
        public class ListConsumeDetailSummaryRequestEcIdAccountIds : TeaModel {
            /// <summary>
            /// <para>The list of account IDs to query under the enterprise. Leave it empty to select all accounts that you have permission to query under the enterprise.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[1234567890123456]</para>
            /// </summary>
            [NameInMap("AccountIds")]
            [Validation(Required=false)]
            public List<long?> AccountIds { get; set; }

            /// <summary>
            /// <para>The ID of the enterprise entity to query. Use this parameter together with AccountIds in the same item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100001</para>
            /// </summary>
            [NameInMap("EcId")]
            [Validation(Required=false)]
            public string EcId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of summary records returned per page. Pass in a positive integer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The level-1 marketplace ID. If omitted, the marketplace to which the current user belongs is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first query. For subsequent queries, pass in the NextToken returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The billing period and time granularity for the query. Query a date range within the same billing month by day, or query a single billing month by month.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Granularity&quot;:&quot;DAILY&quot;,&quot;StartTime&quot;:&quot;2025-08-06&quot;,&quot;EndTime&quot;:&quot;2025-08-06&quot;}</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public ListConsumeDetailSummaryRequestPeriod Period { get; set; }
        public class ListConsumeDetailSummaryRequestPeriod : TeaModel {
            /// <summary>
            /// <para>Required for daily summary in YYYY-MM-DD format. The end date can be the same as the start date, must be within the same billing month, and must not be earlier than the start date. Optional for monthly summary. If specified, it must be the same as StartTime.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>Required. DAILY indicates summary by day, and MONTHLY indicates summary by month.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DAILY</para>
            /// </summary>
            [NameInMap("Granularity")]
            [Validation(Required=false)]
            public string Granularity { get; set; }

            /// <summary>
            /// <para>Required. Specify the start date in YYYY-MM-DD format for daily summary, or the billing month in YYYY-MM format for monthly summary.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

    }

}
