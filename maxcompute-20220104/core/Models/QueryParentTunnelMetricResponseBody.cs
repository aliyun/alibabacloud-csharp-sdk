// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class QueryParentTunnelMetricResponseBody : TeaModel {
        /// <summary>
        /// <para>The level-1 Tunnel slot metrics and their time series data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public QueryParentTunnelMetricResponseBodyData Data { get; set; }
        public class QueryParentTunnelMetricResponseBodyData : TeaModel {
            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para><b>[Deprecated]</b> Do not rely on this field. This field is not populated by this operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>null</para>
            /// </summary>
            [NameInMap("category")]
            [Validation(Required=false)]
            [Obsolete]
            public string Category { get; set; }

            /// <summary>
            /// <para>The metric time series grouped by dimension. An empty array is returned if no data is found.</para>
            /// </summary>
            [NameInMap("metrics")]
            [Validation(Required=false)]
            public List<QueryParentTunnelMetricResponseBodyDataMetrics> Metrics { get; set; }
            public class QueryParentTunnelMetricResponseBodyDataMetrics : TeaModel {
                /// <summary>
                /// <para>The dimension label of the time series. The actual key name varies depending on the grouping method.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;quota&quot;:&quot;default&quot;}</para>
                /// </summary>
                [NameInMap("metric")]
                [Validation(Required=false)]
                public Dictionary<string, string> Metric { get; set; }

                /// <summary>
                /// <para>The list of time series data points. Each point contains a timestamp and a slot metric value in sequence.</para>
                /// </summary>
                [NameInMap("values")]
                [Validation(Required=false)]
                public List<List<double?>> Values { get; set; }

            }

            /// <summary>
            /// <para>The name of the requested metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>slot_usage</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The actual sampling interval used, in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("period")]
            [Validation(Required=false)]
            public long? Period { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidArgument</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request. You can provide this identifier when troubleshooting call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0be3e0aa16667684362147582e038f</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
