// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetAddonMetricsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of metric groups for the add-on.</para>
        /// </summary>
        [NameInMap("groups")]
        [Validation(Required=false)]
        public List<GetAddonMetricsResponseBodyGroups> Groups { get; set; }
        public class GetAddonMetricsResponseBodyGroups : TeaModel {
            /// <summary>
            /// <para>The name of the metric group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>app_overview</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public string Group { get; set; }

            /// <summary>
            /// <para>The list of label definitions for the metric group.</para>
            /// </summary>
            [NameInMap("labels")]
            [Validation(Required=false)]
            public List<GetAddonMetricsResponseBodyGroupsLabels> Labels { get; set; }
            public class GetAddonMetricsResponseBodyGroupsLabels : TeaModel {
                /// <summary>
                /// <para>The description of the group label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Application ID</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The key of the group label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>appId</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The source identifier of the group label. This field is returned when the source value is not empty and is omitted when the value is empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>console</para>
                /// </summary>
                [NameInMap("source")]
                [Validation(Required=false)]
                public string Source { get; set; }

            }

            /// <summary>
            /// <para>The list of metrics in the group.</para>
            /// </summary>
            [NameInMap("metrics")]
            [Validation(Required=false)]
            public List<GetAddonMetricsResponseBodyGroupsMetrics> Metrics { get; set; }
            public class GetAddonMetricsResponseBodyGroupsMetrics : TeaModel {
                /// <summary>
                /// <para>The description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Task execution duration</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The list of label definitions for the metric.</para>
                /// </summary>
                [NameInMap("labels")]
                [Validation(Required=false)]
                public List<GetAddonMetricsResponseBodyGroupsMetricsLabels> Labels { get; set; }
                public class GetAddonMetricsResponseBodyGroupsMetricsLabels : TeaModel {
                    /// <summary>
                    /// <para>The description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Application ID</para>
                    /// </summary>
                    [NameInMap("description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <para>The key of the metric label.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>appId</para>
                    /// </summary>
                    [NameInMap("key")]
                    [Validation(Required=false)]
                    public string Key { get; set; }

                    /// <summary>
                    /// <para>The business source.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>user</para>
                    /// </summary>
                    [NameInMap("source")]
                    [Validation(Required=false)]
                    public string Source { get; set; }

                }

                /// <summary>
                /// <para>The name of the metric.</para>
                /// 
                /// <b>Example:</b>
                /// <para>job_cost_time</para>
                /// </summary>
                [NameInMap("metric")]
                [Validation(Required=false)]
                public string Metric { get; set; }

                /// <summary>
                /// <para>The metric type, such as <c>Counter</c> or <c>Gauge</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Gauge</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s</para>
                /// </summary>
                [NameInMap("unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

            }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>264C3E89-XXXX-XXXX-XXXX-CE9C2196C7DC</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
