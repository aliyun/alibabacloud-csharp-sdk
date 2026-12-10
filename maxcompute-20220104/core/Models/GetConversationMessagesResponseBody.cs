// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetConversationMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The conversation message history and pagination information.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetConversationMessagesResponseBodyData Data { get; set; }
        public class GetConversationMessagesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The public failure information of the execution when reading a shared system scheduled task conversation.</para>
            /// </summary>
            [NameInMap("executionError")]
            [Validation(Required=false)]
            public GetConversationMessagesResponseBodyDataExecutionError ExecutionError { get; set; }
            public class GetConversationMessagesResponseBodyDataExecutionError : TeaModel {
                /// <summary>
                /// <para>The public error code of the system task execution, which can be used to distinguish timeouts from other execution failures.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AGENT_EXECUTION_FAILED</para>
                /// </summary>
                [NameInMap("code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The cause of the failure that can be displayed to the user.</para>
                /// 
                /// <b>Example:</b>
                /// <para>This analysis could not be completed. Please try again later.</para>
                /// </summary>
                [NameInMap("message")]
                [Validation(Required=false)]
                public string Message { get; set; }

                /// <summary>
                /// <para>The original request ID of the system task execution, which can be used to locate the failure.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ma-exec-01jf8t2k6z1r3h5n7q9xb2cd4e</para>
                /// </summary>
                [NameInMap("requestId")]
                [Validation(Required=false)]
                public string RequestId { get; set; }

                /// <summary>
                /// <para>Specifies whether the failed system task can be retried.</para>
                /// </summary>
                [NameInMap("retryable")]
                [Validation(Required=false)]
                public bool? Retryable { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of entries to return for this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("maxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The list of messages, sorted by creation time.</para>
            /// </summary>
            [NameInMap("messages")]
            [Validation(Required=false)]
            public List<GetConversationMessagesResponseBodyDataMessages> Messages { get; set; }
            public class GetConversationMessagesResponseBodyDataMessages : TeaModel {
                /// <summary>
                /// <para>The presentation snapshot of the final reply, which includes segmented content and reference information used to render the final answer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;version&quot;:1,&quot;answerId&quot;:&quot;answer:9f8e7d6c5b4a39281706f5e4d3c2b1a0&quot;,&quot;revision&quot;:1,&quot;status&quot;:&quot;completed&quot;,&quot;segments&quot;:[{&quot;id&quot;:&quot;answer:9f8e7d6c5b4a39281706f5e4d3c2b1a0:0&quot;,&quot;type&quot;:&quot;markdown&quot;,&quot;text&quot;:&quot;The analysis of sales trends over the past 30 days is as follows.\n\n&quot;},{&quot;id&quot;:&quot;answer:9f8e7d6c5b4a39281706f5e4d3c2b1a0:1&quot;,&quot;type&quot;:&quot;artifact_ref&quot;,&quot;state&quot;:&quot;resolved&quot;,&quot;title&quot;:&quot;Sales Trend Analysis Report for the Past 30 Days&quot;,&quot;artifactId&quot;:&quot;01J5ZKQ8M7N2P4R6T8V0W2X4Y6&quot;,&quot;blockId&quot;:&quot;report_0123456789abcdef0123456789abcdef&quot;,&quot;sha256&quot;:&quot;a1b2c3d4e5f60718293a4b5c6d7e8f90123456789abcdef0123456789abcdef0&quot;}]}</para>
                /// </summary>
                [NameInMap("answerPresentation")]
                [Validation(Required=false)]
                public Dictionary<string, object> AnswerPresentation { get; set; }

                /// <summary>
                /// <para>The list of structured content blocks of the message, which carry the reasoning process, execution progress, pending confirmation operations, and analysis artifacts.</para>
                /// </summary>
                [NameInMap("blocks")]
                [Validation(Required=false)]
                public List<GetConversationMessagesResponseBodyDataMessagesBlocks> Blocks { get; set; }
                public class GetConversationMessagesResponseBodyDataMessagesBlocks : TeaModel {
                    /// <summary>
                    /// <para>The text content of the content block.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Executing SQL query..</para>
                    /// </summary>
                    [NameInMap("content")]
                    [Validation(Required=false)]
                    public string Content { get; set; }

                    /// <summary>
                    /// <para>The structured data of the content block, which varies depending on the type. For example, a progress block contains tool references, inputs and outputs, and execution duration, while an action block contains the details of the pending confirmation operation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;tool&quot;:{&quot;name&quot;:&quot;sql_execute&quot;,&quot;label&quot;:&quot;SQL Execute&quot;,&quot;callId&quot;:&quot;call_9f8e7d6c5b4a39281706f5e4d3c2b1a0&quot;},&quot;input&quot;:{&quot;sql&quot;:&quot;SELECT ds, SUM(amount) AS total FROM sales WHERE ds &gt;= &quot;20260801&quot; GROUP BY ds ORDER BY ds;&quot;},&quot;output&quot;:{&quot;kind&quot;:&quot;json&quot;,&quot;value&quot;:{&quot;rowCount&quot;:30},&quot;truncated&quot;:false},&quot;timing&quot;:{&quot;startedAt&quot;:1756284818000,&quot;finishedAt&quot;:1756284825000,&quot;durationMs&quot;:7000}}</para>
                    /// </summary>
                    [NameInMap("data")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> Data { get; set; }

                    /// <summary>
                    /// <para>The content block ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>progress_0123456789abcdef0123456789abcdef</para>
                    /// </summary>
                    [NameInMap("id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The role of the message to which the content block belongs, such as assistant.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>assistant</para>
                    /// </summary>
                    [NameInMap("role")]
                    [Validation(Required=false)]
                    public string Role { get; set; }

                    /// <summary>
                    /// <para>The source information of the content block, which may include the SQL statement used to generate the block, associated tables, and project name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;projectName&quot;:&quot;odps_project&quot;,&quot;sql&quot;:&quot;SELECT ds, SUM(amount) AS total FROM sales WHERE ds &gt;= &quot;20260801&quot; GROUP BY ds ORDER BY ds;&quot;,&quot;executionId&quot;:&quot;20260827085338123abcdefg&quot;,&quot;tables&quot;:[&quot;odps_project.sales&quot;],&quot;generatedAt&quot;:1756284818}</para>
                    /// </summary>
                    [NameInMap("source")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> Source { get; set; }

                    /// <summary>
                    /// <para>The status of the content block. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>ready: Ready.</description></item>
                    /// <item><description>running: Running.</description></item>
                    /// <item><description>completed: Completed.</description></item>
                    /// <item><description>error: Error.</description></item>
                    /// <item><description>cancelled: Cancelled.</description></item>
                    /// <item><description>required: Pending confirmation.</description></item>
                    /// <item><description>resolved: Resolved.</description></item>
                    /// <item><description>rejected: Rejected.</description></item>
                    /// <item><description>expired: Expired.</description></item>
                    /// <item><description>partial: Partially completed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>completed</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>The title of the content block.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Execute SQL query</para>
                    /// </summary>
                    [NameInMap("title")]
                    [Validation(Required=false)]
                    public string Title { get; set; }

                    /// <summary>
                    /// <para>The type of the content block. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>table: Table.</description></item>
                    /// <item><description>progress: Execution progress.</description></item>
                    /// <item><description>reasoning: Reasoning process.</description></item>
                    /// <item><description>action: Pending confirmation operation.</description></item>
                    /// <item><description>agent_handoff: Agent handoff.</description></item>
                    /// <item><description>chart: Chart.</description></item>
                    /// <item><description>dashboard: Dashboard.</description></item>
                    /// <item><description>report: Report.</description></item>
                    /// <item><description>dataset: Dataset.</description></item>
                    /// <item><description>sql: SQL.</description></item>
                    /// <item><description>python: Python.</description></item>
                    /// <item><description>maxframe: MaxFrame.</description></item>
                    /// <item><description>udf: UDF.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>progress</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The task command and display status selected by the server for this turn, which is used to restore the task entry point during history playback.</para>
                /// </summary>
                [NameInMap("commandSelection")]
                [Validation(Required=false)]
                public GetConversationMessagesResponseBodyDataMessagesCommandSelection CommandSelection { get; set; }
                public class GetConversationMessagesResponseBodyDataMessagesCommandSelection : TeaModel {
                    /// <summary>
                    /// <para>The analysis mode for this turn. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>standard: Standard mode.</description></item>
                    /// <item><description>deep: Deep analysis mode.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>standard</para>
                    /// </summary>
                    [NameInMap("analysisMode")]
                    [Validation(Required=false)]
                    public string AnalysisMode { get; set; }

                    /// <summary>
                    /// <para>The ID of the selected preset command. This field is not returned if no command is selected.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>task.analyze</para>
                    /// </summary>
                    [NameInMap("commandId")]
                    [Validation(Required=false)]
                    public string CommandId { get; set; }

                    /// <summary>
                    /// <para>The ID of the business domain associated with the command.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>domain-sales</para>
                    /// </summary>
                    [NameInMap("domainId")]
                    [Validation(Required=false)]
                    public string DomainId { get; set; }

                    /// <summary>
                    /// <para>The name of the skill associated with the command.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sales-analysis</para>
                    /// </summary>
                    [NameInMap("skillName")]
                    [Validation(Required=false)]
                    public string SkillName { get; set; }

                    /// <summary>
                    /// <para>The command selection status. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>accepted: Accepted.</description></item>
                    /// <item><description>activated: Activated.</description></item>
                    /// <item><description>rejected: Rejected.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>activated</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                    /// <summary>
                    /// <para>The ID of the turn to which the command selection belongs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9f8e7d6c5b4a39281706f5e4d3c2b1a0</para>
                    /// </summary>
                    [NameInMap("turnId")]
                    [Validation(Required=false)]
                    public string TurnId { get; set; }

                    /// <summary>
                    /// <para>The workflow plan draft saved for the current conversation turn. The plan field contains the collected configurations, the missing field lists the parameters that still need to be supplemented, and the planVersion field identifies the saved plan version.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;workflowId&quot;:&quot;text-dedup&quot;,&quot;stage&quot;:&quot;plan&quot;,&quot;plan&quot;:{&quot;project&quot;:&quot;demo_project&quot;,&quot;schema&quot;:&quot;default&quot;,&quot;mode&quot;:&quot;training&quot;},&quot;missing&quot;:[&quot;table&quot;,&quot;id&quot;,&quot;text&quot;],&quot;planVersion&quot;:&quot;pv-example&quot;}</para>
                    /// </summary>
                    [NameInMap("workflowDraft")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> WorkflowDraft { get; set; }

                    /// <summary>
                    /// <para>The workflow execution information for the current conversation turn. The executionId field identifies this execution, the planVersion field associates the plan used, the action field indicates the executed operation, and the status field indicates whether the execution is accepted, started, or succeeded.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;executionId&quot;:&quot;run-0123456789abcdef0123456789abcdef&quot;,&quot;planVersion&quot;:&quot;pv-example&quot;,&quot;action&quot;:&quot;sample&quot;,&quot;status&quot;:&quot;started&quot;}</para>
                    /// </summary>
                    [NameInMap("workflowExecution")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> WorkflowExecution { get; set; }

                    /// <summary>
                    /// <para>The ID of the Solutions workflow associated with the command.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>wf-sales-review</para>
                    /// </summary>
                    [NameInMap("workflowId")]
                    [Validation(Required=false)]
                    public string WorkflowId { get; set; }

                }

                /// <summary>
                /// <para>The text content of the message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The analysis of sales trends over the past 30 days is complete. See the chart below for the results</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The time when the message was created. The time is displayed in UTC and follows the RFC 3339 format, such as 2026-08-27T08:53:38.000Z.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-08-27T08:53:38.000Z</para>
                /// </summary>
                [NameInMap("createdAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>The message ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>msg_assistant_0123456789abcdef0123456789abcdef</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the MaxCompute project associated with the message. This field is an empty string if no project is associated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>odps_project</para>
                /// </summary>
                [NameInMap("projectName")]
                [Validation(Required=false)]
                public string ProjectName { get; set; }

                /// <summary>
                /// <para>The role of the message. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>user: User message.</description></item>
                /// <item><description>assistant: Agent reply.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>assistant</para>
                /// </summary>
                [NameInMap("role")]
                [Validation(Required=false)]
                public string Role { get; set; }

                /// <summary>
                /// <para>The status of the message. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>running: Generating.</description></item>
                /// <item><description>completed: Completed.</description></item>
                /// <item><description>failed: Failed.</description></item>
                /// <item><description>cancelled: Cancelled.</description></item>
                /// <item><description>partial: Partially completed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>completed</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The list of message timeline entries, which record text snippets and content block references in chronological order to restore the complete display of the message.</para>
                /// </summary>
                [NameInMap("timeline")]
                [Validation(Required=false)]
                public List<Dictionary<string, object>> Timeline { get; set; }

                /// <summary>
                /// <para>The ID of the turn to which the message belongs. Messages generated by the same request share the same turn.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9f8e7d6c5b4a39281706f5e4d3c2b1a0</para>
                /// </summary>
                [NameInMap("turnId")]
                [Validation(Required=false)]
                public string TurnId { get; set; }

                /// <summary>
                /// <para>The workflow stage results associated with the current message. The workflowId field identifies the workflow, and the stage field identifies the stage. The remaining fields are determined by the workflow and stage. For example, text deduplication returns the collected configurations and the parameters that still need to be supplemented during the planning stage.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;workflowId&quot;:&quot;text-dedup&quot;,&quot;stage&quot;:&quot;plan&quot;,&quot;plan&quot;:{&quot;project&quot;:&quot;demo_project&quot;,&quot;schema&quot;:&quot;default&quot;,&quot;mode&quot;:&quot;training&quot;},&quot;missing&quot;:[&quot;table&quot;,&quot;id&quot;,&quot;text&quot;]}</para>
                /// </summary>
                [NameInMap("workflowResult")]
                [Validation(Required=false)]
                public Dictionary<string, object> WorkflowResult { get; set; }

                /// <summary>
                /// <para>The data format version of the workflow results, which is used to parse workflowResult. The current version is 1.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("workflowResultVersion")]
                [Validation(Required=false)]
                public int? WorkflowResultVersion { get; set; }

            }

            /// <summary>
            /// <para>The pagination token for the next page. An empty string indicates that no more data is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJvZmZzZXQiOjUwfQ==</para>
            /// </summary>
            [NameInMap("nextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The refresh results of the analysis runs for this read operation. This field is returned only when the refreshRuns request parameter is set to true. It indicates the freshness of the refresh for this read operation and does not represent the execution results of the analysis jobs themselves.</para>
            /// </summary>
            [NameInMap("runRefresh")]
            [Validation(Required=false)]
            public GetConversationMessagesResponseBodyDataRunRefresh RunRefresh { get; set; }
            public class GetConversationMessagesResponseBodyDataRunRefresh : TeaModel {
                /// <summary>
                /// <para>The list of IDs of the runs that were successfully refreshed. A maximum of five IDs are returned.</para>
                /// </summary>
                [NameInMap("refreshedRunIds")]
                [Validation(Required=false)]
                public List<string> RefreshedRunIds { get; set; }

                /// <summary>
                /// <para>The refresh status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>refreshed: Refreshed.</description></item>
                /// <item><description>partial: Partially refreshed.</description></item>
                /// <item><description>unconfirmed: Unconfirmed.</description></item>
                /// <item><description>not_needed: No refresh needed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>refreshed</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The list of IDs of the runs whose latest status could not be confirmed. A maximum of five IDs are returned.</para>
                /// </summary>
                [NameInMap("unconfirmedRunIds")]
                [Validation(Required=false)]
                public List<string> UnconfirmedRunIds { get; set; }

            }

            /// <summary>
            /// <para>The current status of the conversation. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>idle: Idle.</description></item>
            /// <item><description>running: Running.</description></item>
            /// <item><description>waiting_approval: Waiting for confirmation.</description></item>
            /// <item><description>completed: Completed.</description></item>
            /// <item><description>failed: Failed.</description></item>
            /// <item><description>cancelled: Cancelled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>idle</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The error code. This field is not returned if the call is successful. If the call fails, a specific error code is returned to help identify the cause of the error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is not returned if the call is successful. If the call fails, a human-readable error description is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The business status code. This field is not returned if the call is successful. If the call fails, the corresponding HTTP error code is returned, such as 400, 403, 404, or 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID, which uniquely identifies the request and can be used for troubleshooting and log correlation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A3F5B7C9-1D2E-4F6A-8B9C-0D1E2F3A4B5C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
