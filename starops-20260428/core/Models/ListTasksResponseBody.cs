// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The actual maximum number of records returned per page for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor token for the next page. This field is empty if no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJpZCI6MTAwfQ</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The summary of task counts by status for tasks that meet the filter conditions.</para>
        /// </summary>
        [NameInMap("statusCounts")]
        [Validation(Required=false)]
        public ListTasksResponseBodyStatusCounts StatusCounts { get; set; }
        public class ListTasksResponseBodyStatusCounts : TeaModel {
            /// <summary>
            /// <para>The number of tasks in the canceled status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("cancelled")]
            [Validation(Required=false)]
            public long? Cancelled { get; set; }

            /// <summary>
            /// <para>The number of tasks in the completed status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>35</para>
            /// </summary>
            [NameInMap("completed")]
            [Validation(Required=false)]
            public long? Completed { get; set; }

            /// <summary>
            /// <para>The number of tasks in the failed status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("failed")]
            [Validation(Required=false)]
            public long? Failed { get; set; }

            /// <summary>
            /// <para>The number of tasks in the ready status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ready")]
            [Validation(Required=false)]
            public long? Ready { get; set; }

            /// <summary>
            /// <para>The number of tasks in the running status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("running")]
            [Validation(Required=false)]
            public long? Running { get; set; }

            /// <summary>
            /// <para>The number of tasks in the suspended status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("suspended")]
            [Validation(Required=false)]
            public long? Suspended { get; set; }

            /// <summary>
            /// <para>The number of tasks in the timeout status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("timeout")]
            [Validation(Required=false)]
            public long? Timeout { get; set; }

        }

        /// <summary>
        /// <para>The list of task details, sorted in descending order of trigger time.</para>
        /// </summary>
        [NameInMap("tasks")]
        [Validation(Required=false)]
        public List<ListTasksResponseBodyTasks> Tasks { get; set; }
        public class ListTasksResponseBodyTasks : TeaModel {
            /// <summary>
            /// <para>The list of artifacts produced by the task, in JSON array string format. Each item contains fields such as path and kind. This field is an empty string or an empty array if no artifacts are produced.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;path&quot;:&quot;missions/daily-ops-mission/artifacts/report.md&quot;,&quot;kind&quot;:&quot;add&quot;}]</para>
            /// </summary>
            [NameInMap("artifacts")]
            [Validation(Required=false)]
            public string Artifacts { get; set; }

            /// <summary>
            /// <para>The ID of the blueprint that triggered the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cron-daily-check</para>
            /// </summary>
            [NameInMap("blueprintId")]
            [Validation(Required=false)]
            public string BlueprintId { get; set; }

            /// <summary>
            /// <para>The type of the blueprint that triggered the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>cron: Scheduled trigger.</description></item>
            /// <item><description>calendar: Calendar trigger.</description></item>
            /// <item><description>event: Event trigger.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cron</para>
            /// </summary>
            [NameInMap("blueprintType")]
            [Validation(Required=false)]
            public string BlueprintType { get; set; }

            /// <summary>
            /// <para>The time when the task finished execution, in ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ). This field is empty if the task has not finished.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-01T08:02:15Z</para>
            /// </summary>
            [NameInMap("endTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The error message when the task fails or encounters an exception. This field is empty if the task succeeds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Execution timed out</para>
            /// </summary>
            [NameInMap("errorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The name of the mission to which the task belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>daily-ops-mission</para>
            /// </summary>
            [NameInMap("missionName")]
            [Validation(Required=false)]
            public string MissionName { get; set; }

            /// <summary>
            /// <para>The ID of the region where the task is executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The time when the task started execution, in ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ). This field is empty if the task has not started.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-01T08:00:02Z</para>
            /// </summary>
            [NameInMap("startTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The current status of the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>ready: Pending.</description></item>
            /// <item><description>running: Running.</description></item>
            /// <item><description>completed: Completed.</description></item>
            /// <item><description>failed: Failed.</description></item>
            /// <item><description>cancelled: Canceled.</description></item>
            /// <item><description>timeout: Timed out.</description></item>
            /// <item><description>suspended: Suspended.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>completed</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The unique identifier of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>v1_a1b2c3d4e5f678901234567890ab</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The ID of the thread associated with the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>thread-1a2b3c4d5e6f</para>
            /// </summary>
            [NameInMap("threadId")]
            [Validation(Required=false)]
            public string ThreadId { get; set; }

            /// <summary>
            /// <para>The title of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Daily inspection report</para>
            /// </summary>
            [NameInMap("title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The time when the task was triggered, in ISO 8601 UTC format (YYYY-MM-DDTHH:mm:ssZ).</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-01T08:00:00Z</para>
            /// </summary>
            [NameInMap("triggerTime")]
            [Validation(Required=false)]
            public string TriggerTime { get; set; }

        }

        /// <summary>
        /// <para>The total number of tasks that meet the filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>42</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
