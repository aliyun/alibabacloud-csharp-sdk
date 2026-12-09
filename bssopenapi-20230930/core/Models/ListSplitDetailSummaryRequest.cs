// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitDetailSummaryRequest : TeaModel {
        [NameInMap("CommonFilters")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestCommonFilters> CommonFilters { get; set; }
        public class ListSplitDetailSummaryRequestCommonFilters : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>ProductCode</para>
            /// </summary>
            [NameInMap("FilterField")]
            [Validation(Required=false)]
            public string FilterField { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>IN</para>
            /// </summary>
            [NameInMap("Operation")]
            [Validation(Required=false)]
            public string Operation { get; set; }

            [NameInMap("Values")]
            [Validation(Required=false)]
            public List<string> Values { get; set; }

        }

        [NameInMap("CostCategoriesFilters")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestCostCategoriesFilters> CostCategoriesFilters { get; set; }
        public class ListSplitDetailSummaryRequestCostCategoriesFilters : TeaModel {
            /// <summary>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>业务线</para>
            /// </summary>
            [NameInMap("CostCategoriesKey")]
            [Validation(Required=false)]
            public string CostCategoriesKey { get; set; }

            [NameInMap("CostCategoriesValues")]
            [Validation(Required=false)]
            public List<string> CostCategoriesValues { get; set; }

        }

        [NameInMap("EcIdAccountIds")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestEcIdAccountIds> EcIdAccountIds { get; set; }
        public class ListSplitDetailSummaryRequestEcIdAccountIds : TeaModel {
            [NameInMap("AccountIds")]
            [Validation(Required=false)]
            public List<long?> AccountIds { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>100001</para>
            /// </summary>
            [NameInMap("EcId")]
            [Validation(Required=false)]
            public string EcId { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>26842</para>
        /// </summary>
        [NameInMap("Nbid")]
        [Validation(Required=false)]
        public string Nbid { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public ListSplitDetailSummaryRequestPeriod Period { get; set; }
        public class ListSplitDetailSummaryRequestPeriod : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>DAILY</para>
            /// </summary>
            [NameInMap("Granularity")]
            [Validation(Required=false)]
            public string Granularity { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

        }

        [NameInMap("TagFilters")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryRequestTagFilters> TagFilters { get; set; }
        public class ListSplitDetailSummaryRequestTagFilters : TeaModel {
            /// <summary>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>department</para>
            /// </summary>
            [NameInMap("TagKey")]
            [Validation(Required=false)]
            public string TagKey { get; set; }

            [NameInMap("TagValues")]
            [Validation(Required=false)]
            public List<string> TagValues { get; set; }

        }

    }

}
