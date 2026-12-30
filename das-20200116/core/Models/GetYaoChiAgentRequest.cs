// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DAS20200116.Models
{
    public class GetYaoChiAgentRequest : TeaModel {
        /// <summary>
        /// <para>Optional. The additional information in JSON string format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("ExtraInfo")]
        [Validation(Required=false)]
        public string ExtraInfo { get; set; }

        /// <summary>
        /// <para>Optional. Required for multimodal interaction. The resource paths for multimodal resources, such as OSS paths. Separate multiple paths with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;yaochi-agent/112xxxxx/2026-06-06/9273yyyyy/iwzzzzz.png&quot;]</para>
        /// </summary>
        [NameInMap("ImageKeys")]
        [Validation(Required=false)]
        public string ImageKeys { get; set; }

        /// <summary>
        /// <para>The sequence number of the last event received by the client during a reconnection. The value must be a non-negative integer. You must include the original SessionId and QueryId, and keep the original request content unchanged.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("LastEventId")]
        [Validation(Required=false)]
        public long? LastEventId { get; set; }

        /// <summary>
        /// <para>The JSON string of the AG-UI message array. Each message contains an id and a role, and the array must contain at least one valid user message. This parameter is used only when Protocol is set to agui and is mutually exclusive with Query and Resume.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;:&quot;u1&quot;,&quot;role&quot;:&quot;user&quot;,&quot;content&quot;:&quot;Hello&quot;}]</para>
        /// </summary>
        [NameInMap("Messages")]
        [Validation(Required=false)]
        public string Messages { get; set; }

        /// <summary>
        /// <para>The conversation protocol. If omitted, the original protocol is used. To use AG-UI, set this parameter to agui for every request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agui</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The natural language description of the query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Are there any issues or abnormalities with my instance rm-xxx?</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

        /// <summary>
        /// <para>The JSON string of the AG-UI array for resuming an interaction. Pass the original SessionId, use the interruptId returned by the interrupt event, and specify the payload based on the interaction type. This parameter is mutually exclusive with Query and Messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;interruptId&quot;:&quot;confirmation&quot;,&quot;status&quot;:&quot;resolved&quot;,&quot;payload&quot;:{&quot;approved&quot;:true}}]</para>
        /// </summary>
        [NameInMap("Resume")]
        [Validation(Required=false)]
        public string Resume { get; set; }

        /// <summary>
        /// <para>Optional. The session ID in UUID format. If this parameter is not specified, a new session is created. To maintain context in a conversation, use the same session ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("SessionId")]
        [Validation(Required=false)]
        public string SessionId { get; set; }

        /// <summary>
        /// <para>Optional. The source cloud service. Specifies the cloud service to which the query belongs. Default value: yaochi.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yaochi</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
