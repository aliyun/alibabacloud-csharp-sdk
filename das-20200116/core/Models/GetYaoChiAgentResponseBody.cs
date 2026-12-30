// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class GetYaoChiAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The structured content of the activity card. The format is determined by ActivityType.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;questions&quot;:[&quot;How do I view slow SQL statements?&quot;]}</para>
        /// </summary>
        [NameInMap("ActivityContent")]
        [Validation(Required=false)]
        public object ActivityContent { get; set; }

        /// <summary>
        /// <para>The type identifier of the activity card.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yaochi.suggested_questions.v1</para>
        /// </summary>
        [NameInMap("ActivityType")]
        [Validation(Required=false)]
        public string ActivityType { get; set; }

        /// <summary>
        /// <para>The error code in the error event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RUN_CONFLICT</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>I see you have several PolarDB instances, and I will</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The incremental content of the current event. For text events, this is the appended text. For status events, this can be a patch array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Query completed</para>
        /// </summary>
        [NameInMap("Delta")]
        [Validation(Required=false)]
        public object Delta { get; set; }

        /// <summary>
        /// <para>The description of the subtask.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Query the running status of the instance</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The encrypted value associated with the specified message or tool invoke.</para>
        /// 
        /// <b>Example:</b>
        /// <para>encrypted-example</para>
        /// </summary>
        [NameInMap("EncryptedValue")]
        [Validation(Required=false)]
        public string EncryptedValue { get; set; }

        /// <summary>
        /// <para>The message ID or tool invoke ID associated with the encrypted value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-1</para>
        /// </summary>
        [NameInMap("EntityId")]
        [Validation(Required=false)]
        public string EntityId { get; set; }

        /// <summary>
        /// <para>The event data in the raw event wrapper.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;status&quot;:&quot;completed&quot;}</para>
        /// </summary>
        [NameInMap("Event")]
        [Validation(Required=false)]
        public object Event { get; set; }

        /// <summary>
        /// <para>The tool invoke list.</para>
        /// </summary>
        [NameInMap("FunctionCall")]
        [Validation(Required=false)]
        public List<GetYaoChiAgentResponseBodyFunctionCall> FunctionCall { get; set; }
        public class GetYaoChiAgentResponseBodyFunctionCall : TeaModel {
            /// <summary>
            /// <para>The arguments of the called tool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;arg&quot;: &quot;xxx&quot;}</para>
            /// </summary>
            [NameInMap("Arguments")]
            [Validation(Required=false)]
            public string Arguments { get; set; }

            /// <summary>
            /// <para>The tool ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The name of the called tool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sqlReview</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The tool invoke status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The input information carried by the run start event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;messages&quot;:[{&quot;id&quot;:&quot;u1&quot;,&quot;role&quot;:&quot;user&quot;,&quot;content&quot;:&quot;Hello&quot;}]}</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public object Input { get; set; }

        /// <summary>
        /// <para>The description of the error event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The session is temporarily unavailable</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the message associated with the current event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-1</para>
        /// </summary>
        [NameInMap("MessageId")]
        [Validation(Required=false)]
        public string MessageId { get; set; }

        /// <summary>
        /// <para>The array of messages in the message snapshot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;:&quot;u1&quot;,&quot;role&quot;:&quot;user&quot;,&quot;content&quot;:&quot;Hello&quot;}]</para>
        /// </summary>
        [NameInMap("Messages")]
        [Validation(Required=false)]
        public object Messages { get; set; }

        /// <summary>
        /// <para>The name of the custom event or subtask.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance_check</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The end status and related information of the current run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;success&quot;}</para>
        /// </summary>
        [NameInMap("Outcome")]
        [Validation(Required=false)]
        public object Outcome { get; set; }

        /// <summary>
        /// <para>The parent ID. This field exists only when the message is generated by a sub-agent, and its value is the sub-agent ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("ParentId")]
        [Validation(Required=false)]
        public string ParentId { get; set; }

        /// <summary>
        /// <para>The ID of the parent message that initiated the current tool invoke or subtask.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-1</para>
        /// </summary>
        [NameInMap("ParentMessageId")]
        [Validation(Required=false)]
        public string ParentMessageId { get; set; }

        /// <summary>
        /// <para>The ID of the parent run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-446655440001</para>
        /// </summary>
        [NameInMap("ParentRunId")]
        [Validation(Required=false)]
        public string ParentRunId { get; set; }

        /// <summary>
        /// <para>The run ID of the parent sub-agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub-1</para>
        /// </summary>
        [NameInMap("ParentSubagentRunId")]
        [Validation(Required=false)]
        public string ParentSubagentRunId { get; set; }

        /// <summary>
        /// <para>The tool invoke ID that initiated the current subtask.</para>
        /// 
        /// <b>Example:</b>
        /// <para>call-1</para>
        /// </summary>
        [NameInMap("ParentToolCallId")]
        [Validation(Required=false)]
        public string ParentToolCallId { get; set; }

        /// <summary>
        /// <para>The array of JSON Patch operations that sequentially update the content of the activity card.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;op&quot;:&quot;replace&quot;,&quot;path&quot;:&quot;/questions/0&quot;,&quot;value&quot;:&quot;How do I view bills?&quot;}]</para>
        /// </summary>
        [NameInMap("Patch")]
        [Validation(Required=false)]
        public object Patch { get; set; }

        /// <summary>
        /// <para>The cloud service type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>polardb</para>
        /// </summary>
        [NameInMap("Product")]
        [Validation(Required=false)]
        public string Product { get; set; }

        /// <summary>
        /// <para>The query ID. This value is the same as the QueryId request parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("QueryId")]
        [Validation(Required=false)]
        public string QueryId { get; set; }

        /// <summary>
        /// <para>The supplementary information attached to the event, which may include the tool execution status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;toolState&quot;:&quot;success&quot;}</para>
        /// </summary>
        [NameInMap("RawEvent")]
        [Validation(Required=false)]
        public object RawEvent { get; set; }

        /// <summary>
        /// <para>The model reasoning content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The user wants to know if there are any abnormalities, so I should first</para>
        /// </summary>
        [NameInMap("ReasoningContent")]
        [Validation(Required=false)]
        public string ReasoningContent { get; set; }

        /// <summary>
        /// <para>Specifies whether to replace the existing activity content with a new snapshot. A value of true indicates that the content is replaced.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Replace")]
        [Validation(Required=false)]
        public bool? Replace { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7172BECE-588A-5961-8126-C216E16B****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The result data carried by the run or subtask end event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;status&quot;:&quot;completed&quot;}</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public object Result { get; set; }

        /// <summary>
        /// <para>The sender role of the current message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>assistant</para>
        /// </summary>
        [NameInMap("Role")]
        [Validation(Required=false)]
        public string Role { get; set; }

        /// <summary>
        /// <para>The run ID of the current conversation turn, which corresponds to the QueryId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-446655440002</para>
        /// </summary>
        [NameInMap("RunId")]
        [Validation(Required=false)]
        public string RunId { get; set; }

        /// <summary>
        /// <para>The sequence number of the event within the current turn. This number is used for sorting and resuming interrupted connections.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("Sequence")]
        [Validation(Required=false)]
        public long? Sequence { get; set; }

        /// <summary>
        /// <para>The session ID. This value is the same as the SessionId request parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>The complete snapshot of the current state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;status&quot;:&quot;running&quot;}</para>
        /// </summary>
        [NameInMap("Snapshot")]
        [Validation(Required=false)]
        public object Snapshot { get; set; }

        /// <summary>
        /// <para>The source of the raw event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yaochi</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The name of the current execution step.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Query instance</para>
        /// </summary>
        [NameInMap("StepName")]
        [Validation(Required=false)]
        public string StepName { get; set; }

        /// <summary>
        /// <para>The list of sub-agent call information.</para>
        /// </summary>
        [NameInMap("SubAgentCall")]
        [Validation(Required=false)]
        public List<GetYaoChiAgentResponseBodySubAgentCall> SubAgentCall { get; set; }
        public class GetYaoChiAgentResponseBodySubAgentCall : TeaModel {
            /// <summary>
            /// <para>The status of the sub-agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>running</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The sub-agent ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345</para>
            /// </summary>
            [NameInMap("SubAgentId")]
            [Validation(Required=false)]
            public string SubAgentId { get; set; }

            /// <summary>
            /// <para>The name of the sub-agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>XX Agent</para>
            /// </summary>
            [NameInMap("SubAgentName")]
            [Validation(Required=false)]
            public string SubAgentName { get; set; }

        }

        /// <summary>
        /// <para>The run ID of the current sub-agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sub-2</para>
        /// </summary>
        [NameInMap("SubagentRunId")]
        [Validation(Required=false)]
        public string SubagentRunId { get; set; }

        /// <summary>
        /// <para>The entity type associated with the encrypted value, which can be message or tool-call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>message</para>
        /// </summary>
        [NameInMap("Subtype")]
        [Validation(Required=false)]
        public string Subtype { get; set; }

        /// <summary>
        /// <para>The conversation thread ID, which corresponds to the SessionId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>550e8400-e29b-41d4-a716-446655440000</para>
        /// </summary>
        [NameInMap("ThreadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

        /// <summary>
        /// <para>The timestamp when the event was generated, in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1797823438000</para>
        /// </summary>
        [NameInMap("Timestamp")]
        [Validation(Required=false)]
        public long? Timestamp { get; set; }

        /// <summary>
        /// <para>The display title associated with the event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Instance query</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The tool invoke ID, which is used to associate events from the same invoke.</para>
        /// 
        /// <b>Example:</b>
        /// <para>call-1</para>
        /// </summary>
        [NameInMap("ToolCallId")]
        [Validation(Required=false)]
        public string ToolCallId { get; set; }

        /// <summary>
        /// <para>The name of the called tool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>search_skills</para>
        /// </summary>
        [NameInMap("ToolCallName")]
        [Validation(Required=false)]
        public string ToolCallName { get; set; }

        /// <summary>
        /// <para>The AG-UI event type. This type is used to determine which fields are included in the current event.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TEXT_MESSAGE_CONTENT</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The card tool invoke list.</para>
        /// </summary>
        [NameInMap("UiFunctionCall")]
        [Validation(Required=false)]
        public List<GetYaoChiAgentResponseBodyUiFunctionCall> UiFunctionCall { get; set; }
        public class GetYaoChiAgentResponseBodyUiFunctionCall : TeaModel {
            /// <summary>
            /// <para>The arguments for the card tool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;arg&quot;: &quot;xxx&quot;}</para>
            /// </summary>
            [NameInMap("ArgsText")]
            [Validation(Required=false)]
            public string ArgsText { get; set; }

            /// <summary>
            /// <para>The name of the card tool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>card</para>
            /// </summary>
            [NameInMap("ToolName")]
            [Validation(Required=false)]
            public string ToolName { get; set; }

        }

        /// <summary>
        /// <para>The model usage information for the current run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;model&quot;:&quot;example&quot;,&quot;inputTokens&quot;:12,&quot;outputTokens&quot;:8}]</para>
        /// </summary>
        [NameInMap("Usage")]
        [Validation(Required=false)]
        public object Usage { get; set; }

        /// <summary>
        /// <para>The data carried by the custom event. The format is determined by the event name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;status&quot;:&quot;running&quot;}</para>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public object Value { get; set; }

    }

}
