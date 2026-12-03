// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SumComputeMetricsByUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<SumComputeMetricsByUsageResponseBodyData> Data { get; set; }
        public class SumComputeMetricsByUsageResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of daily usage statistics.</para>
            /// </summary>
            [NameInMap("dailyComputeMetrics")]
            [Validation(Required=false)]
            public List<SumComputeMetricsByUsageResponseBodyDataDailyComputeMetrics> DailyComputeMetrics { get; set; }
            public class SumComputeMetricsByUsageResponseBodyDataDailyComputeMetrics : TeaModel {
                /// <summary>
                /// <para>The statistics date. The format is yyyyMMdd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20260413</para>
                /// </summary>
                [NameInMap("dateTime")]
                [Validation(Required=false)]
                public string DateTime { get; set; }

                /// <summary>
                /// <para>The unit of computing usage.</para>
                /// 
                /// <b>Example:</b>
                /// <para>GBCplx</para>
                /// </summary>
                [NameInMap("unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

                /// <summary>
                /// <para>The usage.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.149683987</para>
                /// </summary>
                [NameInMap("usage")]
                [Validation(Required=false)]
                public string Usage { get; set; }

            }

            /// <summary>
            /// <para>The metering type.</para>
            /// <list type="bullet">
            /// <item><description>ComputationSql: Metering data for SQL jobs that operate on internal tables.</description></item>
            /// <item><description>ComputationSqlOTS: Metering data for SQL jobs that operate on OTS external tables.</description></item>
            /// <item><description>ComputationSqlOSS: Metering data for SQL jobs that operate on OSS external tables.</description></item>
            /// <item><description>MapReduce: Metering data for MapReduce jobs.</description></item>
            /// <item><description>spark: Metering data for Spark jobs.</description></item>
            /// <item><description>mars: Metering data for Mars jobs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ComputationSql</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// <list type="bullet">
        /// <item><description>1xx: Informational - The request was received and is being processed.</description></item>
        /// <item><description>2xx: Success - The request was successfully received, understood, and accepted.</description></item>
        /// <item><description>3xx: Redirection - Further action is needed to complete the request.</description></item>
        /// <item><description>4xx: Client error - The request contains bad syntax or cannot be fulfilled.</description></item>
        /// <item><description>5xx: Server error - The server failed to fulfill an apparently valid request.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0bc0598d17544456742466519e6611</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
