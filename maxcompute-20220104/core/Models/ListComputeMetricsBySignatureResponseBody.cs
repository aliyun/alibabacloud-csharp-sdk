// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListComputeMetricsBySignatureResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListComputeMetricsBySignatureResponseBodyData Data { get; set; }
        public class ListComputeMetricsBySignatureResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The list of signature-level statistics.</para>
            /// </summary>
            [NameInMap("signatureComputeMetrics")]
            [Validation(Required=false)]
            public List<ListComputeMetricsBySignatureResponseBodyDataSignatureComputeMetrics> SignatureComputeMetrics { get; set; }
            public class ListComputeMetricsBySignatureResponseBodyDataSignatureComputeMetrics : TeaModel {
                /// <summary>
                /// <para>The list of instances.</para>
                /// </summary>
                [NameInMap("instances")]
                [Validation(Required=false)]
                public List<ListComputeMetricsBySignatureResponseBodyDataSignatureComputeMetricsInstances> Instances { get; set; }
                public class ListComputeMetricsBySignatureResponseBodyDataSignatureComputeMetricsInstances : TeaModel {
                    /// <summary>
                    /// <para>The end time of the job execution. The value is a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1766780295000</para>
                    /// </summary>
                    [NameInMap("endTime")]
                    [Validation(Required=false)]
                    public long? EndTime { get; set; }

                    /// <summary>
                    /// <para>The instance ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20260124052241299gdxd3wveqsj</para>
                    /// </summary>
                    [NameInMap("instanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    /// <summary>
                    /// <para>The start time of the job execution. The value is a UNIX timestamp in milliseconds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1765765291000</para>
                    /// </summary>
                    [NameInMap("startTime")]
                    [Validation(Required=false)]
                    public long? StartTime { get; set; }

                }

                /// <summary>
                /// <para>The list of instance names.</para>
                /// </summary>
                [NameInMap("projectNames")]
                [Validation(Required=false)]
                public List<string> ProjectNames { get; set; }

                /// <summary>
                /// <para>The SQL job signature.</para>
                /// 
                /// <b>Example:</b>
                /// <para>YF3JMiEXEvZVmGzUXz6G4MtWVJk=</para>
                /// </summary>
                [NameInMap("signature")]
                [Validation(Required=false)]
                public string Signature { get; set; }

                /// <summary>
                /// <para>The unit of compute usage.</para>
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
                /// <para>32.67767215706408</para>
                /// </summary>
                [NameInMap("usage")]
                [Validation(Required=false)]
                public double? Usage { get; set; }

            }

            /// <summary>
            /// <para>The total number of returned entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1xx: Informational response. The request was received and is being processed.</description></item>
        /// <item><description>2xx: Success. The request was successfully received, understood, and accepted by the server.</description></item>
        /// <item><description>3xx: Redirection. The request was redirected, and further action is required to complete the request.</description></item>
        /// <item><description>4xx: Client error. The request contains invalid parameters, bad syntax, or cannot be fulfilled.</description></item>
        /// <item><description>5xx: Server error. The server failed to fulfill the request.</description></item>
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
        /// <para>0a06dc0a17495216593736061e45a3</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
