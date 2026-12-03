// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SumComputeMetricsByRecordResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<SumComputeMetricsByRecordResponseBodyData> Data { get; set; }
        public class SumComputeMetricsByRecordResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of daily usage records.</para>
            /// </summary>
            [NameInMap("dailyComputeRecords")]
            [Validation(Required=false)]
            public List<SumComputeMetricsByRecordResponseBodyDataDailyComputeRecords> DailyComputeRecords { get; set; }
            public class SumComputeMetricsByRecordResponseBodyDataDailyComputeRecords : TeaModel {
                /// <summary>
                /// <para>The statistical date. The format is yyyyMMdd.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20260411</para>
                /// </summary>
                [NameInMap("dateTime")]
                [Validation(Required=false)]
                public string DateTime { get; set; }

                /// <summary>
                /// <para>The percentage of the usage out of the total current usage. The value does not include the percent sign.</para>
                /// 
                /// <b>Example:</b>
                /// <para>50</para>
                /// </summary>
                [NameInMap("percentage")]
                [Validation(Required=false)]
                public double? Percentage { get; set; }

                /// <summary>
                /// <para>The number of records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1200</para>
                /// </summary>
                [NameInMap("record")]
                [Validation(Required=false)]
                public string Record { get; set; }

            }

            /// <summary>
            /// <para>The usage type. Example: ComputationSql.</para>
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
        /// <item><description>2xx: Success - The request was successfully received, understood, and accepted by the server.</description></item>
        /// <item><description>3xx: Redirection - The request was redirected, and further action is required to complete it.</description></item>
        /// <item><description>4xx: Client error - The request contains invalid parameters, bad syntax, or specific request conditions cannot be met.</description></item>
        /// <item><description>5xx: Server error - The server failed to fulfill the request due to other reasons.</description></item>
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
        /// <para>0a06dfe517540143853845404e83af</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
