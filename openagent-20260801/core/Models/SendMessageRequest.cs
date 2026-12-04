// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class SendMessageRequest : TeaModel {
        /// <summary>
        /// <para>The list of attachments.</para>
        /// </summary>
        [NameInMap("attachments")]
        [Validation(Required=false)]
        public List<SendMessageRequestAttachments> Attachments { get; set; }
        public class SendMessageRequestAttachments : TeaModel {
            /// <summary>
            /// <para>The file name extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xlsx</para>
            /// </summary>
            [NameInMap("fileExtension")]
            [Validation(Required=false)]
            public string FileExtension { get; set; }

            /// <summary>
            /// <para>The ID of the file after it is uploaded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>att_12345678</para>
            /// </summary>
            [NameInMap("fileId")]
            [Validation(Required=false)]
            public string FileId { get; set; }

            /// <summary>
            /// <para>The original name of the file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>File.xlsx</para>
            /// </summary>
            [NameInMap("sourceName")]
            [Validation(Required=false)]
            public string SourceName { get; set; }

            /// <summary>
            /// <para>The workspace path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>source/att_12345678.xlsx</para>
            /// </summary>
            [NameInMap("workspacePath")]
            [Validation(Required=false)]
            public string WorkspacePath { get; set; }

        }

        /// <summary>
        /// <para>The MESSAGE commands. A skill command must include payload.skillId. A compact command must be sent separately without a body or attachments.</para>
        /// </summary>
        [NameInMap("commands")]
        [Validation(Required=false)]
        public List<SendMessageRequestCommands> Commands { get; set; }
        public class SendMessageRequestCommands : TeaModel {
            /// <summary>
            /// <para>The parameter object corresponding to the command type. A skill command must specify the skill to execute through skillId. The name parameter is optional and only saves a snapshot of the display name. It does not participate in execution or authorization checks. Omit this object for a compact command.</para>
            /// </summary>
            [NameInMap("payload")]
            [Validation(Required=false)]
            public SendMessageRequestCommandsPayload Payload { get; set; }
            public class SendMessageRequestCommandsPayload : TeaModel {
                /// <summary>
                /// <para>The skill name snapshot.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Intelligent analysis</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The skill ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>agentcore_example</para>
                /// </summary>
                [NameInMap("skillId")]
                [Validation(Required=false)]
                public string SkillId { get; set; }

            }

            /// <summary>
            /// <para>The command type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>skill</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The message text in MESSAGE mode. This parameter cannot be empty. The type parameter can be omitted in this mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Query the status of the sample resource without making changes</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The fixed model ID used for the message. If omitted when sending a new message, the session model is inherited. If omitted when resuming, the model of the original run is used first. The model specified during reconnection is used for subsequent messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen4-max</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>false</c>
        /// </summary>
        [NameInMap("modelId")]
        [Validation(Required=false)]
        public string ModelId { get; set; }

        /// <summary>
        /// <para>The list of interrupt replies. This parameter is required when type is RESUME. You must reply to all pending interrupts at once. Each interruptId can appear only once.</para>
        /// </summary>
        [NameInMap("resume")]
        [Validation(Required=false)]
        public List<SendMessageRequestResume> Resume { get; set; }
        public class SendMessageRequestResume : TeaModel {
            /// <summary>
            /// <para>The ID of the interrupt to be replied to. Obtain this value from data.outcome.interrupts[].id in the SSE RUN_FINISHED event or the GetRun response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>interrupt_example_001</para>
            /// </summary>
            [NameInMap("interruptId")]
            [Validation(Required=false)]
            public string InterruptId { get; set; }

            /// <summary>
            /// <para>The interrupt handling result. This parameter is required when status is resolved and must conform to the responseSchema of the corresponding interrupt. Do not pass this parameter when status is cancelled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
            /// </summary>
            [NameInMap("payload")]
            [Validation(Required=false)]
            public object Payload { get; set; }

            /// <summary>
            /// <para>The reply method for the interrupt. Valid values: resolved (submits the answer, confirmation, or tool result required by the interrupt, and must include payload) and cancelled (cancels the interrupt without passing payload).</para>
            /// 
            /// <b>Example:</b>
            /// <para>resolved</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The ID of the active run to resubscribe to. This parameter is required in RECONNECT mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>run_example_001</para>
        /// </summary>
        [NameInMap("runId")]
        [Validation(Required=false)]
        public string RunId { get; set; }

        /// <summary>
        /// <para>The request type. Valid values: MESSAGE (sends a message), RESUME (resumes a run), and RECONNECT (reconnects to a run). Default value: MESSAGE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MESSAGE</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
