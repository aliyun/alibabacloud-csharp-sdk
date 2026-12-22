// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ListDoctorReportsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of reports.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListDoctorReportsResponseBodyData> Data { get; set; }
        public class ListDoctorReportsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of component types.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;compute&quot;]</para>
            /// </summary>
            [NameInMap("ComponentTypes")]
            [Validation(Required=false)]
            public List<string> ComponentTypes { get; set; }

            /// <summary>
            /// <para>The date of the report. The format is YYYY-MM-DD.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-06-29</para>
            /// </summary>
            [NameInMap("DateTime")]
            [Validation(Required=false)]
            public string DateTime { get; set; }

            /// <summary>
            /// <para>The summary of the report.</para>
            /// </summary>
            [NameInMap("SummaryReport")]
            [Validation(Required=false)]
            public ListDoctorReportsResponseBodyDataSummaryReport SummaryReport { get; set; }
            public class ListDoctorReportsResponseBodyDataSummaryReport : TeaModel {
                /// <summary>
                /// <para>The score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>88</para>
                /// </summary>
                [NameInMap("Score")]
                [Validation(Required=false)]
                public int? Score { get; set; }

                /// <summary>
                /// <para>The optimization suggestions.</para>
                /// 
                /// <b>Example:</b>
                /// <h3> The compute health score is 88. The cluster is in a healthy state. Keep it up. </h3><list type="bullet"><item><description><b>Compute task scan</b><list type="bullet"><item><description>A total of 1,518 compute tasks in the cluster were scanned, including <span style=\"\"color: #D93026; \"\">209 tasks in an unhealthy state</span>, <span style=\"\"color: #F1A600; \"\">596 tasks in a sub-healthy state</span>, and <span style=\"\"color: #1E8E3E; \"\">713 tasks in a healthy state</span>. </list><list type="bullet">Details:<item><description>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;There are 1,518 Tez tasks with a weighted average score of 88. The memory usage accounts for 100.0% of the overall cluster, and the CPU usage accounts for 100.0% of the overall cluster. Among them, 209 tasks are in an unhealthy state and 596 tasks are in a sub-healthy state.</description></item></list><list type="bullet">You can click \"\"View Details\"\" in the task details list below to view specific issues and solutions. The \"\"Top 20 Low-score Tasks by Memory Compute Time (GB*Sec)\"\" table is sorted by memory compute time. Because large tasks may have a greater impact on the overall cluster, prioritize them.</list><item><description><b><span style=\"\"color: #D93026; \"\">Low memory utilization</span></b><list type="bullet"><item><description>The overall memory utilization of the cluster is 47.8%, which is relatively low. This indicates a waste of compute resources. Prioritize optimizing the top tasks that have large memory compute time and low memory utilization.</list><list type="bullet"><item><description>Among them, the average memory utilization of Tez jobs is 47.8%. </list></list>
                /// </summary>
                [NameInMap("Suggestion")]
                [Validation(Required=false)]
                public string Suggestion { get; set; }

                /// <summary>
                /// <para>The summary of the report.</para>
                /// 
                /// <b>Example:</b>
                /// <h4> [Compute Detection] The compute health score is 88, which indicates good health. Keep up the good work. </h4><p style=\"\"text-indent:2em\"\">Most tasks in the cluster remain in a healthy state. </para><p style=\"\"text-indent:2em\"\">The memory utilization of the cluster is 47.8%, which is relatively low. </para>
                /// </summary>
                [NameInMap("Summary")]
                [Validation(Required=false)]
                public string Summary { get; set; }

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
        /// <para>The token that indicates the position of the returned data.</para>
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
