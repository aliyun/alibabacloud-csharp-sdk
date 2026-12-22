// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class GetDoctorReportComponentSummaryResponseBody : TeaModel {
        /// <summary>
        /// <para>The report content.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetDoctorReportComponentSummaryResponseBodyData Data { get; set; }
        public class GetDoctorReportComponentSummaryResponseBodyData : TeaModel {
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
            /// <para>The compute health score is 88. The cluster is in a healthy state. Keep it up. 
            /// Compute task scan
            /// A total of 1,518 compute tasks in the cluster were scanned, including 209 unhealthy tasks, 596 subhealthy tasks, and 713 healthy tasks. 
            /// Details:
            ///        There are 1,518 Tez tasks with a weighted average score of 88. The memory usage accounts for 100.0% of the overall cluster, and the CPU usage accounts for 100.0% of the overall cluster. Among them, 209 tasks are unhealthy and 596 tasks are subhealthy.
            /// You can click &quot;&quot;View Details&quot;&quot; in the task details list below to view specific issues and solutions. The &quot;&quot;Top 20 Low-Score Tasks by Memory Compute Time (GB*Sec)&quot;&quot; table is sorted by memory compute time. Since large tasks may have a greater impact on the overall cluster, prioritize them.
            /// Low memory utilization
            /// The overall memory utilization of the cluster is 47.8%, which is low. Compute resources are wasted. Prioritize optimizing the top tasks with high memory compute time and low memory utilization.
            /// Among them, the average memory utilization of Tez jobs is 47.8%</para>
            /// </summary>
            [NameInMap("Suggestion")]
            [Validation(Required=false)]
            public string Suggestion { get; set; }

            /// <summary>
            /// <para>The report summary.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[Compute Detection] The compute health score is 88. The health status is good. Keep up the good work.
            /// Most tasks in the cluster remain healthy.
            /// The cluster memory utilization is 47.8%, which is low</para>
            /// </summary>
            [NameInMap("Summary")]
            [Validation(Required=false)]
            public string Summary { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C8944****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
