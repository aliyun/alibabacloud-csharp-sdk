// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class CreateCopilotSessionResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateCopilotSessionResponseBodyData Data { get; set; }
        public class CreateCopilotSessionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The information about the current active execution.</para>
            /// </summary>
            [NameInMap("activeTurn")]
            [Validation(Required=false)]
            public CreateCopilotSessionResponseBodyDataActiveTurn ActiveTurn { get; set; }
            public class CreateCopilotSessionResponseBodyDataActiveTurn : TeaModel {
                /// <summary>
                /// <para>The time when the execution was created. The time is in ISO 8601 format and includes the time zone offset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T10:01:00+08:00</para>
                /// </summary>
                [NameInMap("createdAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>The time when the execution finished. The time is in ISO 8601 format and includes the time zone offset. If the execution has not finished, the value is null.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T10:02:00+08:00</para>
                /// </summary>
                [NameInMap("finishedAt")]
                [Validation(Required=false)]
                public string FinishedAt { get; set; }

                /// <summary>
                /// <para>The cumulative number of input tokens consumed during this execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1200</para>
                /// </summary>
                [NameInMap("inputTokens")]
                [Validation(Required=false)]
                public long? InputTokens { get; set; }

                /// <summary>
                /// <para>The cumulative number of output tokens generated during this execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("outputTokens")]
                [Validation(Required=false)]
                public long? OutputTokens { get; set; }

                /// <summary>
                /// <para>The ID of the form that is waiting for user input. Use this value when submitting user input. If no form is pending submission, the value is null.</para>
                /// 
                /// <b>Example:</b>
                /// <para>form-001</para>
                /// </summary>
                [NameInMap("pendingInputId")]
                [Validation(Required=false)]
                public string PendingInputId { get; set; }

                /// <summary>
                /// <para>The execution status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>running</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The execution ID. Use this value to submit user input, reconnect to the event stream, or stop the execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d71fc5ceac2949f39a264c8a585f3148</para>
                /// </summary>
                [NameInMap("turnId")]
                [Validation(Required=false)]
                public string TurnId { get; set; }

                /// <summary>
                /// <para>The time when the execution was updated. The time is in ISO 8601 format and includes the time zone offset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T10:01:30+08:00</para>
                /// </summary>
                [NameInMap("updatedAt")]
                [Validation(Required=false)]
                public string UpdatedAt { get; set; }

            }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-29T10:00:00+08:00</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The cursor of the latest persisted event in the session. For a newly created session that has no events, the value is &quot;0&quot;. This field is a decimal string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("cursor")]
            [Validation(Required=false)]
            public string Cursor { get; set; }

            /// <summary>
            /// <para>The information about the latest execution.</para>
            /// </summary>
            [NameInMap("lastTurn")]
            [Validation(Required=false)]
            public CreateCopilotSessionResponseBodyDataLastTurn LastTurn { get; set; }
            public class CreateCopilotSessionResponseBodyDataLastTurn : TeaModel {
                /// <summary>
                /// <para>The time when the execution was created. The time is in ISO 8601 format and includes the time zone offset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T10:01:00+08:00</para>
                /// </summary>
                [NameInMap("createdAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>The time when the execution finished. The time is in ISO 8601 format and includes the time zone offset. If the execution has not finished, the value is null.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T10:01:00+08:00</para>
                /// </summary>
                [NameInMap("finishedAt")]
                [Validation(Required=false)]
                public string FinishedAt { get; set; }

                /// <summary>
                /// <para>The cumulative number of input tokens consumed during this execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1200</para>
                /// </summary>
                [NameInMap("inputTokens")]
                [Validation(Required=false)]
                public long? InputTokens { get; set; }

                /// <summary>
                /// <para>The cumulative number of output tokens generated during this execution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("outputTokens")]
                [Validation(Required=false)]
                public long? OutputTokens { get; set; }

                /// <summary>
                /// <para>The ID of the form that is waiting for user input.</para>
                /// 
                /// <b>Example:</b>
                /// <para>form-001</para>
                /// </summary>
                [NameInMap("pendingInputId")]
                [Validation(Required=false)]
                public string PendingInputId { get; set; }

                /// <summary>
                /// <para>The execution status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>completed</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The execution ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d71fc5ceac2949f39a264c8a585f3148</para>
                /// </summary>
                [NameInMap("turnId")]
                [Validation(Required=false)]
                public string TurnId { get; set; }

                /// <summary>
                /// <para>The time when the execution was updated. The time is in ISO 8601 format and includes the time zone offset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T10:01:00+08:00</para>
                /// </summary>
                [NameInMap("updatedAt")]
                [Validation(Required=false)]
                public string UpdatedAt { get; set; }

            }

            /// <summary>
            /// <para>The session name. If not specified, the value is New Session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Troubleshoot CPU load</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The information about the associated scheduled task.</para>
            /// </summary>
            [NameInMap("scheduledTask")]
            [Validation(Required=false)]
            public CreateCopilotSessionResponseBodyDataScheduledTask ScheduledTask { get; set; }
            public class CreateCopilotSessionResponseBodyDataScheduledTask : TeaModel {
                /// <summary>
                /// <para>The ID of this scheduled execution, which is used to distinguish different trigger records of the same scheduled task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>run-example-001</para>
                /// </summary>
                [NameInMap("runId")]
                [Validation(Required=false)]
                public string RunId { get; set; }

                /// <summary>
                /// <para>The scheduled trigger time. The time is in ISO 8601 format and includes the time zone offset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T09:00:00+08:00</para>
                /// </summary>
                [NameInMap("scheduledAt")]
                [Validation(Required=false)]
                public string ScheduledAt { get; set; }

                /// <summary>
                /// <para>The time when Copilot started processing this schedule. The time is in ISO 8601 format and includes the time zone offset.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-29T09:00:00+08:00</para>
                /// </summary>
                [NameInMap("startedAt")]
                [Validation(Required=false)]
                public string StartedAt { get; set; }

                /// <summary>
                /// <para>The ID of the associated scheduled task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>42</para>
                /// </summary>
                [NameInMap("taskId")]
                [Validation(Required=false)]
                public long? TaskId { get; set; }

                /// <summary>
                /// <para>The task name when the scheduled task was triggered. Subsequent changes to the task name do not affect this value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Daily inspection</para>
                /// </summary>
                [NameInMap("taskName")]
                [Validation(Required=false)]
                public string TaskName { get; set; }

                /// <summary>
                /// <para>The scheduling time zone of the scheduled task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Asia/Shanghai</para>
                /// </summary>
                [NameInMap("timezone")]
                [Validation(Required=false)]
                public string Timezone { get; set; }

            }

            /// <summary>
            /// <para>The session ID. Use this value to send messages, query, update, or delete the session later.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c356bc310e4345c3a602a2912322ad21</para>
            /// </summary>
            [NameInMap("sessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>The session source. Valid values: openapi for active calls, cron for scheduled tasks, im_dingtalk for DingTalk, im_feishu for Lark, and alert for alerts. The session created by this operation is openapi.</para>
            /// 
            /// <b>Example:</b>
            /// <para>openapi</para>
            /// </summary>
            [NameInMap("sessionType")]
            [Validation(Required=false)]
            public string SessionType { get; set; }

            /// <summary>
            /// <para>The session status. The session created by this operation is active, which indicates that the session is available. It does not indicate that the agent is executing a task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-29T10:00:00+08:00</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// <list type="bullet">
        /// <item><description>If <c>code == Success</c>, this field is empty.</description></item>
        /// <item><description>Otherwise, this field contains the request error message.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which can be used for end-to-end diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5BC79EF5-798B-5499-9683-4E14EBBBF712</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
