// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VoiceNavigator20180612.Models
{
    public class AssociateChatbotInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the chatbot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>chatbot-720edd02b66a</para>
        /// </summary>
        [NameInMap("ChatbotInstanceId")]
        [Validation(Required=false)]
        public string ChatbotInstanceId { get; set; }

        /// <summary>
        /// <para>The name of the chatbot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Customer service chatbot</para>
        /// </summary>
        [NameInMap("ChatbotName")]
        [Validation(Required=false)]
        public string ChatbotName { get; set; }

        /// <summary>
        /// <para>The navigation instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>af81a389-91f0-4157-8d82-720edd02b66a</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The natural language understanding (NLU) service parameters, represented as a JSON object string. The specific content varies based on the service type used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;isCCCAgent&quot;:false,&quot;agentId&quot;:&quot;2983269&quot;,&quot;agentKey&quot;:&quot;02c067813310259ba3e143c5c41a3d58&quot;,&quot;agentLlm&quot;:&quot;true&quot;}</para>
        /// </summary>
        [NameInMap("NluServiceParamsJson")]
        [Validation(Required=false)]
        public string NluServiceParamsJson { get; set; }

        /// <summary>
        /// <para>The natural language understanding (NLU) service type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CCC_AUTHORIZED</para>
        /// </summary>
        [NameInMap("NluServiceType")]
        [Validation(Required=false)]
        public string NluServiceType { get; set; }

        /// <summary>
        /// <para>The integration source of the associated instance. Set the value to CCC when integrating with Cloud Call Center.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CCC</para>
        /// </summary>
        [NameInMap("UnionSource")]
        [Validation(Required=false)]
        public string UnionSource { get; set; }

    }

}
