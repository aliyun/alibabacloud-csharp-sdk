// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListSessionScanTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A backend error code such as ERR.* or InvalidParameter.* indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The list of session scan tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;definitionId&quot;:&quot;1024&quot;,&quot;name&quot;:&quot;Weekly Feedback Analysis&quot;,&quot;analysisType&quot;:&quot;CUSTOM_ANALYSIS&quot;,&quot;scenario&quot;:&quot;FEEDBACK&quot;,&quot;executionMode&quot;:&quot;MANUAL&quot;,&quot;version&quot;:1,&quot;scheduleEnabled&quot;:false}]</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListSessionScanTasksResponseBodyItems> Items { get; set; }
        public class ListSessionScanTasksResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The analysis type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>SEMANTIC: semantic optimization.</description></item>
            /// <item><description>CUSTOM_ANALYSIS: custom analysis.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CUSTOM_ANALYSIS</para>
            /// </summary>
            [NameInMap("analysisType")]
            [Validation(Required=false)]
            public string AnalysisType { get; set; }

            /// <summary>
            /// <para>The task definition ID, which is returned when a task is created or listed. The value is a string representing a positive integer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("definitionId")]
            [Validation(Required=false)]
            public string DefinitionId { get; set; }

            /// <summary>
            /// <para>The execution mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>MANUAL: manual.</description></item>
            /// <item><description>SCHEDULED: scheduled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>MANUAL</para>
            /// </summary>
            [NameInMap("executionMode")]
            [Validation(Required=false)]
            public string ExecutionMode { get; set; }

            /// <summary>
            /// <para>The task name. The length is 1 to 30 characters after leading and trailing spaces are removed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Weekly Feedback Analysis</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The next scheduled execution time. The time is displayed in UTC. This parameter is empty if the scheduled plan is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-21T01:00:00Z</para>
            /// </summary>
            [NameInMap("nextRunAt")]
            [Validation(Required=false)]
            public string NextRunAt { get; set; }

            /// <summary>
            /// <para>The analysis scenario. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>GENERAL: general analysis. This is the default value.</description></item>
            /// <item><description>FEEDBACK: thumbs-up and thumbs-down analysis.</description></item>
            /// <item><description>CREDIT: actual deduction analysis.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FEEDBACK</para>
            /// </summary>
            [NameInMap("scenario")]
            [Validation(Required=false)]
            public string Scenario { get; set; }

            /// <summary>
            /// <para>Indicates whether the scheduled plan is enabled. If disabled, scheduled execution is not triggered.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("scheduleEnabled")]
            [Validation(Required=false)]
            public bool? ScheduleEnabled { get; set; }

            /// <summary>
            /// <para>The time when the configuration was last updated. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-14T01:00:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>The current task version. Specify the version number returned by the latest query when you update the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("version")]
            [Validation(Required=false)]
            public int? Version { get; set; }

        }

        /// <summary>
        /// <para>The error message. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records visible based on the current permissions and filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
