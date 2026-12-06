// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetEcsQuotaUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The metric data and chart configurations for ECS quota usage.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetEcsQuotaUsageResponseBodyData Data { get; set; }
        public class GetEcsQuotaUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The time series of ECS quota usage, including the sampling time and the corresponding planned and actual resource usage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;timestamps&quot;:[1726790400000],&quot;planCount&quot;:[16],&quot;runningCount&quot;:[12],&quot;planCountMem&quot;:[64],&quot;runningCountMem&quot;:[48]}</para>
            /// </summary>
            [NameInMap("metrics")]
            [Validation(Required=false)]
            public Dictionary<string, object> Metrics { get; set; }

            /// <summary>
            /// <para>The chart configurations used to display CPU and memory usage.</para>
            /// </summary>
            [NameInMap("plot")]
            [Validation(Required=false)]
            public List<GetEcsQuotaUsageResponseBodyDataPlot> Plot { get; set; }
            public class GetEcsQuotaUsageResponseBodyDataPlot : TeaModel {
                /// <summary>
                /// <para>The title of the chart.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CPU resources</para>
                /// </summary>
                [NameInMap("title")]
                [Validation(Required=false)]
                public string Title { get; set; }

                /// <summary>
                /// <para>The resource type of the chart. Valid values: cpu (CPU) and memory (memory).</para>
                /// 
                /// <b>Example:</b>
                /// <para>cpu</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The name of the metric displayed in the chart.</para>
                /// </summary>
                [NameInMap("yAxis")]
                [Validation(Required=false)]
                public List<string> YAxis { get; set; }

            }

        }

        /// <summary>
        /// <para>The error code returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID. You can use this ID to locate server call logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EFAB5AA9-394A-5B28-81FB-A32F03C4DD13</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
