// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class AIAgentTemplateConfig : TeaModel {
        /// <summary>
        /// <para>The 3D digital human parameters.</para>
        /// </summary>
        [NameInMap("AvatarChat3D")]
        [Validation(Required=false)]
        public AIAgentTemplateConfigAvatarChat3D AvatarChat3D { get; set; }
        public class AIAgentTemplateConfigAvatarChat3D : TeaModel {
            /// <summary>
            /// <para>The ASR hot word list. The hot word list supports a maximum of 128 words.</para>
            /// </summary>
            [NameInMap("AsrHotWords")]
            [Validation(Required=false)]
            public List<string> AsrHotWords { get; set; }

            /// <summary>
            /// <para>The ASR language ID.
            /// Valid values:</para>
            /// <list type="bullet">
            /// <item><description>zh_mandarin: Chinese.</description></item>
            /// <item><description>en: English.</description></item>
            /// <item><description>zh_en: Mixed Chinese and English.</description></item>
            /// <item><description>es: Spanish.</description></item>
            /// <item><description>jp: Japanese.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>zh_mandarin</para>
            /// </summary>
            [NameInMap("AsrLanguageId")]
            [Validation(Required=false)]
            public string AsrLanguageId { get; set; }

            /// <summary>
            /// <para>The speech segmentation detection threshold. Silence that exceeds this threshold is treated as a sentence break. Valid values: 200 to 1200. Unit: milliseconds. Default value: 400.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400</para>
            /// </summary>
            [NameInMap("AsrMaxSilence")]
            [Validation(Required=false)]
            public int? AsrMaxSilence { get; set; }

            /// <summary>
            /// <para>The ID of the digital human model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1231</para>
            /// </summary>
            [NameInMap("AvatarId")]
            [Validation(Required=false)]
            public string AvatarId { get; set; }

            /// <summary>
            /// <para>The parameters for Alibaba Cloud Model Studio Application Center. For the parameter format, refer to <a href="https://help.aliyun.com/document_detail/2858132.html">Alibaba Cloud Model Studio Application Center parameters</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("BailianAppParams")]
            [Validation(Required=false)]
            public string BailianAppParams { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the single-character interruption filtering policy. Default value: <c>true</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CharBreak")]
            [Validation(Required=false)]
            public bool? CharBreak { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable intelligent segmentation. After this feature is enabled, sentence breaks in user speech are intelligently merged into a single sentence. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableIntelligentSegment")]
            [Validation(Required=false)]
            public bool? EnableIntelligentSegment { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the push-to-talk mode. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnablePushToTalk")]
            [Validation(Required=false)]
            public bool? EnablePushToTalk { get; set; }

            /// <summary>
            /// <para>Specifies whether to support voice interruption. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableVoiceInterrupt")]
            [Validation(Required=false)]
            public bool? EnableVoiceInterrupt { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable graceful shutdown. Default value: false.</para>
            /// <list type="bullet">
            /// <item><description>Graceful shutdown: When the agent is stopped, it finishes broadcasting the current speech before stopping, with a maximum broadcast time of 10 seconds.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("GracefulShutdown")]
            [Validation(Required=false)]
            public bool? GracefulShutdown { get; set; }

            /// <summary>
            /// <para>The greeting message, which takes effect when joining the session. If left empty, the greeting configured in the agent template is used. Maximum length: 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Good morning, my friend!</para>
            /// </summary>
            [NameInMap("Greeting")]
            [Validation(Required=false)]
            public string Greeting { get; set; }

            /// <summary>
            /// <para>The list of specific words or phrases that trigger conversation interruption.</para>
            /// </summary>
            [NameInMap("InterruptWords")]
            [Validation(Required=false)]
            public List<string> InterruptWords { get; set; }

            /// <summary>
            /// <para>The maximum number of retained rounds for the LLM or MLLM historical conversation context. Default value: 10.</para>
            /// </summary>
            [NameInMap("LlmHistory")]
            [Validation(Required=false)]
            public List<AIAgentTemplateConfigAvatarChat3DLlmHistory> LlmHistory { get; set; }
            public class AIAgentTemplateConfigAvatarChat3DLlmHistory : TeaModel {
                /// <summary>
                /// <para>The actual text of the conversation content, which records the specific expression or response of the role in the conversation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hello</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The role of the conversation participant. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>user: User.</para>
                /// </description></item>
                /// <item><description><para>assistant: Assistant.</para>
                /// </description></item>
                /// <item><description><para>system: System.</para>
                /// </description></item>
                /// <item><description><para>function: Function.</para>
                /// </description></item>
                /// <item><description><para>plugin: Plug-in.</para>
                /// </description></item>
                /// <item><description><para>tool: Tool.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>user</para>
                /// </summary>
                [NameInMap("Role")]
                [Validation(Required=false)]
                public string Role { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of retained rounds for the LLM or MLLM historical conversation context. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("LlmHistoryLimit")]
            [Validation(Required=false)]
            public int? LlmHistoryLimit { get; set; }

            /// <summary>
            /// <para>The system prompt for the LLM after the call starts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a friendly and helpful assistant, focused on providing users with accurate information and advice.</para>
            /// </summary>
            [NameInMap("LlmSystemPrompt")]
            [Validation(Required=false)]
            public string LlmSystemPrompt { get; set; }

            /// <summary>
            /// <para>The maximum waiting time without interaction with the agent. If this timeout is reached, the agent goes offline. Unit: seconds. Default value: 600.</para>
            /// 
            /// <b>Example:</b>
            /// <para>600</para>
            /// </summary>
            [NameInMap("MaxIdleTime")]
            [Validation(Required=false)]
            public int? MaxIdleTime { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable voiceprint recognition. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("UseVoiceprint")]
            [Validation(Required=false)]
            public bool? UseVoiceprint { get; set; }

            /// <summary>
            /// <para>The timeout period for the agent to close the task after the user leaves the session. Unit: seconds. Default value: 5.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("UserOfflineTimeout")]
            [Validation(Required=false)]
            public int? UserOfflineTimeout { get; set; }

            /// <summary>
            /// <para>The timeout period for the agent to close the task if the user does not join the session. Unit: seconds. Default value: 60.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("UserOnlineTimeout")]
            [Validation(Required=false)]
            public int? UserOnlineTimeout { get; set; }

            /// <summary>
            /// <para>The interruption threshold parameter. Valid values: 0 to 11. Default value: 11.</para>
            /// <list type="bullet">
            /// <item><description>0: Disables the VAD feature.</description></item>
            /// <item><description>1 to 10: A higher value indicates that it is more difficult to interrupt.</description></item>
            /// <item><description>11: Significantly different from previous values, featuring lower speech damage in pre-processing and stronger anti-interference capabilities.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("VadLevel")]
            [Validation(Required=false)]
            public int? VadLevel { get; set; }

            /// <summary>
            /// <para>The voice ID, which takes effect on the next sentence after modification. If left empty, the voice ID configured in the agent template is used. This parameter applies only to preset TTS. Maximum length: 64 characters. For valid values, refer to <a href="https://help.aliyun.com/document_detail/449563.html">Intelligent speech effect examples</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zhixiaoxia</para>
            /// </summary>
            [NameInMap("VoiceId")]
            [Validation(Required=false)]
            public string VoiceId { get; set; }

            /// <summary>
            /// <para>The list of available voices.</para>
            /// </summary>
            [NameInMap("VoiceIdList")]
            [Validation(Required=false)]
            public List<string> VoiceIdList { get; set; }

            /// <summary>
            /// <para>The unique identity ID for voiceprint recognition. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>uniqueId</para>
            /// </summary>
            [NameInMap("VoiceprintId")]
            [Validation(Required=false)]
            public string VoiceprintId { get; set; }

            /// <summary>
            /// <para>The volume of the agent&quot;s speech.</para>
            /// <list type="bullet">
            /// <item><description><para>If left empty: The adaptive volume mode recommended by Alibaba Cloud is used by default.</para>
            /// </description></item>
            /// <item><description><para>If specified: Valid values are 0 to 400. Output volume = Speech output volume in the workflow × volume / 100. Examples:</para>
            /// </description></item>
            /// </list>
            /// <ol>
            /// <item><description><para>If volume is set to 0, the output volume is 0.</para>
            /// </description></item>
            /// <item><description><para>If volume is set to 100, the output volume is the original volume.</para>
            /// </description></item>
            /// <item><description><para>If volume is set to 200, the output volume is twice the original volume.</para>
            /// </description></item>
            /// </ol>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Volume")]
            [Validation(Required=false)]
            public long? Volume { get; set; }

            /// <summary>
            /// <para>The user instruction before the call starts, which is used for the agent to respond immediately after the call starts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>How’s the weather today?</para>
            /// </summary>
            [NameInMap("WakeUpQuery")]
            [Validation(Required=false)]
            public string WakeUpQuery { get; set; }

            /// <summary>
            /// <para>The workflow override parameters. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("WorkflowOverrideParams")]
            [Validation(Required=false)]
            public string WorkflowOverrideParams { get; set; }

        }

        /// <summary>
        /// <para>The visual agent parameters.</para>
        /// </summary>
        [NameInMap("VisionChat")]
        [Validation(Required=false)]
        public AIAgentTemplateConfigVisionChat VisionChat { get; set; }
        public class AIAgentTemplateConfigVisionChat : TeaModel {
            /// <summary>
            /// <para>The ASR hot word list. The hot word list supports a maximum of 128 words.</para>
            /// </summary>
            [NameInMap("AsrHotWords")]
            [Validation(Required=false)]
            public List<string> AsrHotWords { get; set; }

            /// <summary>
            /// <para>The ASR language ID.
            /// Valid values:</para>
            /// <list type="bullet">
            /// <item><description>zh_mandarin: Chinese.</description></item>
            /// <item><description>en: English.</description></item>
            /// <item><description>zh_en: Mixed Chinese and English.</description></item>
            /// <item><description>es: Spanish.</description></item>
            /// <item><description>jp: Japanese.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>zh_mandarin</para>
            /// </summary>
            [NameInMap("AsrLanguageId")]
            [Validation(Required=false)]
            public string AsrLanguageId { get; set; }

            /// <summary>
            /// <para>The speech segmentation detection threshold. Silence that exceeds this threshold is treated as a sentence break. Valid values: 200 to 1200. Unit: milliseconds. Default value: 400.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400</para>
            /// </summary>
            [NameInMap("AsrMaxSilence")]
            [Validation(Required=false)]
            public int? AsrMaxSilence { get; set; }

            /// <summary>
            /// <para>The parameters for Alibaba Cloud Model Studio Application Center. For the parameter format, refer to <a href="https://help.aliyun.com/document_detail/2858132.html">Alibaba Cloud Model Studio Application Center parameters</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("BailianAppParams")]
            [Validation(Required=false)]
            public string BailianAppParams { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the single-character interruption filtering policy. Default value: <c>true</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CharBreak")]
            [Validation(Required=false)]
            public bool? CharBreak { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable intelligent segmentation. After this feature is enabled, sentence breaks in user speech are intelligently merged into a single sentence. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableIntelligentSegment")]
            [Validation(Required=false)]
            public bool? EnableIntelligentSegment { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the push-to-talk mode. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnablePushToTalk")]
            [Validation(Required=false)]
            public bool? EnablePushToTalk { get; set; }

            /// <summary>
            /// <para>Specifies whether to support voice interruption. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableVoiceInterrupt")]
            [Validation(Required=false)]
            public bool? EnableVoiceInterrupt { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable graceful shutdown. Default value: false.</para>
            /// <para>Graceful shutdown: When the agent is stopped, it finishes broadcasting the current speech before stopping, with a maximum broadcast time of 10 seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("GracefulShutdown")]
            [Validation(Required=false)]
            public bool? GracefulShutdown { get; set; }

            /// <summary>
            /// <para>The greeting message, which takes effect when joining the session. If left empty, the greeting configured in the agent template is used. Maximum length: 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Good morning, my friend!</para>
            /// </summary>
            [NameInMap("Greeting")]
            [Validation(Required=false)]
            public string Greeting { get; set; }

            /// <summary>
            /// <para>The list of specific words or phrases that trigger conversation interruption.</para>
            /// </summary>
            [NameInMap("InterruptWords")]
            [Validation(Required=false)]
            public List<string> InterruptWords { get; set; }

            /// <summary>
            /// <para>The maximum number of retained rounds for the LLM or MLLM historical conversation context. Default value: 10.</para>
            /// </summary>
            [NameInMap("LlmHistory")]
            [Validation(Required=false)]
            public List<AIAgentTemplateConfigVisionChatLlmHistory> LlmHistory { get; set; }
            public class AIAgentTemplateConfigVisionChatLlmHistory : TeaModel {
                /// <summary>
                /// <para>The actual text of the conversation content, which records the specific expression or response of the role in the conversation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hello</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The role of the conversation participant. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>user: User.</para>
                /// </description></item>
                /// <item><description><para>assistant: Assistant.</para>
                /// </description></item>
                /// <item><description><para>system: System.</para>
                /// </description></item>
                /// <item><description><para>function: Function.</para>
                /// </description></item>
                /// <item><description><para>plugin: Plug-in.</para>
                /// </description></item>
                /// <item><description><para>tool: Tool.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>user</para>
                /// </summary>
                [NameInMap("Role")]
                [Validation(Required=false)]
                public string Role { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of retained rounds for the LLM or MLLM historical conversation context. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("LlmHistoryLimit")]
            [Validation(Required=false)]
            public int? LlmHistoryLimit { get; set; }

            /// <summary>
            /// <para>The system prompt for the LLM after the call starts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a friendly and helpful assistant, focused on providing users with accurate information and advice.</para>
            /// </summary>
            [NameInMap("LlmSystemPrompt")]
            [Validation(Required=false)]
            public string LlmSystemPrompt { get; set; }

            /// <summary>
            /// <para>The maximum waiting time without interaction with the agent. If this timeout is reached, the agent goes offline. Unit: seconds. Default value: 600.</para>
            /// 
            /// <b>Example:</b>
            /// <para>600</para>
            /// </summary>
            [NameInMap("MaxIdleTime")]
            [Validation(Required=false)]
            public int? MaxIdleTime { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable voiceprint recognition. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("UseVoiceprint")]
            [Validation(Required=false)]
            public bool? UseVoiceprint { get; set; }

            /// <summary>
            /// <para>The timeout period for the agent to close the task after the user leaves the session. Unit: seconds. Default value: 5.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("UserOfflineTimeout")]
            [Validation(Required=false)]
            public int? UserOfflineTimeout { get; set; }

            /// <summary>
            /// <para>The timeout period for the agent to close the task if the user does not join the session. Unit: seconds. Default value: 60.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("UserOnlineTimeout")]
            [Validation(Required=false)]
            public int? UserOnlineTimeout { get; set; }

            /// <summary>
            /// <para>The interruption threshold parameter. Valid values: 0 to 11. Default value: 11.</para>
            /// <list type="bullet">
            /// <item><description>0: Disables the VAD feature.</description></item>
            /// <item><description>1 to 10: A higher value indicates that it is more difficult to interrupt.</description></item>
            /// <item><description>11: Significantly different from previous values, featuring lower speech damage in pre-processing and stronger anti-interference capabilities.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("VadLevel")]
            [Validation(Required=false)]
            public int? VadLevel { get; set; }

            /// <summary>
            /// <para>The voice ID, which takes effect on the next sentence after modification. If left empty, the voice ID configured in the agent template is used. This parameter applies only to preset TTS. Maximum length: 64 characters. For valid values, refer to <a href="https://help.aliyun.com/document_detail/449563.html">Intelligent speech effect examples</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zhixiaoxia</para>
            /// </summary>
            [NameInMap("VoiceId")]
            [Validation(Required=false)]
            public string VoiceId { get; set; }

            /// <summary>
            /// <para>The list of available voices.</para>
            /// </summary>
            [NameInMap("VoiceIdList")]
            [Validation(Required=false)]
            public List<string> VoiceIdList { get; set; }

            /// <summary>
            /// <para>The unique identity ID for voiceprint recognition. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>uniqueId</para>
            /// </summary>
            [NameInMap("VoiceprintId")]
            [Validation(Required=false)]
            public string VoiceprintId { get; set; }

            /// <summary>
            /// <para>The volume of the agent&quot;s speech.</para>
            /// <para>If left empty: The adaptive volume mode recommended by Alibaba Cloud is used by default.</para>
            /// <para>If specified: Valid values are 0 to 400. Output volume = Speech output volume in the workflow × volume / 100. Examples:</para>
            /// <para>If volume is set to 0, the output volume is 0.</para>
            /// <para>If volume is set to 100, the output volume is the original volume.</para>
            /// <para>If volume is set to 200, the output volume is twice the original volume.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Volume")]
            [Validation(Required=false)]
            public long? Volume { get; set; }

            /// <summary>
            /// <para>The user instruction before the call starts, which is used for the agent to respond immediately after the call starts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>How’s the weather today?</para>
            /// </summary>
            [NameInMap("WakeUpQuery")]
            [Validation(Required=false)]
            public string WakeUpQuery { get; set; }

            /// <summary>
            /// <para>The workflow override parameters. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("WorkflowOverrideParams")]
            [Validation(Required=false)]
            public string WorkflowOverrideParams { get; set; }

        }

        /// <summary>
        /// <para>The voice call parameters.</para>
        /// </summary>
        [NameInMap("VoiceChat")]
        [Validation(Required=false)]
        public AIAgentTemplateConfigVoiceChat VoiceChat { get; set; }
        public class AIAgentTemplateConfigVoiceChat : TeaModel {
            /// <summary>
            /// <para>The ASR hot word list. The hot word list supports a maximum of 128 words.</para>
            /// </summary>
            [NameInMap("AsrHotWords")]
            [Validation(Required=false)]
            public List<string> AsrHotWords { get; set; }

            /// <summary>
            /// <para>The ASR language ID.
            /// Valid values:</para>
            /// <list type="bullet">
            /// <item><description>zh_mandarin: Chinese.</description></item>
            /// <item><description>en: English.</description></item>
            /// <item><description>zh_en: Mixed Chinese and English.</description></item>
            /// <item><description>es: Spanish.</description></item>
            /// <item><description>jp: Japanese.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>zh_mandarin</para>
            /// </summary>
            [NameInMap("AsrLanguageId")]
            [Validation(Required=false)]
            public string AsrLanguageId { get; set; }

            /// <summary>
            /// <para>The speech segmentation detection threshold. Silence that exceeds this threshold is treated as a sentence break. Valid values: 200 to 1200. Unit: milliseconds. Default value: 400.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400</para>
            /// </summary>
            [NameInMap("AsrMaxSilence")]
            [Validation(Required=false)]
            public int? AsrMaxSilence { get; set; }

            /// <summary>
            /// <para>The avatar URL of the agent for voice calls. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://example.com/a.jpg">http://example.com/a.jpg</a></para>
            /// </summary>
            [NameInMap("AvatarUrl")]
            [Validation(Required=false)]
            public string AvatarUrl { get; set; }

            /// <summary>
            /// <para>The type of the avatar URL for the agent. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>USER</para>
            /// </summary>
            [NameInMap("AvatarUrlType")]
            [Validation(Required=false)]
            public string AvatarUrlType { get; set; }

            /// <summary>
            /// <para>The parameters for Alibaba Cloud Model Studio Application Center. For the parameter format, refer to <a href="https://help.aliyun.com/document_detail/2858132.html">Alibaba Cloud Model Studio Application Center parameters</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("BailianAppParams")]
            [Validation(Required=false)]
            public string BailianAppParams { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the single-character interruption filtering policy. Default value: <c>true</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CharBreak")]
            [Validation(Required=false)]
            public bool? CharBreak { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable intelligent segmentation. After this feature is enabled, sentence breaks in user speech are intelligently merged into a single sentence. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableIntelligentSegment")]
            [Validation(Required=false)]
            public bool? EnableIntelligentSegment { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable the push-to-talk mode. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnablePushToTalk")]
            [Validation(Required=false)]
            public bool? EnablePushToTalk { get; set; }

            /// <summary>
            /// <para>Specifies whether to support voice interruption. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableVoiceInterrupt")]
            [Validation(Required=false)]
            public bool? EnableVoiceInterrupt { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable graceful shutdown. Default value: false.</para>
            /// <list type="bullet">
            /// <item><description>Graceful shutdown: When the agent is stopped, it finishes broadcasting the current speech before stopping, with a maximum broadcast time of 10 seconds.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("GracefulShutdown")]
            [Validation(Required=false)]
            public bool? GracefulShutdown { get; set; }

            /// <summary>
            /// <para>The greeting message, which takes effect when joining the session. If left empty, the greeting configured in the agent template is used. Maximum length: 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Good morning, my friend</para>
            /// </summary>
            [NameInMap("Greeting")]
            [Validation(Required=false)]
            public string Greeting { get; set; }

            /// <summary>
            /// <para>The list of specific words or phrases that trigger conversation interruption.</para>
            /// </summary>
            [NameInMap("InterruptWords")]
            [Validation(Required=false)]
            public List<string> InterruptWords { get; set; }

            /// <summary>
            /// <para>The historical conversation context of the LLM or MLLM.</para>
            /// </summary>
            [NameInMap("LlmHistory")]
            [Validation(Required=false)]
            public List<AIAgentTemplateConfigVoiceChatLlmHistory> LlmHistory { get; set; }
            public class AIAgentTemplateConfigVoiceChatLlmHistory : TeaModel {
                /// <summary>
                /// <para>The actual text of the conversation content, which records the specific expression or response of the role in the conversation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hello</para>
                /// </summary>
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The role of the conversation participant. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>user: The user.</para>
                /// </description></item>
                /// <item><description><para>assistant: The assistant.</para>
                /// </description></item>
                /// <item><description><para>system: The system.</para>
                /// </description></item>
                /// <item><description><para>function: The function.</para>
                /// </description></item>
                /// <item><description><para>plugin: The plug-in.</para>
                /// </description></item>
                /// <item><description><para>tool: The tool.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>user</para>
                /// </summary>
                [NameInMap("Role")]
                [Validation(Required=false)]
                public string Role { get; set; }

            }

            /// <summary>
            /// <para>The maximum number of retained rounds for the LLM or MLLM historical conversation context. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("LlmHistoryLimit")]
            [Validation(Required=false)]
            public int? LlmHistoryLimit { get; set; }

            /// <summary>
            /// <para>The system prompt for the LLM after the call starts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a friendly and helpful assistant, focused on providing users with accurate information and advice.</para>
            /// </summary>
            [NameInMap("LlmSystemPrompt")]
            [Validation(Required=false)]
            public string LlmSystemPrompt { get; set; }

            /// <summary>
            /// <para>The maximum waiting time without interaction with the agent. If this timeout is reached, the agent goes offline. Unit: seconds. Default value: 600.</para>
            /// 
            /// <b>Example:</b>
            /// <para>600</para>
            /// </summary>
            [NameInMap("MaxIdleTime")]
            [Validation(Required=false)]
            public int? MaxIdleTime { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable voiceprint recognition. Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("UseVoiceprint")]
            [Validation(Required=false)]
            public bool? UseVoiceprint { get; set; }

            /// <summary>
            /// <para>The timeout period for the agent to close the task after the user leaves the session. Unit: seconds. Default value: 5.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("UserOfflineTimeout")]
            [Validation(Required=false)]
            public int? UserOfflineTimeout { get; set; }

            /// <summary>
            /// <para>The timeout period for the agent to close the task if the user does not join the session. Unit: seconds. Default value: 60.</para>
            /// 
            /// <b>Example:</b>
            /// <para>60</para>
            /// </summary>
            [NameInMap("UserOnlineTimeout")]
            [Validation(Required=false)]
            public int? UserOnlineTimeout { get; set; }

            /// <summary>
            /// <para>The interruption threshold parameter. Valid values: 0 to 11. Default value: 11.</para>
            /// <list type="bullet">
            /// <item><description>0: Disables the VAD feature.</description></item>
            /// <item><description>1 to 10: A higher value indicates that it is more difficult to interrupt.</description></item>
            /// <item><description>11: Significantly different from previous values, featuring lower speech damage in pre-processing and stronger anti-interference capabilities.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("VadLevel")]
            [Validation(Required=false)]
            public int? VadLevel { get; set; }

            /// <summary>
            /// <para>The voice ID, which takes effect on the next sentence after modification. If left empty, the voice ID configured in the agent template is used. This parameter applies only to preset TTS. Maximum length: 64 characters. For valid values, refer to <a href="https://help.aliyun.com/document_detail/449563.html">Intelligent speech effect examples</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zhixiaoxia</para>
            /// </summary>
            [NameInMap("VoiceId")]
            [Validation(Required=false)]
            public string VoiceId { get; set; }

            /// <summary>
            /// <para>The list of available voices.</para>
            /// </summary>
            [NameInMap("VoiceIdList")]
            [Validation(Required=false)]
            public List<string> VoiceIdList { get; set; }

            /// <summary>
            /// <para>The unique identity ID for voiceprint recognition. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>uniqueId</para>
            /// </summary>
            [NameInMap("VoiceprintId")]
            [Validation(Required=false)]
            public string VoiceprintId { get; set; }

            /// <summary>
            /// <para>The volume of the agent&quot;s speech.</para>
            /// <list type="bullet">
            /// <item><description><para>If left empty: The adaptive volume mode recommended by Alibaba Cloud is used by default.</para>
            /// </description></item>
            /// <item><description><para>If specified: Valid values are 0 to 400. Output volume = Speech output volume in the workflow × volume / 100. Examples:</para>
            /// </description></item>
            /// </list>
            /// <ol>
            /// <item><description><para>If volume is set to 0, the output volume is 0.</para>
            /// </description></item>
            /// <item><description><para>If volume is set to 100, the output volume is the original volume.</para>
            /// </description></item>
            /// <item><description><para>If volume is set to 200, the output volume is twice the original volume.</para>
            /// </description></item>
            /// </ol>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Volume")]
            [Validation(Required=false)]
            public long? Volume { get; set; }

            /// <summary>
            /// <para>The user instruction before the call starts, which is used for the agent to respond immediately after the call starts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>How’s the weather today?</para>
            /// </summary>
            [NameInMap("WakeUpQuery")]
            [Validation(Required=false)]
            public string WakeUpQuery { get; set; }

            /// <summary>
            /// <para>The workflow override parameters. Default value: none.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("WorkflowOverrideParams")]
            [Validation(Required=false)]
            public string WorkflowOverrideParams { get; set; }

        }

    }

}
