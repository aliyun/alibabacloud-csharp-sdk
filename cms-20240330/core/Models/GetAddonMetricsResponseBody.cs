// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetAddonMetricsResponseBody : TeaModel {
        [NameInMap("groups")]
        [Validation(Required=false)]
        public List<GetAddonMetricsResponseBodyGroups> Groups { get; set; }
        public class GetAddonMetricsResponseBodyGroups : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>app_overview</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public string Group { get; set; }

            [NameInMap("labels")]
            [Validation(Required=false)]
            public List<GetAddonMetricsResponseBodyGroupsLabels> Labels { get; set; }
            public class GetAddonMetricsResponseBodyGroupsLabels : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>应用ID</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>appId</para>
                /// </summary>
                [NameInMap("key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>console</para>
                /// </summary>
                [NameInMap("source")]
                [Validation(Required=false)]
                public string Source { get; set; }

            }

            [NameInMap("metrics")]
            [Validation(Required=false)]
            public List<GetAddonMetricsResponseBodyGroupsMetrics> Metrics { get; set; }
            public class GetAddonMetricsResponseBodyGroupsMetrics : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>任务执行耗时</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                [NameInMap("labels")]
                [Validation(Required=false)]
                public List<GetAddonMetricsResponseBodyGroupsMetricsLabels> Labels { get; set; }
                public class GetAddonMetricsResponseBodyGroupsMetricsLabels : TeaModel {
                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>应用ID</para>
                    /// </summary>
                    [NameInMap("description")]
                    [Validation(Required=false)]
                    public string Description { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>appId</para>
                    /// </summary>
                    [NameInMap("key")]
                    [Validation(Required=false)]
                    public string Key { get; set; }

                    /// <summary>
                    /// <b>Example:</b>
                    /// <para>user</para>
                    /// </summary>
                    [NameInMap("source")]
                    [Validation(Required=false)]
                    public string Source { get; set; }

                }

                /// <summary>
                /// <b>Example:</b>
                /// <para>job_cost_time</para>
                /// </summary>
                [NameInMap("metric")]
                [Validation(Required=false)]
                public string Metric { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>Gauge</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>s</para>
                /// </summary>
                [NameInMap("unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

            }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>264C3E89-XXXX-XXXX-XXXX-CE9C2196C7DC</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
