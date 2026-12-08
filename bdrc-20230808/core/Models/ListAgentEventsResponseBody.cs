// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class ListAgentEventsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListAgentEventsResponseBodyData Data { get; set; }
        public class ListAgentEventsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The response content.</para>
            /// </summary>
            [NameInMap("Content")]
            [Validation(Required=false)]
            public List<ListAgentEventsResponseBodyDataContent> Content { get; set; }
            public class ListAgentEventsResponseBodyDataContent : TeaModel {
                /// <summary>
                /// <para>The message content blocks.</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public List<AgentEventContent> Content { get; set; }

                /// <summary>
                /// <para>The file content type. This parameter is returned only for file-related events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>application/pdf</para>
                /// </summary>
                [NameInMap("ContentType")]
                [Validation(Required=false)]
                public string ContentType { get; set; }

                /// <summary>
                /// <para>The event ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>evt_00***2gh8</para>
                /// </summary>
                [NameInMap("EventId")]
                [Validation(Required=false)]
                public string EventId { get; set; }

                /// <summary>
                /// <para>The file ID. This parameter is returned only for file-related events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>file_01***0565</para>
                /// </summary>
                [NameInMap("FileId")]
                [Validation(Required=false)]
                public string FileId { get; set; }

                /// <summary>
                /// <para>The tool calling parameters in JSON string format. This parameter is returned only for tool calling events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;command&quot;:&quot;aliyun hbr DescribeRegions&quot;}</para>
                /// </summary>
                [NameInMap("Input")]
                [Validation(Required=false)]
                public string Input { get; set; }

                /// <summary>
                /// <para>Indicates whether the tool execution failed. This parameter is returned only for tool result events.</para>
                /// </summary>
                [NameInMap("IsError")]
                [Validation(Required=false)]
                public bool? IsError { get; set; }

                /// <summary>
                /// <para>The MCP tool calling ID. This parameter is returned only for MCP tool calling events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>evt_01***d914</para>
                /// </summary>
                [NameInMap("McpToolUseId")]
                [Validation(Required=false)]
                public string McpToolUseId { get; set; }

                /// <summary>
                /// <para>The ID of the associated model_request_start event. This parameter is returned only for span.model_request_end events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>evt_01***d914</para>
                /// </summary>
                [NameInMap("ModelRequestStartId")]
                [Validation(Required=false)]
                public string ModelRequestStartId { get; set; }

                /// <summary>
                /// <para>The tool name. This parameter is returned only for tool calling events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Bash</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The original file name. This parameter is returned only for file-related events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>report.pdf</para>
                /// </summary>
                [NameInMap("OriginalFilename")]
                [Validation(Required=false)]
                public string OriginalFilename { get; set; }

                /// <summary>
                /// <para>The time when the event was processed. The value is a UNIX timestamp in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1764835200</para>
                /// </summary>
                [NameInMap("ProcessedTime")]
                [Validation(Required=false)]
                public long? ProcessedTime { get; set; }

                /// <summary>
                /// <para>The file size in bytes. This parameter is returned only for file-related events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public long? Size { get; set; }

                /// <summary>
                /// <para>The logical path of the skill. The format is skill name or skill name/document name, such as alibabacloud-hbr-assistant/ecs_file_backup_standard_edition. This parameter is returned only for events that read skill documents.</para>
                /// 
                /// <b>Example:</b>
                /// <para>alibabacloud-cloudbackup-skill/ecs_file_backup_standard_edition</para>
                /// </summary>
                [NameInMap("SkillPath")]
                [Validation(Required=false)]
                public string SkillPath { get; set; }

                /// <summary>
                /// <para>The stop reason object. Valid values of the type field: end_turn (normal end), requires_action (waiting for user input), max_tokens (maximum length reached), max_turns (maximum turns reached), cancelled (cancelled), error (execution error), retries_exhausted (retries exhausted), and budget_reached (budget limit reached).</para>
                /// </summary>
                [NameInMap("StopReason")]
                [Validation(Required=false)]
                public AgentEventStopReason StopReason { get; set; }

                /// <summary>
                /// <para>The tool calling ID. This parameter is returned only for tool calling events.</para>
                /// 
                /// <b>Example:</b>
                /// <para>evt_00***2gh8</para>
                /// </summary>
                [NameInMap("ToolUseId")]
                [Validation(Required=false)]
                public string ToolUseId { get; set; }

                /// <summary>
                /// <para>The event type. Valid values: user.message (user message), text (agent reply), tool_use (tool calling), tool_result (tool execution result), session.status_idle (session idle), and session.status_running (session running).</para>
                /// 
                /// <b>Example:</b>
                /// <para>user.message</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of results requested.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The pagination token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ZXZ0OmV2***MmdoOA</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>700683DE-***-7DF9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
