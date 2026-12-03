// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CancelAgentChatRequest : TeaModel {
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
        /// <para>The ID of the conversation to stop.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456789012****#cn-shanghai#1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
        /// </summary>
        [NameInMap("conversationId")]
        [Validation(Required=false)]
        public string ConversationId { get; set; }

        /// <summary>
        /// <para>The ID of the turn to cancel, which can be up to 128 characters in length. If you specify this parameter, only the run corresponding to this turn is canceled. This prevents accidental cancellation of newly initiated turns in the same conversation. If you do not specify this parameter, the current active run is canceled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9f8e7d6c5b4a39281706f5e4d3c2b1a0</para>
        /// </summary>
        [NameInMap("expectedTurnId")]
        [Validation(Required=false)]
        public string ExpectedTurnId { get; set; }

    }

}
