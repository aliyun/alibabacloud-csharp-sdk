// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListDoctorJobsStatsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of task summary information.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListDoctorJobsStatsResponseBodyData> Data { get; set; }
        public class ListDoctorJobsStatsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The total number of tasks.</para>
            /// </summary>
            [NameInMap("AppsCount")]
            [Validation(Required=false)]
            public ListDoctorJobsStatsResponseBodyDataAppsCount AppsCount { get; set; }
            public class ListDoctorJobsStatsResponseBodyDataAppsCount : TeaModel {
                /// <summary>
                /// <para>The metric description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Total apps count</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The metric name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>appsCount</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The metric unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>&quot;&quot;</para>
                /// </summary>
                [NameInMap("Unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

                /// <summary>
                /// <para>The metric value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public long? Value { get; set; }

            }

            /// <summary>
            /// <para>The total memory usage.</para>
            /// </summary>
            [NameInMap("MemSeconds")]
            [Validation(Required=false)]
            public ListDoctorJobsStatsResponseBodyDataMemSeconds MemSeconds { get; set; }
            public class ListDoctorJobsStatsResponseBodyDataMemSeconds : TeaModel {
                /// <summary>
                /// <para>The metric description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Total memory usage over time in seconds</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The metric name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>memSeconds</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The metric unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MB * Sec</para>
                /// </summary>
                [NameInMap("Unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

                /// <summary>
                /// <para>The metric value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12312312</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public long? Value { get; set; }

            }

            /// <summary>
            /// <para>The YARN queue to which the task is submitted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DW</para>
            /// </summary>
            [NameInMap("Queue")]
            [Validation(Required=false)]
            public string Queue { get; set; }

            /// <summary>
            /// <para>The computing engine type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SPARK</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The username of the user who submitted the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DW</para>
            /// </summary>
            [NameInMap("User")]
            [Validation(Required=false)]
            public string User { get; set; }

            /// <summary>
            /// <para>The total CPU usage.</para>
            /// </summary>
            [NameInMap("VcoreSeconds")]
            [Validation(Required=false)]
            public ListDoctorJobsStatsResponseBodyDataVcoreSeconds VcoreSeconds { get; set; }
            public class ListDoctorJobsStatsResponseBodyDataVcoreSeconds : TeaModel {
                /// <summary>
                /// <para>The metric description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Total vcore usage over time in seconds</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The metric name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vcoreSeconds</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The metric unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>VCores * Sec</para>
                /// </summary>
                [NameInMap("Unit")]
                [Validation(Required=false)]
                public string Unit { get; set; }

                /// <summary>
                /// <para>The metric value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11123</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public long? Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The maximum number of records returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token that indicates the position from which to start the next read.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C89568980</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C8944****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the request conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
