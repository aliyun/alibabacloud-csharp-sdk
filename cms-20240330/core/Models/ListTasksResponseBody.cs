// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The maximum number of tasks returned per page in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. An empty string indicates that no more pages are available. To query the next page, pass this value as is to the nextToken parameter in the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cmF3LW90cy1uZXh0LXRva2Vu</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the API request, which is used to locate the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-request-id</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The number of tasks that match the filter conditions, counted by status, covering all pages of the matched results.</para>
        /// </summary>
        [NameInMap("statusCounts")]
        [Validation(Required=false)]
        public ListTasksResponseBodyStatusCounts StatusCounts { get; set; }
        public class ListTasksResponseBodyStatusCounts : TeaModel {
            /// <summary>
            /// <para>The number of tasks that match the filter conditions and are in the cancelled status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("cancelled")]
            [Validation(Required=false)]
            public long? Cancelled { get; set; }

            /// <summary>
            /// <para>The number of tasks that match the filter conditions and are in the completed status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("completed")]
            [Validation(Required=false)]
            public long? Completed { get; set; }

            /// <summary>
            /// <para>The number of tasks that match the filter conditions and are in the failed status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>25</para>
            /// </summary>
            [NameInMap("failed")]
            [Validation(Required=false)]
            public long? Failed { get; set; }

            /// <summary>
            /// <para>The number of tasks that match the filter conditions and are in the ready status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ready")]
            [Validation(Required=false)]
            public long? Ready { get; set; }

            /// <summary>
            /// <para>The number of tasks that match the filter conditions and are in the running status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("running")]
            [Validation(Required=false)]
            public long? Running { get; set; }

            /// <summary>
            /// <para>The number of tasks that match the filter conditions and are in the suspended status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("suspended")]
            [Validation(Required=false)]
            public long? Suspended { get; set; }

            /// <summary>
            /// <para>The number of tasks that match the filter conditions and are in the timeout status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("timeout")]
            [Validation(Required=false)]
            public long? Timeout { get; set; }

        }

        /// <summary>
        /// <para>The list of execution tasks on the current page, sorted by trigger time in descending order.</para>
        /// </summary>
        [NameInMap("tasks")]
        [Validation(Required=false)]
        public List<ListTasksResponseBodyTasks> Tasks { get; set; }
        public class ListTasksResponseBodyTasks : TeaModel {
            /// <summary>
            /// <para>The artifact information of the task, returned as a string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("artifacts")]
            [Validation(Required=false)]
            public string Artifacts { get; set; }

            /// <summary>
            /// <para>The ID of the blueprint corresponding to the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ca</para>
            /// </summary>
            [NameInMap("blueprintId")]
            [Validation(Required=false)]
            public string BlueprintId { get; set; }

            /// <summary>
            /// <para>The type of the blueprint corresponding to the task. Valid values: <c>cron</c> (Cron scheduling), <c>calendar</c> (calendar scheduling), and <c>event</c> (event triggering).</para>
            /// 
            /// <b>Example:</b>
            /// <para>calendar</para>
            /// </summary>
            [NameInMap("blueprintType")]
            [Validation(Required=false)]
            public string BlueprintType { get; set; }

            /// <summary>
            /// <para>The time when the task finished execution, in ISO 8601 format.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-20T01:02:10Z</para>
            /// </summary>
            [NameInMap("endTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The execution error message of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Task execution failed</para>
            /// </summary>
            [NameInMap("errorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The name of the mission to which the task belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-mission</para>
            /// </summary>
            [NameInMap("missionName")]
            [Validation(Required=false)]
            public string MissionName { get; set; }

            /// <summary>
            /// <para>The region ID in the task record.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The time when the task started execution, in ISO 8601 format.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-20T01:00:05Z</para>
            /// </summary>
            [NameInMap("startTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The current status of the task. Common values include <c>ready</c> (pending), <c>running</c> (running), <c>completed</c> (completed), <c>failed</c> (failed), <c>cancelled</c> (cancelled), <c>timeout</c> (timed out), and <c>suspended</c> (suspended).</para>
            /// 
            /// <b>Example:</b>
            /// <para>failed</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the execution task, which is used to identify the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>q7_3m18p04b62957nr3180d462hcv9k</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The ID of the session associated with the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>thread-t951g0-2lh8stq6</para>
            /// </summary>
            [NameInMap("threadId")]
            [Validation(Required=false)]
            public string ThreadId { get; set; }

            /// <summary>
            /// <para>The title of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Daily health check</para>
            /// </summary>
            [NameInMap("title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>The time when the task was triggered, returned in ISO 8601 format in UTC.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-20T01:00:00Z</para>
            /// </summary>
            [NameInMap("triggerTime")]
            [Validation(Required=false)]
            public string TriggerTime { get; set; }

        }

        /// <summary>
        /// <para>The total number of tasks that meet the filter conditions, covering all pages of the matched results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
