// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitDetailSummaryRequest : TeaModel {
        /// <summary>
        /// <para>The list of common filter conditions. Each item specifies the filter field, matching operation, and values through FilterField, Operation, and Values. For supported combinations, see the supplementary description of request parameters below.</para>
        /// </summary>
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestCommonFilters> CommonFilters { get; set; }
        public class ListSplitDetailSummaryRequestCommonFilters : TeaModel {
            /// <summary>
            /// <para>The name of the field used for filtering. For example, ProductCode indicates the product code, and FinanceUnitId indicates the financial unit ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ProductCode</para>
            /// </summary>
            [NameInMap("FilterField")]
            [Validation(Required=false)]
            public string FilterField { get; set; }

            /// <summary>
            /// <para>The matching operation. IN matches the given values, NOT excludes the given values, and PREFIX matches by literal prefix. If omitted, IN is used. For the operations supported by each field, see the description below.</para>
            /// 
            /// <b>Example:</b>
            /// <para>IN</para>
            /// </summary>
            [NameInMap("Operation")]
            [Validation(Required=false)]
            public string Operation { get; set; }

            /// <summary>
            /// <para>The list of string values to match with FilterField. For example, pass <c>[&quot;ecs&quot;]</c> when querying Elastic Compute Service (ECS) by ProductCode.</para>
            /// </summary>
            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        /// <summary>
        /// <para>Filters results by cost category. Each condition specifies a cost category name and the category values to match.</para>
        /// </summary>
        [NameInMap("CostCategoriesFilters")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestCostCategoriesFilters> CostCategoriesFilters { get; set; }
        public class ListSplitDetailSummaryRequestCostCategoriesFilters : TeaModel {
            /// <summary>
            /// <para>The name of the cost category used for filtering.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Business line</para>
            /// </summary>
            [NameInMap("CostCategoriesKey")]
            [Validation(Required=false)]
            public string CostCategoriesKey { get; set; }

            /// <summary>
            /// <para>The list of cost category values to match. If omitted or an empty array is passed, records with the specified CostCategoriesKey are filtered.</para>
            /// </summary>
            [NameInMap("CostCategoriesValues")]
            [Validation(Required=false)]
            public List<string> CostCategoriesValues { get; set; }

        }

        /// <summary>
        /// <para>The list of enterprises and accounts. If empty, the current account is queried.</para>
        /// </summary>
        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestEcIdAccountIds> EcIdAccountIds { get; set; }
        public class ListSplitDetailSummaryRequestEcIdAccountIds : TeaModel {
            /// <summary>
            /// <para>The list of accounts to access. If empty, all accounts under the current entity ID are selected.</para>
            /// </summary>
            [NameInMap("AccountIds")]
            [Validation(Required=false)]
            public List<long?> AccountIds { get; set; }

            /// <summary>
            /// <para>The ID of the enterprise entity.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100001</para>
            /// </summary>
            [NameInMap("EcId")]
            [Validation(Required=false)]
            public string EcId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of split bill summary records returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The ID of the primary marketplace. If empty, the ID of the marketplace to which the current user belongs is used by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Omit this parameter for the first query. To query the next page, pass the NextToken returned from the previous page as is, and keep the billing cycle and filter conditions consistent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The billing cycle and time granularity for the query. For daily queries, specify a date range within the same billing month. For monthly queries, specify a single billing month.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public ListSplitDetailSummaryRequestPeriod Period { get; set; }
        public class ListSplitDetailSummaryRequestPeriod : TeaModel {
            /// <summary>
            /// <para>Required for daily aggregation. Specify the end date in the YYYY-MM-DD format. The end date can be the same as the start date, must be within the same billing month, and cannot be earlier than the start date. For monthly aggregation, this parameter is optional. If specified, it must be the same as StartTime.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The aggregation granularity. DAILY aggregates data by billing date, and MONTHLY aggregates data by billing month.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DAILY</para>
            /// </summary>
            [NameInMap("Granularity")]
            [Validation(Required=false)]
            public string Granularity { get; set; }

            /// <summary>
            /// <para>Required. For daily aggregation, specify the start date in the YYYY-MM-DD format. For monthly aggregation, specify the billing month in the YYYY-MM format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

        /// <summary>
        /// <para>Filters results by custom tags on cloud resources. Each condition specifies a tag key and the values to match.</para>
        /// </summary>
        [NameInMap("TagFilters")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestTagFilters> TagFilters { get; set; }
        public class ListSplitDetailSummaryRequestTagFilters : TeaModel {
            /// <summary>
            /// <para>The resource tag key used for filtering.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>department</para>
            /// </summary>
            [NameInMap("TagKey")]
            [Validation(Required=false)]
            public string TagKey { get; set; }

            /// <summary>
            /// <para>The list of tag values to match. If omitted or an empty array is passed, resources with the specified TagKey are filtered.</para>
            /// </summary>
            [NameInMap("TagValues")]
            [Validation(Required=false)]
            public List<string> TagValues { get; set; }

        }

    }

}
