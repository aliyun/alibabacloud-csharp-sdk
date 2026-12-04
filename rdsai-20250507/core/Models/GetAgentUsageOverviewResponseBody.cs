// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class GetAgentUsageOverviewResponseBody : TeaModel {
        /// <summary>
        /// <para>The total settled Credit usage and daily trends for the specified month. Credit values are returned as strings with one decimal place.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetAgentUsageOverviewResponseBodyData Data { get; set; }
        public class GetAgentUsageOverviewResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The grouping dimension for usage trends. Valid values: source (source), model (model), or usage_type (usage type).</para>
            /// 
            /// <b>Example:</b>
            /// <para>source</para>
            /// </summary>
            [NameInMap("GroupBy")]
            [Validation(Required=false)]
            public string GroupBy { get; set; }

            /// <summary>
            /// <para>The month to which the usage belongs in YYYY-MM format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12</para>
            /// </summary>
            [NameInMap("Month")]
            [Validation(Required=false)]
            public string Month { get; set; }

            /// <summary>
            /// <para>The usage records grouped by day and the specified dimension.</para>
            /// </summary>
            [NameInMap("Series")]
            [Validation(Required=false)]
            public List<GetAgentUsageOverviewResponseBodyDataSeries> Series { get; set; }
            public class GetAgentUsageOverviewResponseBodyDataSeries : TeaModel {
                /// <summary>
                /// <para>The settled usage for the grouping item on the specified day, measured in Credits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>48.5</para>
                /// </summary>
                [NameInMap("Credits")]
                [Validation(Required=false)]
                public string Credits { get; set; }

                /// <summary>
                /// <para>The date to which the usage belongs in YYYY-MM-DD format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-02</para>
                /// </summary>
                [NameInMap("Day")]
                [Validation(Required=false)]
                public string Day { get; set; }

                /// <summary>
                /// <para>The grouping item. The value is determined by GroupBy. For example, when grouped by source, chat indicates a regular conversation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>chat</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

            }

            /// <summary>
            /// <para>The sum of free, pay-as-you-go, and plan-included usage for the specified month, measured in Credits.</para>
            /// 
            /// <b>Example:</b>
            /// <para>248.8</para>
            /// </summary>
            [NameInMap("TotalCredits")]
            [Validation(Required=false)]
            public string TotalCredits { get; set; }

            /// <summary>
            /// <para>The Credits aggregated by usage type for the specified month.</para>
            /// </summary>
            [NameInMap("Totals")]
            [Validation(Required=false)]
            public GetAgentUsageOverviewResponseBodyDataTotals Totals { get; set; }
            public class GetAgentUsageOverviewResponseBodyDataTotals : TeaModel {
                /// <summary>
                /// <para>The free quota deducted for the specified month, measured in Credits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>162.4</para>
                /// </summary>
                [NameInMap("Free")]
                [Validation(Required=false)]
                public string Free { get; set; }

                /// <summary>
                /// <para>The settled plan-included usage for the specified month, measured in Credits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.0</para>
                /// </summary>
                [NameInMap("Included")]
                [Validation(Required=false)]
                public string Included { get; set; }

                /// <summary>
                /// <para>The settled pay-as-you-go usage for the specified month, measured in Credits.</para>
                /// 
                /// <b>Example:</b>
                /// <para>86.4</para>
                /// </summary>
                [NameInMap("Postpay")]
                [Validation(Required=false)]
                public string Postpay { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20B57C06-AB61-4A87-9F43-D3AD4399319F</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
