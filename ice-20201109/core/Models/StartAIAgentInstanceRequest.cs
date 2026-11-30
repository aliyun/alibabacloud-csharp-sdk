// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class StartAIAgentInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the agent configured in the <a href="https://ims.console.aliyun.com/ai/robot/list">IMS console</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39f8e0bc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("AIAgentId")]
        [Validation(Required=false)]
        public string AIAgentId { get; set; }

        /// <summary>
        /// <para>The agent template configuration. The specified configuration is merged with and updates the agent template configuration in the console. If this parameter is not specified, the default configurations of the agent in the console are used.</para>
        /// <remarks>
        /// <para>Compatible with TemplateConfig rules: Fields in AgentConfig take precedence. If TemplateConfig contains fields that are not specified in AgentConfig, the fields in TemplateConfig are used. Use AgentConfig instead of TemplateConfig.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("AgentConfig")]
        [Validation(Required=false)]
        public AIAgentConfig AgentConfig { get; set; }

        /// <summary>
        /// <para>The configuration for synchronizing chat records.</para>
        /// </summary>
        [NameInMap("ChatSyncConfig")]
        [Validation(Required=false)]
        public StartAIAgentInstanceRequestChatSyncConfig ChatSyncConfig { get; set; }
        public class StartAIAgentInstanceRequestChatSyncConfig : TeaModel {
            /// <summary>
            /// <para>The ID of the IM agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>**<b><b>005e4f309379701645f4</b></b></para>
            /// </summary>
            [NameInMap("IMAIAgentId")]
            [Validation(Required=false)]
            public string IMAIAgentId { get; set; }

            /// <summary>
            /// <para>The ID of the receiving user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4167626d312034b2b1c3b7f2f3e41884</para>
            /// </summary>
            [NameInMap("ReceiverId")]
            [Validation(Required=false)]
            public string ReceiverId { get; set; }

        }

        /// <summary>
        /// <para>The runtime configuration required for the agent.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RuntimeConfig")]
        [Validation(Required=false)]
        public AIAgentRuntimeConfig RuntimeConfig { get; set; }

        /// <summary>
        /// <para>The unique identifier of the conversation. No default value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f213fbc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The agent template configuration. The specified configuration is merged with and updates the agent template configuration in the console. If this parameter is not specified, the default configurations of the agent in the console are used.</para>
        /// <remarks>
        /// <para><b>[Deprecated]</b> The agent template configuration. For more information, see the AgentConfig parameter.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("TemplateConfig")]
        [Validation(Required=false)]
        [Obsolete]
        public AIAgentTemplateConfig TemplateConfig { get; set; }

        /// <summary>
        /// <para>The user-defined information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Email&quot;:&quot;<a href="mailto:johndoe@example.com">johndoe@example.com</a>&quot;,&quot;Preferences&quot;:{&quot;Language&quot;:&quot;en&quot;}}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
