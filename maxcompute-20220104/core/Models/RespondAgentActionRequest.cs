// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class RespondAgentActionRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the action to respond to. This value is obtained from the action_id field of the action event in the ChatSse event stream.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exec:01J5ZKQ8M7N2P4R6T8V0W2X4Y6</para>
        /// </summary>
        [NameInMap("actionId")]
        [Validation(Required=false)]
        public string ActionId { get; set; }

        /// <summary>
        /// <para>The action type. Valid values: exec (command execution approval), plugin (plugin operation approval), and question (clarification question). If this parameter is not specified, the type is inferred from the prefix of the actionId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>exec</para>
        /// </summary>
        [NameInMap("actionKind")]
        [Validation(Required=false)]
        public string ActionKind { get; set; }

        /// <summary>
        /// <para>The agent type. Valid values: MaxAgent (default, MaxCompute intelligent assistant) and DataAgent (data analytics agent).</para>
        /// 
        /// <b>Example:</b>
        /// <para>DataAgent</para>
        /// </summary>
        [NameInMap("agentType")]
        [Validation(Required=false)]
        public string AgentType { get; set; }

        /// <summary>
        /// <para>The conversation ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789012****#cn-shanghai#1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
        /// </summary>
        [NameInMap("conversationId")]
        [Validation(Required=false)]
        public string ConversationId { get; set; }

        /// <summary>
        /// <para>The approval decision. This parameter is required for approval actions. Valid values: allow-once (allows the action this time) and deny (rejects the action). The value allow-always is not accepted. This field is ignored for question actions. Use optionIds and freeText to answer questions instead.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>allow-once</para>
        /// </summary>
        [NameInMap("decision")]
        [Validation(Required=false)]
        public string Decision { get; set; }

        /// <summary>
        /// <para>The free-text answer for question actions. The maximum length is 2,048 characters. This parameter is accepted only when the question allows free-text answers.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Analyze the data for the last 30 days</para>
        /// </summary>
        [NameInMap("freeText")]
        [Validation(Required=false)]
        public string FreeText { get; set; }

        /// <summary>
        /// <para>The list of option IDs for question actions. A maximum of six options are allowed. For single-choice questions, a maximum of one option is allowed. You can specify zero options, but you must provide a non-empty freeText value in this case.</para>
        /// </summary>
        [NameInMap("optionIds")]
        [Validation(Required=false)]
        public List<string> OptionIds { get; set; }

        /// <summary>
        /// <para>A reserved field. The server does not consume this field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Supplementary description</para>
        /// </summary>
        [NameInMap("responseText")]
        [Validation(Required=false)]
        public string ResponseText { get; set; }

    }

}
