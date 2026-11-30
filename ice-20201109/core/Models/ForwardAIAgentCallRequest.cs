// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class ForwardAIAgentCallRequest : TeaModel {
        /// <summary>
        /// <para>The destination phone number to which the call is transferred.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13**********</para>
        /// </summary>
        [NameInMap("CalledNumber")]
        [Validation(Required=false)]
        public string CalledNumber { get; set; }

        /// <summary>
        /// <para>The caller phone number for the transferred call. This parameter is optional.</para>
        /// <notice>
        /// By default, CallerNumber is the phone number of the agent after the call is started: 1. For inbound lines, the agent number is the agent seat number. 2. For outbound lines, the agent number is the caller number.</notice>
        /// <warning>Alibaba Cloud lines do not support this parameter.</warning>
        /// 
        /// <b>Example:</b>
        /// <para>13**********</para>
        /// </summary>
        [NameInMap("CallerNumber")]
        [Validation(Required=false)]
        public string CallerNumber { get; set; }

        /// <summary>
        /// <para>The error prompt text to play when the transfer fails. Default value: empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>We’re sorry, we’re unable to transfer your call at the moment. Please try again later.</para>
        /// </summary>
        [NameInMap("ErrorPrompt")]
        [Validation(Required=false)]
        public string ErrorPrompt { get; set; }

        /// <summary>
        /// <para>The current call instance ID. This parameter is used only in inbound call transfer scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>call_instance_202******</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The prompt text to play before the transfer begins. If this parameter is left empty, the prompt is skipped and the ringtone is played directly. Default value: empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Please hold while I transfer your call.</para>
        /// </summary>
        [NameInMap("TransferPrompt")]
        [Validation(Required=false)]
        public string TransferPrompt { get; set; }

    }

}
