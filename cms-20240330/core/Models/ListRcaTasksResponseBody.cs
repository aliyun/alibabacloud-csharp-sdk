// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListRcaTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The maxResults Settings value returned for the current paged query when paging is used. If you query a single node by taskId, 1 is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor for the next page. If a value is returned, pass it as the nextToken parameter in the next request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cmNhLXBhZ2UtMi1zYW1wbGU=</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>3FA85F64-5717-4562-B3FC-2C963F66AFA6</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of root cause analysis tasks returned in the current query. Each element represents a task.</para>
        /// </summary>
        [NameInMap("taskList")]
        [Validation(Required=false)]
        public List<ListRcaTasksResponseBodyTaskList> TaskList { get; set; }
        public class ListRcaTasksResponseBodyTaskList : TeaModel {
            /// <summary>
            /// <para>The alert identifier associated with the task that is directly triggered by an alert. The format is alert rule ID:alert flow ID. This field is empty in incident scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>71f046c8-5e2b-4d93-8a1c-c457957a8f0c:6a9c1ce2d8f54a83b073e9d44f</para>
            /// </summary>
            [NameInMap("alertId")]
            [Validation(Required=false)]
            public string AlertId { get; set; }

            /// <summary>
            /// <para>The summary of the root cause analysis results, returned as a JSON string. The hasDiagnosisReport field indicates whether a diagnostic report is included. The notificationContent field is returned when text is available, and the content is the diagnostic report or analysis text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;version&quot;:1,&quot;hasDiagnosisReport&quot;:false,&quot;notificationContent&quot;:&quot;Alert context check completed.&quot;}</para>
            /// </summary>
            [NameInMap("analysisResult")]
            [Validation(Required=false)]
            public string AnalysisResult { get; set; }

            /// <summary>
            /// <para>The name of the digital employee that executes the root cause analysis task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>apsara-ops</para>
            /// </summary>
            [NameInMap("digitalEmployeeName")]
            [Validation(Required=false)]
            public string DigitalEmployeeName { get; set; }

            /// <summary>
            /// <para>The error message recorded when the root cause analysis task fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RCA analysis timed out: The task ran for 21 minutes, exceeding the maximum duration of 20 minutes. Try analyzing again</para>
            /// </summary>
            [NameInMap("errorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>The incident identifier associated with the task. For tasks directly triggered by alerts, the associated identifier is in the format of alert-<alert rule ID>:<alert flow ID>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>alert-71f046c8-5e2b-4d93-8a1c-c457957a8f0c:6a9c1ce2d8f54a83b073e9d44f</para>
            /// </summary>
            [NameInMap("incidentUuid")]
            [Validation(Required=false)]
            public string IncidentUuid { get; set; }

            /// <summary>
            /// <para>The region ID of the root cause analysis task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The status of the root cause analysis task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>pending: The task is pending.</description></item>
            /// <item><description>analyzing: The task is being analyzed.</description></item>
            /// <item><description>completed: The task is completed.</description></item>
            /// <item><description>failed: The task failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>failed</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The ID of the root cause analysis task. You can use this value as the taskId request parameter to query the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8c61dd4f-3a27-4d54-b2a7-329b33d2617c</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The ID of the session used by the digital employee to perform root cause analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>thread-ab12cd-e3f45a6b7c8d9</para>
            /// </summary>
            [NameInMap("threadId")]
            [Validation(Required=false)]
            public string ThreadId { get; set; }

            /// <summary>
            /// <para>The time when the task was created. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1797559200000</para>
            /// </summary>
            [NameInMap("time")]
            [Validation(Required=false)]
            public long? Time { get; set; }

            /// <summary>
            /// <para>The trigger method of the task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>manual: The task is manually triggered.</description></item>
            /// <item><description>auto: The task is automatically triggered.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>auto</para>
            /// </summary>
            [NameInMap("triggerSource")]
            [Validation(Required=false)]
            public string TriggerSource { get; set; }

            /// <summary>
            /// <para>The name of the workspace to which the root cause analysis task belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test-workspace</para>
            /// </summary>
            [NameInMap("workspace")]
            [Validation(Required=false)]
            public string Workspace { get; set; }

        }

        /// <summary>
        /// <para>The total number of tasks that meet the query conditions. If you query a task by taskId and the task is found, the value 1 is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
