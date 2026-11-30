// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SendAIAgentSpeechRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether this proactive broadcast can interrupt the current voice playback. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableInterrupt")]
        [Validation(Required=false)]
        public bool? EnableInterrupt { get; set; }

        /// <summary>
        /// <para>The instance ID of the agent.</para>
        /// <remarks>
        /// <para>InstanceId is the unique ID returned after an agent instance is successfully started. For the operations used to start an agent instance, see <a href="https://help.aliyun.com/document_detail/2846201.html">StartAIAgentInstance</a> and <a href="https://help.aliyun.com/document_detail/2846209.html">GenerateAIAgentCall</a>.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39f8e0bc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The text content to be broadcast. Different input types are supported based on the Type parameter. The length cannot exceed 1,024 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hello, welcome to use our service</para>
        /// </summary>
        [NameInMap("Text")]
        [Validation(Required=false)]
        public string Text { get; set; }

        /// <summary>
        /// <para>The input type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Text: text input.</para>
        /// </description></item>
        /// <item><description><para>AudioUrl: audio URL input.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: Text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Text</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
