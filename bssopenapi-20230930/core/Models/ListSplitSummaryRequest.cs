// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The common filter conditions, which support products, commodities, regions, billing items, fee types, resources, accounts, financial units, resource groups, and split items. Different fields are combined by using the AND operator. Pass only one object for the same field. For more information, see the supplementary description of request parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;FilterField&quot;:&quot;SplitItemId&quot;,&quot;Operation&quot;:&quot;IN&quot;,&quot;Values&quot;:[&quot;example-bucket&quot;]}]</para>
        /// </summary>
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public List<ListSplitSummaryRequestCommonFilters> CommonFilters { get; set; }
        public class ListSplitSummaryRequestCommonFilters : TeaModel {
            /// <summary>
            /// <para>The name of the filter field. This parameter is required when setting conditions. For supported fields and matching rules, see the supplementary description of request parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SplitItemId</para>
            /// </summary>
            [NameInMap("FilterField")]
            [Validation(Required=false)]
            public string FilterField { get; set; }

            /// <summary>
            /// <para>The matching method. Case-insensitive. If this parameter is not specified or is empty, the default value is IN. IN: includes. NOT: excludes. PREFIX: literal prefix match. For the supported scope of each field, see the supplementary description of request parameters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IN</para>
            /// </summary>
            [NameInMap("Operation")]
            [Validation(Required=false)]
            public string Operation { get; set; }

            /// <summary>
            /// <para>The filter values. This parameter is always a string array. Use an array even for a single value, a Boolean value, or an account ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;example-bucket&quot;]</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>The cost category filter conditions. Different objects in the list and multiple values of the same cost category are matched by using the OR operator. The cost category filters are combined with the tag filters and CommonFilters by using the AND operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;CostCategoriesKey&quot;:&quot;business&quot;,&quot;CostCategoriesValues&quot;:[&quot;commerce&quot;]}]</para>
        /// </summary>
        [NameInMap("CostCategoriesFilters")]
        [Validation(Required=false)]
        public List<ListSplitSummaryRequestCostCategoriesFilters> CostCategoriesFilters { get; set; }
        public class ListSplitSummaryRequestCostCategoriesFilters : TeaModel {
            /// <summary>
            /// <para>The name of the cost category. It cannot be empty or contain only whitespace characters.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>business</para>
            /// </summary>
            [NameInMap("CostCategoriesKey")]
            [Validation(Required=false)]
            public string CostCategoriesKey { get; set; }

            /// <summary>
            /// <para>The list of cost category values. Matches any given value under the specified cost category. If this parameter is not specified or an empty array is passed, only the existence of the cost category is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;commerce&quot;]</para>
            /// </summary>
            [NameInMap("CostCategoriesValues")]
            [Validation(Required=false)]
            public List<string> CostCategoriesValues { get; set; }

        }

        /// <summary>
        /// <para>The query scope for enterprises and accounts. If not specified, the billing scope of the current account is queried. Specify only one enterprise object per request. The actual accessible scope is limited by permissions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;EcId&quot;:&quot;123456&quot;,&quot;AccountIds&quot;:[1234567890123456]}]</para>
        /// </summary>
        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public List<ListSplitSummaryRequestEcIdAccountIds> EcIdAccountIds { get; set; }
        public class ListSplitSummaryRequestEcIdAccountIds : TeaModel {
            /// <summary>
            /// <para>The list of account IDs to access. If empty, all accounts under the current enterprise entity are selected. The actual scope is limited by permissions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[1234567890123456]</para>
            /// </summary>
            [NameInMap("AccountIds")]
            [Validation(Required=false)]
            public List<long?> AccountIds { get; set; }

            /// <summary>
            /// <para>The ID of the enterprise entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("EcId")]
            [Validation(Required=false)]
            public string EcId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of records to return per page. Used in conjunction with NextToken. Pass a positive integer. We recommend that you explicitly set this parameter and keep it unchanged during pagination. The actual number of returned records may be less than this value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next page of query results. Do not specify this parameter for the first query. For subsequent queries, pass the NextToken value returned in the previous response. If the value is empty or no longer returned, the pagination ends. Do not construct or parse the token manually. Keep Period, account scope, all filter conditions, and MaxResults consistent during pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-token-example</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The query time range. This parameter is required for business logic and includes Granularity, StartTime, and EndTime. You can query only one billing month per request. If specified, this parameter overrides the legacy flat time parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Granularity&quot;:&quot;DAILY&quot;,&quot;StartTime&quot;:&quot;2026-09-01&quot;,&quot;EndTime&quot;:&quot;2026-09-07&quot;}</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public ListSplitSummaryRequestPeriod Period { get; set; }
        public class ListSplitSummaryRequestPeriod : TeaModel {
            /// <summary>
            /// <para>The end time. This value is inclusive. Required when Granularity is DAILY. The format is yyyy-MM-dd. It cannot be earlier than StartTime and must be in the same month as StartTime. Optional when Granularity is MONTHLY. If specified, it must be the same as StartTime.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-07</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The time granularity. This parameter is required for business logic. DAILY: aggregates by day. MONTHLY: aggregates by month. Case-insensitive.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DAILY</para>
            /// </summary>
            [NameInMap("Granularity")]
            [Validation(Required=false)]
            public string Granularity { get; set; }

            /// <summary>
            /// <para>The start time. This parameter is required for business logic and is inclusive. The format is yyyy-MM for MONTHLY and yyyy-MM-dd for DAILY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-01</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

        /// <summary>
        /// <para>The resource tag filter conditions. Different objects in the list and multiple values of the same tag key are matched by using the OR operator. The tag filters are combined with the cost category filters and CommonFilters by using the AND operator.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;TagKey&quot;:&quot;env&quot;,&quot;TagValues&quot;:[&quot;prod&quot;]}]</para>
        /// </summary>
        [NameInMap("TagFilters")]
        [Validation(Required=false)]
        public List<ListSplitSummaryRequestTagFilters> TagFilters { get; set; }
        public class ListSplitSummaryRequestTagFilters : TeaModel {
            /// <summary>
            /// <para>The tag key. It cannot be empty or contain only whitespace characters.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>env</para>
            /// </summary>
            [NameInMap("TagKey")]
            [Validation(Required=false)]
            public string TagKey { get; set; }

            /// <summary>
            /// <para>The list of tag values. Matches any given value under the specified tag key. If this parameter is not specified or an empty array is passed, only the existence of the tag key is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;prod&quot;]</para>
            /// </summary>
            [NameInMap("TagValues")]
            [Validation(Required=false)]
            public List<string> TagValues { get; set; }

        }

    }

}
