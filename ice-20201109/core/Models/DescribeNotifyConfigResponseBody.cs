// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class DescribeNotifyConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The OSS output directory prefix for sentence-level audio recording, in the format of <c>oss://&lt;bucket&gt;/&lt;prefix&gt;/</c>. This field is required when custom OSS recording is enabled. The service automatically generates the recording directory and WAV file names under this prefix. This is not the path to a specific final WAV file, nor is it an HTTPS download URL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/ai-agent-recordings/</para>
        /// </summary>
        [NameInMap("AudioOssPath")]
        [Validation(Required=false)]
        public string AudioOssPath { get; set; }

        /// <summary>
        /// <para>The URL used to receive callback notifications.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://customer.com/callback">http://customer.com/callback</a></para>
        /// </summary>
        [NameInMap("CallbackUrl")]
        [Validation(Required=false)]
        public string CallbackUrl { get; set; }

        /// <summary>
        /// <para>Indicates whether to enable the user OSS output for sentence-level audio recording. Valid values:</para>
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
        /// <para>Indicates whether notifications are enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableNotify")]
        [Validation(Required=false)]
        public bool? EnableNotify { get; set; }

        /// <summary>
        /// <para>The event types. If not specified, all event types are selected. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>agent_start: The agent is ready.</description></item>
        /// <item><description>agent_stop: The agent is stopped.</description></item>
        /// <item><description>error: A task error occurred.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>agent_start,agent_stop,error</para>
        /// </summary>
        [NameInMap("EventTypes")]
        [Validation(Required=false)]
        public string EventTypes { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B117AF5-2A16-412C-B127-FA6175ED1AD0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The authentication token for callbacks. This token is included in the Authorization header of the callback request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhcHBpZCI6ICIxMjM0MTIzNxxxxx</para>
        /// </summary>
        [NameInMap("Token")]
        [Validation(Required=false)]
        public string Token { get; set; }

    }

}
