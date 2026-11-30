// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SetNotifyConfigRequest : TeaModel {
        /// <summary>
        /// <para>The agent ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39f8e0bc005e4f309379701645f4****</para>
        /// </summary>
        [NameInMap("AIAgentId")]
        [Validation(Required=false)]
        public string AIAgentId { get; set; }

        /// <summary>
        /// <para>Required when custom OSS recording is enabled. The Object Storage Service (OSS) output directory prefix for sentence-level audio recording, in the format of <c>oss://&lt;bucket&gt;/&lt;prefix&gt;/</c>. The service automatically generates the recording directory and WAV file names under this prefix. This is not the path to a specific final WAV file, nor is it an HTTPS download URL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/ai-agent-recordings/</para>
        /// </summary>
        [NameInMap("AudioOssPath")]
        [Validation(Required=false)]
        public string AudioOssPath { get; set; }

        /// <summary>
        /// <para>The URL for receiving callback notifications. By default, this parameter is not specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://customer.com/callback">http://customer.com/callback</a></para>
        /// </summary>
        [NameInMap("CallbackUrl")]
        [Validation(Required=false)]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable user OSS output for sentence-level audio recording. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.
        /// When this feature is enabled, you must also enable notifications, configure a callback URL, specify a valid OSS directory, and subscribe to the corresponding recording events.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableAudioRecording")]
        [Validation(Required=false)]
        public bool? EnableAudioRecording { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable or disable event callbacks.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableNotify")]
        [Validation(Required=false)]
        public bool? EnableNotify { get; set; }

        /// <summary>
        /// <para>The event types. If you do not specify this parameter, all event types are selected. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>agent_start: The agent is ready.</description></item>
        /// <item><description>agent_stop: The agent is stopped.</description></item>
        /// <item><description>error: A task error occurs.</description></item>
        /// <item><description>session_start: The session is ready.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>agent_start,agent_stop,error</para>
        /// </summary>
        [NameInMap("EventTypes")]
        [Validation(Required=false)]
        public string EventTypes { get; set; }

        /// <summary>
        /// <para>The authentication token for callbacks. This token is included in the Authorization header of the callback request. By default, this parameter is not specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhcHBpZCI6ICIxMjM0MTIzNxxxxx</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

    }

}
