// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListPrometheusMetricsResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of records returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The list of metrics.</para>
        /// </summary>
        [NameInMap("prometheusMetrics")]
        [Validation(Required=false)]
        public List<ListPrometheusMetricsResponseBodyPrometheusMetrics> PrometheusMetrics { get; set; }
        public class ListPrometheusMetricsResponseBodyPrometheusMetrics : TeaModel {
            /// <summary>
            /// <para>The number of metrics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>14</para>
            /// </summary>
            [NameInMap("count")]
            [Validation(Required=false)]
            public string Count { get; set; }

            /// <summary>
            /// <para>The billing type. Valid values: Basic, Custom.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Basic</para>
            /// </summary>
            [NameInMap("feeType")]
            [Validation(Required=false)]
            public string FeeType { get; set; }

            /// <summary>
            /// <para>The job to which the metric belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("job")]
            [Validation(Required=false)]
            public string Job { get; set; }

            /// <summary>
            /// <para>The metric name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pg_ms_memusage_mem_usage</para>
            /// </summary>
            [NameInMap("metric")]
            [Validation(Required=false)]
            public string Metric { get; set; }

            /// <summary>
            /// <para>The percentage of the metric.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10%</para>
            /// </summary>
            [NameInMap("percent")]
            [Validation(Required=false)]
            public string Percent { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8FDE2569-626B-5176-9844-28877A*****</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of metrics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
