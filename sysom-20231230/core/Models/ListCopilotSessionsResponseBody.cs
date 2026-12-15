// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class ListCopilotSessionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned status code. A value of Success indicates that the request is successful. Other values indicate that the request failed.</para>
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
        public ListCopilotSessionsResponseBodyData Data { get; set; }
        public class ListCopilotSessionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of entries returned per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("maxResults")]
            [Validation(Required=false)]
            public long? MaxResults { get; set; }

            /// <summary>
            /// <para>The pagination token for the next page. Pass this token as is in the next request. If this field is empty, no more pages exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("nextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The sessions.</para>
            /// </summary>
            [NameInMap("sessions")]
            [Validation(Required=false)]
            public List<ListCopilotSessionsResponseBodyDataSessions> Sessions { get; set; }
            public class ListCopilotSessionsResponseBodyDataSessions : TeaModel {
                /// <summary>
                /// <para>The information about the execution that currently occupies the session.</para>
                /// </summary>
                [NameInMap("activeTurn")]
                [Validation(Required=false)]
                public ListCopilotSessionsResponseBodyDataSessionsActiveTurn ActiveTurn { get; set; }
                public class ListCopilotSessionsResponseBodyDataSessionsActiveTurn : TeaModel {
                    /// <summary>
                    /// <para>The agent ID bound to the current execution turn.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sysagent</para>
                    /// </summary>
                    [NameInMap("agentId")]
                    [Validation(Required=false)]
                    public string AgentId { get; set; }

                    /// <summary>
                    /// <para>The time when the current execution turn was created, in ISO 8601 format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-09-09T09:00:00+08:00</para>
                    /// </summary>
                    [NameInMap("createdAt")]
                    [Validation(Required=false)]
                    public string CreatedAt { get; set; }

                    /// <summary>
                    /// <para>The time when the execution ended, in ISO 8601 format. This field is empty if the execution has not ended.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-09-09T09:03:00+08:00</para>
                    /// </summary>
                    [NameInMap("finishedAt")]
                    [Validation(Required=false)]
                    public string FinishedAt { get; set; }

                    /// <summary>
                    /// <para>The cumulative number of input tokens for the current turn. This is not the incremental usage of the current event.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1200</para>
                    /// </summary>
                    [NameInMap("inputTokens")]
                    [Validation(Required=false)]
                    public long? InputTokens { get; set; }

                    /// <summary>
                    /// <para>The cumulative number of output tokens for the current turn.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>80</para>
                    /// </summary>
                    [NameInMap("outputTokens")]
                    [Validation(Required=false)]
                    public long? OutputTokens { get; set; }

                    /// <summary>
                    /// <para>The ID of the form that is waiting for user input. Use this ID when submitting user input. This field is empty if no form is pending.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>iso-boot-validation</para>
                    /// </summary>
                    [NameInMap("pendingInputId")]
                    [Validation(Required=false)]
                    public string PendingInputId { get; set; }

                    /// <summary>
                    /// <para>The execution status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>running: The execution is in progress.</description></item>
                    /// <item><description>waiting_input: Waiting for user input.</description></item>
                    /// <item><description>cancelling: The execution is being canceled.</description></item>
                    /// <item><description>completed: The execution is completed.</description></item>
                    /// <item><description>failed: The execution failed.</description></item>
                    /// <item><description>cancelled: The execution is canceled.</description></item>
                    /// <item><description>outcome_unknown: The outcome is unknown. The execution may still occupy the session and should not be automatically rerun.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>running</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>The ID of the current execution turn. Use this ID to submit user input, reconnect, or stop the execution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>t001</para>
                    /// </summary>
                    [NameInMap("turnId")]
                    [Validation(Required=false)]
                    public string TurnId { get; set; }

                    /// <summary>
                    /// <para>The time when the current execution turn was last updated, in ISO 8601 format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-09-09T09:02:00+08:00</para>
                    /// </summary>
                    [NameInMap("updatedAt")]
                    [Validation(Required=false)]
                    public string UpdatedAt { get; set; }

                }

                /// <summary>
                /// <para>The ID of the execution that currently occupies the session. This field is empty if no active execution exists.</para>
                /// 
                /// <b>Example:</b>
                /// <para>t001</para>
                /// </summary>
                [NameInMap("activeTurnId")]
                [Validation(Required=false)]
                public string ActiveTurnId { get; set; }

                /// <summary>
                /// <para>The agent ID of the session. For the current executor, refer to activeTurn.agentId.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sysagent</para>
                /// </summary>
                [NameInMap("agentId")]
                [Validation(Required=false)]
                public string AgentId { get; set; }

                /// <summary>
                /// <para>The time when the session was created, in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-09-09T09:00:00+08:00</para>
                /// </summary>
                [NameInMap("createdAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>The session ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s001</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The session title.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Troubleshoot CPU load</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The snapshot information when the scheduled task is triggered. This field is returned only for sessions created by scheduled tasks and is empty for sessions from other sources.</para>
                /// </summary>
                [NameInMap("scheduledTask")]
                [Validation(Required=false)]
                public ListCopilotSessionsResponseBodyDataSessionsScheduledTask ScheduledTask { get; set; }
                public class ListCopilotSessionsResponseBodyDataSessionsScheduledTask : TeaModel {
                    /// <summary>
                    /// <para>The ID of this scheduled execution. Different triggers of the same scheduled task use different runIds.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>run-example-001</para>
                    /// </summary>
                    [NameInMap("runId")]
                    [Validation(Required=false)]
                    public string RunId { get; set; }

                    /// <summary>
                    /// <para>The scheduled trigger time, in ISO 8601 format with a time zone. This field is empty if no record exists.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-09-09T01:00:00+00:00</para>
                    /// </summary>
                    [NameInMap("scheduledAt")]
                    [Validation(Required=false)]
                    public string ScheduledAt { get; set; }

                    /// <summary>
                    /// <para>The time when Copilot started processing this scheduled execution, in ISO 8601 format with a time zone. This is not the time when the model generates the first token.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-09-09T01:00:03+00:00</para>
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
                    /// <para>The name of the scheduled task when this trigger occurred.</para>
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
                /// <para>The session ID. Use this value to send questions, query history, and delete the session in subsequent operations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s001</para>
                /// </summary>
                [NameInMap("sessionId")]
                [Validation(Required=false)]
                public string SessionId { get; set; }

                /// <summary>
                /// <para>The source of the session. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>openapi: API call.</description></item>
                /// <item><description>cron: Scheduled task.</description></item>
                /// <item><description>im_dingtalk: DingTalk.</description></item>
                /// <item><description>im_feishu: Lark.</description></item>
                /// <item><description>alert: Alert.
                /// The server determines this value, and subsequent follow-up questions do not change the source.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>openapi</para>
                /// </summary>
                [NameInMap("sessionType")]
                [Validation(Required=false)]
                public string SessionType { get; set; }

                /// <summary>
                /// <para>The session status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>active: Not archived.</description></item>
                /// <item><description>archived: Archived.
                /// This field does not indicate whether the execution has ended.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>active</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The time when the session was last updated, in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-09-09T09:02:00+08:00</para>
                /// </summary>
                [NameInMap("updatedAt")]
                [Validation(Required=false)]
                public string UpdatedAt { get; set; }

                /// <summary>
                /// <para>The ID of the user who owns the session. The server determines this value based on the caller identity. Do not use this parameter to specify the identity on the client side.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("userId")]
                [Validation(Required=false)]
                public string UserId { get; set; }

            }

        }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The error message. If code is Success, this field is empty. Otherwise, this field contains the request error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Service temporarily unavailable</para>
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
