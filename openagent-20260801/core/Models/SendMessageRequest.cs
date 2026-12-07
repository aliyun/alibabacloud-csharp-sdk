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
        /// <para>The MESSAGE commands. A skill command must include <c>payload.skillId</c>. A compact command must be sent separately without a body or attachments.</para>
        /// </summary>
        [NameInMap("commands")]
        [Validation(Required=false)]
        public List<SendMessageRequestCommands> Commands { get; set; }
        public class SendMessageRequestCommands : TeaModel {
            /// <summary>
            /// <para>The parameter object corresponding to the command type. A skill command must specify the skill to be executed by using <c>skillId</c>. The <c>name</c> parameter is optional and only saves a snapshot of the display name. It is not involved in execution or authorization judgment. A compact command omits this object.</para>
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
        /// <para>The optional fixed model ID.</para>
        /// <para><b>Model determination logic when sending a new message</b></para>
        /// <para>When sending a new message (<c>MESSAGE</c>, the default method), SendMessage determines the model to use in the following order:</para>
        /// <ol>
        /// <item><description><b><c>modelId</c> is specified</b>. The specified fixed model is used. You can call <c>ListAvailableModels</c> to query available models. If you use your own API key, the key must have the selected model enabled.</description></item>
        /// <item><description><b><c>modelId</c> is omitted, and the current session has a saved model</b>. The model saved in the session is used. If the model is taken offline, the call fails. You can explicitly specify another available <c>modelId</c>.</description></item>
        /// <item><description><b><c>modelId</c> is omitted, no model is selected for the session, and the default model of the account is a specific model</b>. The fixed model is used. If the model is taken offline, the call fails. You can change the default model of the account or explicitly specify an available <c>modelId</c>.</description></item>
        /// <item><description><b><c>modelId</c> is omitted, no model is selected for the session, and the default model of the account is Auto or not set</b>. The model currently recommended by the system is used. If the recommended model is upgraded and your own API key used for this call does not have the new model enabled, the call fails.</description></item>
        /// </ol>
        /// <para><b>Compatibility note</b>. To maintain compatibility with existing integrations, <c>modelId</c> remains optional. To determine the model used for the current message, you can explicitly specify <c>modelId</c>. To specify a fixed default model for a session that does not have a selected model, you can set the default model of the account to a specific model.</para>
        /// <para><b>Resume and reconnect</b></para>
        /// <list type="bullet">
        /// <item><description><b>Resume a run (<c>RESUME</c>)</b>. If <c>modelId</c> is specified, the run is resumed by using the specified model. If <c>modelId</c> is omitted, the model of the original run is used first.</description></item>
        /// <item><description><b>Reconnect to a run (<c>RECONNECT</c>)</b>. After a successful reconnection, the specified model is saved to the session for subsequent messages. The original run continues to use the original model. If <c>modelId</c> is omitted, the event stream of the original run is resumed, and the current settings of the session are retained.</description></item>
        /// </list>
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
        /// <para>The list of interrupt replies. This parameter is required when <c>type</c> is set to <c>RESUME</c>. You must reply to all pending interrupts at once. Each <c>interruptId</c> can appear only once.</para>
        /// </summary>
        [NameInMap("resume")]
        [Validation(Required=false)]
        public List<SendMessageRequestResume> Resume { get; set; }
        public class SendMessageRequestResume : TeaModel {
            /// <summary>
            /// <para>The ID of the interrupt to be replied to. Obtain this value from <c>data.outcome.interrupts[].id</c> in the SSE <c>RUN_FINISHED</c> event or the <c>GetRun</c> response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>interrupt_example_001</para>
            /// </summary>
            [NameInMap("interruptId")]
            [Validation(Required=false)]
            public string InterruptId { get; set; }

            /// <summary>
            /// <para>The interrupt handling result. This parameter is required when <c>status</c> is set to <c>resolved</c> and must conform to the <c>responseSchema</c> of the corresponding interrupt. This parameter is not passed when <c>status</c> is set to <c>cancelled</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
            /// </summary>
            [NameInMap("payload")]
            [Validation(Required=false)]
            public object Payload { get; set; }

            /// <summary>
            /// <para>The reply method for the current interrupt. A value of <c>resolved</c> indicates that the answer, confirmation, or tool result required by the interrupt is submitted, and the <c>payload</c> parameter must be specified. A value of <c>cancelled</c> indicates that the interrupt is canceled, and the <c>payload</c> parameter is not passed.</para>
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
        /// <para>The request type. Valid values: <c>MESSAGE</c> (sends a message), <c>RESUME</c> (resumes a run), and <c>RECONNECT</c> (reconnects to a run). Default value: <c>MESSAGE</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MESSAGE</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
