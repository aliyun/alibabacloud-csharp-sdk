// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class StartRtcRobotInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The RTC access token, which you must generate by using the RTC AppKey.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>abc***123</para>
        /// </summary>
        [NameInMap("AuthToken")]
        [Validation(Required=false)]
        public string AuthToken { get; set; }

        /// <summary>
        /// <para>The RTC channel ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testId</para>
        /// </summary>
        [NameInMap("ChannelId")]
        [Validation(Required=false)]
        public string ChannelId { get; set; }

        /// <summary>
        /// <para>The advanced call configurations. If specified, these configurations override the default configurations set when the AI agent was created. Otherwise, the default configurations are used.</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public StartRtcRobotInstanceRequestConfig Config { get; set; }
        public class StartRtcRobotInstanceRequestConfig : TeaModel {
            /// <summary>
            /// <para>The maximum silence threshold at the end of an Automatic Speech Recognition (ASR) sentence, in milliseconds. When the user stops speaking and the silence duration reaches this threshold, the speech recognition service determines that the current sentence has ended. A smaller value enables faster responses, while a larger value helps preserve pauses within a sentence. This is not the timeout for hanging up due to user unresponsiveness. The default value for standard engines is <c>400</c>. The actual behavior may vary based on the specific ASR model and sentence segmentation strategy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400</para>
            /// </summary>
            [NameInMap("AsrMaxSilence")]
            [Validation(Required=false)]
            public int? AsrMaxSilence { get; set; }

            /// <summary>
            /// <para>Specifies whether voice interruption is allowed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableVoiceInterrupt")]
            [Validation(Required=false)]
            public bool? EnableVoiceInterrupt { get; set; }

            /// <summary>
            /// <para>The greeting message, which is the first sentence the AI agent proactively speaks after the user joins the call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hello, how can I help you?</para>
            /// </summary>
            [NameInMap("Greeting")]
            [Validation(Required=false)]
            public string Greeting { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable voiceprint recognition and primary speaker identification to help distinguish the primary speaker from other speakers and reduce interference from non-primary speakers. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled.</description></item>
            /// <item><description>false: Disabled.
            /// Default value: false. The effectiveness depends on the voiceprint registration status and the recognition results of the engine. This parameter does not act as an authentication switch.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("UseVoiceprint")]
            [Validation(Required=false)]
            public bool? UseVoiceprint { get; set; }

            /// <summary>
            /// <para>The tolerance duration after a remote user leaves the call, in seconds. If the user does not reconnect within this duration, the agent instance automatically stops. This parameter can be used to tolerate brief disconnections. The default value for standard engines is <c>5</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("UserOfflineTimeout")]
            [Validation(Required=false)]
            public int? UserOfflineTimeout { get; set; }

            /// <summary>
            /// <para>The timeout duration for waiting for the remote user to be ready after the agent successfully joins the call, in seconds. If the user does not become ready within this duration, the instance automatically stops. The default value for standard engines is <c>60</c>. This applies only to the initial wait for the user to be ready and does not represent the maximum duration of the entire call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("UserOnlineTimeout")]
            [Validation(Required=false)]
            public int? UserOnlineTimeout { get; set; }

            /// <summary>
            /// <para>The voice ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zhixiaoxia</para>
            /// </summary>
            [NameInMap("VoiceId")]
            [Validation(Required=false)]
            public string VoiceId { get; set; }

            /// <summary>
            /// <para>The voiceprint profile identifier, used to locate voiceprint storage within the same account and support subsequent read or update operations. This parameter is typically used with <c>UseVoiceprint=true</c>. It is not a text-to-speech (TTS) voice ID or voiceprint vector content. There is no fixed default ID. Use a stable business identifier that does not contain sensitive plaintext information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vp-user-001</para>
            /// </summary>
            [NameInMap("VoiceprintId")]
            [Validation(Required=false)]
            public string VoiceprintId { get; set; }

            /// <summary>
            /// <para>The audio volume parameter for the audio published by the agent to the RTC channel. This parameter adjusts the volume of the agent&quot;s voice heard by remote users. It does not control the microphone capture volume or the device system volume. The default value for the RTC transmission node is <c>100</c>, but the actual value depends on the workflow configuration. Use <c>100</c> as the recommended example value. Do not interpret <c>0</c> as the default value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Volume")]
            [Validation(Required=false)]
            public long? Volume { get; set; }

        }

        /// <summary>
        /// <para>The AI agent ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca28b08ad3464ebcb42e5c0f7c6d2e89</para>
        /// </summary>
        [NameInMap("RobotId")]
        [Validation(Required=false)]
        public string RobotId { get; set; }

        /// <summary>
        /// <para>The custom user information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

        /// <summary>
        /// <para>The ID of the AI agent in the channel.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-robot</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

    }

}
