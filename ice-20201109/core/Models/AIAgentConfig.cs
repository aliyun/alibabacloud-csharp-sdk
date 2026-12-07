// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class AIAgentConfig : TeaModel {
        /// <summary>
        /// <para>The ambient sound configuration for calls.</para>
        /// </summary>
        [NameInMap("AmbientSoundConfig")]
        [Validation(Required=false)]
        public AIAgentConfigAmbientSoundConfig AmbientSoundConfig { get; set; }
        public class AIAgentConfigAmbientSoundConfig : TeaModel {
            /// <summary>
            /// <para>The ID of the ambient sound resource. You can obtain the ID from the advanced settings of the agent configuration in the console.</para>
            /// 
            /// <b>Example:</b>
            /// <para>f67901c595834************</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The volume of the background sound during the call. Valid values: 0 to 100. A value of 0 indicates that the background sound is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("Volume")]
            [Validation(Required=false)]
            public int? Volume { get; set; }

        }

        /// <summary>
        /// <para>The automatic speech recognition (ASR) configuration.</para>
        /// </summary>
        [NameInMap("AsrConfig")]
        [Validation(Required=false)]
        public AIAgentConfigAsrConfig AsrConfig { get; set; }
        public class AIAgentConfigAsrConfig : TeaModel {
            /// <summary>
            /// <para>The ASR context enhancement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;role&quot;:&quot;user&quot;,&quot;content&quot;:[{&quot;type&quot;:&quot;input_text&quot;,&quot;text&quot;:&quot;Alibaba Cloud, Qwen, Qwen-Audio&quot;}]},{&quot;role&quot;:&quot;assistant&quot;,&quot;content&quot;:[{&quot;type&quot;:&quot;text&quot;,&quot;text&quot;:&quot;Okay, I will incorporate these terms into our conversation.&quot;}]}]</para>
            /// </summary>
            [NameInMap("AsrContext")]
            [Validation(Required=false)]
            public string AsrContext { get; set; }

            /// <summary>
            /// <para>The ASR hot word list. The list supports a maximum of 128 hot words.</para>
            /// </summary>
            [NameInMap("AsrHotWords")]
            [Validation(Required=false)]
            public List<string> AsrHotWords { get; set; }

            /// <summary>
            /// <para>The ASR language ID. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>zh_mandarin: Chinese.</para>
            /// </description></item>
            /// <item><description><para>en: English.</para>
            /// </description></item>
            /// <item><description><para>zh_en: Mixed Chinese and English.</para>
            /// </description></item>
            /// <item><description><para>es: Spanish.</para>
            /// </description></item>
            /// <item><description><para>jp: Japanese.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>zh_mandarin</para>
            /// </summary>
            [NameInMap("AsrLanguageId")]
            [Validation(Required=false)]
            public string AsrLanguageId { get; set; }

            /// <summary>
            /// <para>The silence duration threshold for speech segmentation. Silence exceeding this threshold is considered a pause. Valid values: 200 to 1200. Unit: milliseconds. Default value: 400.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400</para>
            /// </summary>
            [NameInMap("AsrMaxSilence")]
            [Validation(Required=false)]
            public int? AsrMaxSilence { get; set; }

            /// <summary>
            /// <para>The instance-level real-time hot words and their weights for ASR.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Qwen&quot;:4,&quot;Qwen-Audio&quot;:5,&quot;Alibaba Cloud Speech Lab&quot;:50}</para>
            /// </summary>
            [NameInMap("AsrVocabulary")]
            [Validation(Required=false)]
            public string AsrVocabulary { get; set; }

            /// <summary>
            /// <para>The pass-through parameters for the proprietary ASR integration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mode=fast&amp;sample=16000&amp;format=wav</para>
            /// </summary>
            [NameInMap("CustomParams")]
            [Validation(Required=false)]
            public string CustomParams { get; set; }

            /// <summary>
            /// <para>The minimum duration threshold for voice activity detection, used to control the sensitivity of interruptions. A value of 0 disables this feature. Valid values: 200 to 2000. Unit: milliseconds. Common values: 200 to 500, which correspond to 1 to 4 words. Default value: empty (does not take effect).</para>
            /// 
            /// <b>Example:</b>
            /// <para>300</para>
            /// </summary>
            [NameInMap("VadDuration")]
            [Validation(Required=false)]
            public int? VadDuration { get; set; }

            /// <summary>
            /// <para>The interruption threshold parameter. Valid values: 0 to 11. Default value: 11.</para>
            /// <list type="bullet">
            /// <item><description>0: Disables the voice activity detection (VAD) feature.</description></item>
            /// <item><description>1 to 10: A higher value indicates that it is more difficult to interrupt the agent.</description></item>
            /// <item><description>11: Significantly different from previous values, providing lower voice damage during pre-processing and stronger anti-interference capability.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("VadLevel")]
            [Validation(Required=false)]
            public int? VadLevel { get; set; }

            /// <summary>
            /// <para>The near-field or far-field VAD model for speech recognition. If not specified, the default value <c>far_field_meeting_16k</c> is used. The value is case-sensitive and cannot contain leading or trailing spaces.</para>
            /// <list type="bullet">
            /// <item><description>near_meeting_16k</description></item>
            /// <item><description>far_field_meeting_16k</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>far_field_meeting_16k</para>
            /// </summary>
            [NameInMap("VadModel")]
            [Validation(Required=false)]
            public string VadModel { get; set; }

        }

        /// <summary>
        /// <para>The automatic speech configuration module for the agent, including LLM wait prompts and user idle inquiries.</para>
        /// </summary>
        [NameInMap("AutoSpeechConfig")]
        [Validation(Required=false)]
        public AIAgentConfigAutoSpeechConfig AutoSpeechConfig { get; set; }
        public class AIAgentConfigAutoSpeechConfig : TeaModel {
            /// <summary>
            /// <para>The broadcast configuration for LLM response delays.</para>
            /// </summary>
            [NameInMap("LlmPending")]
            [Validation(Required=false)]
            public AIAgentConfigAutoSpeechConfigLlmPending LlmPending { get; set; }
            public class AIAgentConfigAutoSpeechConfigLlmPending : TeaModel {
                /// <summary>
                /// <para>The collection of inquiry prompts. A maximum of 10 prompts are supported. Each prompt can be up to 100 characters in length. The sum of probabilities must be 100%.</para>
                /// </summary>
                [NameInMap("Messages")]
                [Validation(Required=false)]
                public List<AIAgentConfigAutoSpeechConfigLlmPendingMessages> Messages { get; set; }
                public class AIAgentConfigAutoSpeechConfigLlmPendingMessages : TeaModel {
                    /// <summary>
                    /// <para>The selection probability of the prompt. Valid values: 0 to 1, which corresponds to 0% to 100%.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.5</para>
                    /// </summary>
                    [NameInMap("Probability")]
                    [Validation(Required=false)]
                    public double? Probability { get; set; }

                    /// <summary>
                    /// <para>The text of the inquiry prompt. Maximum length: 100 characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Just a moment</para>
                    /// </summary>
                    [NameInMap("Text")]
                    [Validation(Required=false)]
                    public string Text { get; set; }

                }

                /// <summary>
                /// <para>The mode for selecting a soothing message from LlmPending.Messages to broadcast while waiting for the agent to reply. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ai_select: The AI selects the most appropriate message from Messages based on the current conversation. This mode does not check whether the sum of Probability values is 1, but WaitTime must not be less than 800 milliseconds. This is the default value.</description></item>
                /// <item><description>probability: A message is randomly selected based on the Probability weight of each message. The sum of all Probability values must be exactly 1.0.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ai_select</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The wait time threshold for LLM responses. A broadcast prompt is triggered when the wait time exceeds this threshold. This parameter is required. Unit: milliseconds. Valid values: 500 to 10000. Set this parameter based on the actual usage of the LLM.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3000</para>
                /// </summary>
                [NameInMap("WaitTime")]
                [Validation(Required=false)]
                public int? WaitTime { get; set; }

            }

            /// <summary>
            /// <para>The inquiry broadcast configuration for prolonged user silence.</para>
            /// </summary>
            [NameInMap("UserIdle")]
            [Validation(Required=false)]
            public AIAgentConfigAutoSpeechConfigUserIdle UserIdle { get; set; }
            public class AIAgentConfigAutoSpeechConfigUserIdle : TeaModel {
                /// <summary>
                /// <para>The closing remark played before hanging up due to prolonged user unresponsiveness. Maximum length: 200 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>I&quot;m hanging up, bye</para>
                /// </summary>
                [NameInMap("HangupEndWord")]
                [Validation(Required=false)]
                public string HangupEndWord { get; set; }

                /// <summary>
                /// <para>The maximum number of inquiries. Valid values: 0 to 10. This parameter is required. If the number of inquiries exceeds this value, no more inquiries are triggered and the call is disconnected.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("MaxRepeats")]
                [Validation(Required=false)]
                public int? MaxRepeats { get; set; }

                /// <summary>
                /// <para>The collection of inquiry prompts. A maximum of 10 prompts are supported. Each prompt can be up to 100 characters in length. The sum of probabilities must be 100%.</para>
                /// </summary>
                [NameInMap("Messages")]
                [Validation(Required=false)]
                public List<AIAgentConfigAutoSpeechConfigUserIdleMessages> Messages { get; set; }
                public class AIAgentConfigAutoSpeechConfigUserIdleMessages : TeaModel {
                    /// <summary>
                    /// <para>The selection probability of the prompt. Valid values: 0 to 1, which corresponds to 0% to 100%.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.5</para>
                    /// </summary>
                    [NameInMap("Probability")]
                    [Validation(Required=false)]
                    public double? Probability { get; set; }

                    /// <summary>
                    /// <para>The text of the inquiry prompt. Maximum length: 100 characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Are you still there?</para>
                    /// </summary>
                    [NameInMap("Text")]
                    [Validation(Required=false)]
                    public string Text { get; set; }

                }

                /// <summary>
                /// <para>The silence duration threshold. Unit: milliseconds. This parameter is required. An inquiry is triggered when the silence duration exceeds this threshold. Valid values: 5000 to 600000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5000</para>
                /// </summary>
                [NameInMap("WaitTime")]
                [Validation(Required=false)]
                public int? WaitTime { get; set; }

            }

        }

        /// <summary>
        /// <para>The digital human configuration. This configuration takes effect only when the workflow includes a digital human node.</para>
        /// </summary>
        [NameInMap("AvatarConfig")]
        [Validation(Required=false)]
        public AIAgentConfigAvatarConfig AvatarConfig { get; set; }
        public class AIAgentConfigAvatarConfig : TeaModel {
            /// <summary>
            /// <para>The model ID of the digital human.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5257</para>
            /// </summary>
            [NameInMap("AvatarId")]
            [Validation(Required=false)]
            public string AvatarId { get; set; }

            /// <summary>
            /// <para>The resolution of the digital human video stream. The value must be strictly lowercase and must be passed together with <c>AvatarId</c>. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>360p</description></item>
            /// <item><description>480p</description></item>
            /// <item><description>720p</description></item>
            /// <item><description>1080p</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1080p</para>
            /// </summary>
            [NameInMap("Resolution")]
            [Validation(Required=false)]
            public string Resolution { get; set; }

            /// <summary>
            /// <para>The digital human template ID, used to specify the template used when the digital human starts. The template is provided by the digital human service provider, and the validity of the value is also verified by the provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tpl-9527</para>
            /// </summary>
            [NameInMap("TemplateId")]
            [Validation(Required=false)]
            public string TemplateId { get; set; }

        }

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
        /// <para>The type of the agent avatar URL. Default value: none.</para>
        /// 
        /// <b>Example:</b>
        /// <para>USER</para>
        /// </summary>
        [NameInMap("AvatarUrlType")]
        [Validation(Required=false)]
        public string AvatarUrlType { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <remarks>
        /// <para>Notice: <b>[Deprecated]</b> Use BackChannelingConfigs instead.</notice></para>
        /// </remarks>
        /// </summary>
        [NameInMap("BackChannelingConfig")]
        [Validation(Required=false)]
        [Obsolete]
        public List<AIAgentConfigBackChannelingConfig> BackChannelingConfig { get; set; }
        public class AIAgentConfigBackChannelingConfig : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable the backchanneling feature. This parameter is required. Valid values: true and false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The trigger probability of the feature. Valid values: 0.0 to 1.0. This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("Probability")]
            [Validation(Required=false)]
            public double? Probability { get; set; }

            /// <summary>
            /// <para>The trigger point for backchanneling. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>pause_detected: A short pause in speech is detected.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pause_detected</para>
            /// </summary>
            [NameInMap("TriggerStage")]
            [Validation(Required=false)]
            public string TriggerStage { get; set; }

            /// <summary>
            /// <para>The collection of backchanneling phrases. A maximum of 10 phrases are supported. Each phrase can be up to 20 characters in length. The sum of probabilities must be 1.0.</para>
            /// </summary>
            [NameInMap("Words")]
            [Validation(Required=false)]
            public List<AIAgentConfigBackChannelingConfigWords> Words { get; set; }
            public class AIAgentConfigBackChannelingConfigWords : TeaModel {
                /// <summary>
                /// <para>The trigger probability of the phrase. Valid values: 0.0 to 1.0. This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.3</para>
                /// </summary>
                [NameInMap("Probability")]
                [Validation(Required=false)]
                public double? Probability { get; set; }

                /// <summary>
                /// <para>The text of the phrase. Maximum length: 20 characters. Multiple languages are supported. This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ok</para>
                /// </summary>
                [NameInMap("Text")]
                [Validation(Required=false)]
                public string Text { get; set; }

            }

        }

        /// <summary>
        /// <para>The backchanneling configuration module. When enabled, the system randomly broadcasts short backchanneling phrases at specific trigger points.</para>
        /// </summary>
        [NameInMap("BackChannelingConfigs")]
        [Validation(Required=false)]
        public List<AIAgentConfigBackChannelingConfigs> BackChannelingConfigs { get; set; }
        public class AIAgentConfigBackChannelingConfigs : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable the backchanneling feature. This parameter is required. Valid values: true and false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The trigger probability of the feature. Valid values: 0.0 to 1.0. This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("Probability")]
            [Validation(Required=false)]
            public double? Probability { get; set; }

            /// <summary>
            /// <para>The trigger point for backchanneling. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>pause_detected: A short pause in speech is detected.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pause_detected</para>
            /// </summary>
            [NameInMap("TriggerStage")]
            [Validation(Required=false)]
            public string TriggerStage { get; set; }

            /// <summary>
            /// <para>The collection of backchanneling phrases. A maximum of 10 phrases are supported. Each phrase can be up to 20 characters in length. The sum of probabilities must be 1.0.</para>
            /// </summary>
            [NameInMap("Words")]
            [Validation(Required=false)]
            public List<AIAgentConfigBackChannelingConfigsWords> Words { get; set; }
            public class AIAgentConfigBackChannelingConfigsWords : TeaModel {
                /// <summary>
                /// <para>The trigger probability of the phrase. Valid values: 0.0 to 1.0. This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.3</para>
                /// </summary>
                [NameInMap("Probability")]
                [Validation(Required=false)]
                public double? Probability { get; set; }

                /// <summary>
                /// <para>The text of the phrase. Maximum length: 20 characters. Multiple languages are supported. This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ok</para>
                /// </summary>
                [NameInMap("Text")]
                [Validation(Required=false)]
                public string Text { get; set; }

            }

        }

        /// <summary>
        /// <para>Specifies whether to enable intelligent segmentation. When enabled, fragmented sentences spoken by the user are intelligently merged into a single sentence. Default value: true.</para>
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
        /// <para>The experimental feature parameters. Contact technical support if you have any requirements.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("ExperimentalConfig")]
        [Validation(Required=false)]
        public string ExperimentalConfig { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable graceful shutdown. Default value: false.</para>
        /// <para>Graceful shutdown: When the agent is stopped, it finishes speaking the current sentence before shutting down, with a maximum speaking time of 10 seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("GracefulShutdown")]
        [Validation(Required=false)]
        public bool? GracefulShutdown { get; set; }

        /// <summary>
        /// <para>The greeting message. Changes take effect in the next session. Default value: none.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hello</para>
        /// </summary>
        [NameInMap("Greeting")]
        [Validation(Required=false)]
        public string Greeting { get; set; }

        /// <summary>
        /// <para>The voice interruption policy configuration.</para>
        /// </summary>
        [NameInMap("InterruptConfig")]
        [Validation(Required=false)]
        public AIAgentConfigInterruptConfig InterruptConfig { get; set; }
        public class AIAgentConfigInterruptConfig : TeaModel {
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
            /// <para>The list of specific words or phrases that trigger conversation interruption.</para>
            /// </summary>
            [NameInMap("InterruptWords")]
            [Validation(Required=false)]
            public List<string> InterruptWords { get; set; }

            /// <summary>
            /// <para>Specifies whether to retain the interruption words and send them to the LLM. Default value: discard.</para>
            /// <remarks>
            /// <para>Example: If the interruption word is &quot;wait&quot;, the sentence &quot;wait how is the weather today&quot; becomes &quot;how is the weather today&quot; after the interruption word is discarded and sent to the LLM.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("KeepInterruptWordsForLLM")]
            [Validation(Required=false)]
            public bool? KeepInterruptWordsForLLM { get; set; }

            /// <summary>
            /// <para>The ASR processing policy in <No Interrupting> mode.</para>
            /// <list type="bullet">
            /// <item><description><para>cache: Caches the ASR text. After the current turn ends, the cached ASR text is processed together in the next turn.</para>
            /// </description></item>
            /// <item><description><para>discard: Directly discards the ASR text.</para>
            /// </description></item>
            /// </list>
            /// <para>Default value: cache.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cache</para>
            /// </summary>
            [NameInMap("NoInterruptMode")]
            [Validation(Required=false)]
            public string NoInterruptMode { get; set; }

        }

        /// <summary>
        /// <para>The large language model (LLM) configuration.</para>
        /// </summary>
        [NameInMap("LlmConfig")]
        [Validation(Required=false)]
        public AIAgentConfigLlmConfig LlmConfig { get; set; }
        public class AIAgentConfigLlmConfig : TeaModel {
            /// <summary>
            /// <para>The parameters for Alibaba Cloud Model Studio Application Center. The type is a JSON string. For the parameter format, refer to:
            /// <a href="https://help.aliyun.com/document_detail/2858132.html">Alibaba Cloud Model Studio Application Center parameters</a></para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;{&quot;biz_params&quot;:{&quot;user_defined_params&quot;:{&quot;your_plugin_id&quot;:{&quot;article_index&quot;:2}}},&quot;memory_id&quot;:&quot;your_memory_id&quot;,&quot;image_list&quot;:[&quot;<a href="https://your_image_url%5C%22%5D,%5C%22rag_options%5C%22:%7B%5C%22pipeline_ids%5C%22:%5B%5C%22your_id%5C%22%5D,%5C%22file_ids%5C%22:%5B%5C%22DocumentID1%5C%22,%5C%22DocumentID2%5C%22%5D,%5C%22metadata_filter%5C%22:%7B%5C%22name%5C%22:%5C%22ZhangSan%5C%22%7D,%5C%22structured_filter%5C%22:%7B%5C%22key1%5C%22:%5C%22value1%5C%22,%5C%22key2%5C%22:%5C%22value2%5C%22%7D,%5C%22tags%5C%22:%5B%5C%22Tag1%5C%22,%5C%22Tag2%5C%22%5D%7D%7D">https://your_image_url\&quot;],\&quot;rag_options\&quot;:{\&quot;pipeline_ids\&quot;:[\&quot;your_id\&quot;],\&quot;file_ids\&quot;:[\&quot;DocumentID1\&quot;,\&quot;DocumentID2\&quot;],\&quot;metadata_filter\&quot;:{\&quot;name\&quot;:\&quot;ZhangSan\&quot;},\&quot;structured_filter\&quot;:{\&quot;key1\&quot;:\&quot;value1\&quot;,\&quot;key2\&quot;:\&quot;value2\&quot;},\&quot;tags\&quot;:[\&quot;Tag1\&quot;,\&quot;Tag2\&quot;]}}</a>&quot;</para>
            /// </summary>
            [NameInMap("BailianAppParams")]
            [Validation(Required=false)]
            public string BailianAppParams { get; set; }

            /// <summary>
            /// <para>The function mapping list, used to map agent capabilities to LLM functions. Currently, only function calling with user-defined OpenAI-compatible LLMs is supported.</para>
            /// </summary>
            [NameInMap("FunctionMap")]
            [Validation(Required=false)]
            public List<AIAgentConfigLlmConfigFunctionMap> FunctionMap { get; set; }
            public class AIAgentConfigLlmConfigFunctionMap : TeaModel {
                /// <summary>
                /// <para>The name of the built-in feature provided by the Alibaba Cloud agent system. Currently, only hangup (hang up the call) is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hangup</para>
                /// </summary>
                [NameInMap("Function")]
                [Validation(Required=false)]
                public string Function { get; set; }

                /// <summary>
                /// <para>The name of the LLM function that corresponds to this feature. This name is user-defined and used to call the corresponding feature in the LLM. For user-defined LLM protocols, refer to <a href="https://help.aliyun.com/document_detail/2839094.html">LLM standard API</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hangup</para>
                /// </summary>
                [NameInMap("MatchFunction")]
                [Validation(Required=false)]
                public string MatchFunction { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to keep the LLM message history consistent with the TTS playback content. Default value: false. When enabled, the saved LLM messages match the TTS playback content.</para>
            /// <remarks>
            /// <para>In the LLM message history, when the user interrupts the agent, the next message sent to the LLM will include the <c>&lt;ims_agent_interrupted&gt;</c> tag inserted at the interruption point. Example:</para>
            /// </remarks>
            /// <pre><c>[
            ///   {&quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;Tell me a story.&quot;},
            ///   {&quot;role&quot;: &quot;assistant&quot;, &quot;content&quot;: &quot;Sure, let me tell you a story about the Romance of the Three Kingdoms. Do&lt;ims_agent_interrupted&gt; you want to listen?&quot;},
            ///   {&quot;role&quot;: &quot;user&quot;, &quot;content&quot;: &quot;Tell me another one.&quot;}
            /// ]
            /// </c></pre>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("HistorySyncWithTTS")]
            [Validation(Required=false)]
            public bool? HistorySyncWithTTS { get; set; }

            /// <summary>
            /// <para>Specifies whether to send the complete LLM response to the client after the LLM finishes generating the response. Enabling this feature does not affect the streaming generation of subtitles.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("LlmCompleteReply")]
            [Validation(Required=false)]
            public bool? LlmCompleteReply { get; set; }

            /// <summary>
            /// <para>The LLM or MLLM historical conversation context.</para>
            /// </summary>
            [NameInMap("LlmHistory")]
            [Validation(Required=false)]
            public List<AIAgentConfigLlmConfigLlmHistory> LlmHistory { get; set; }
            public class AIAgentConfigLlmConfigLlmHistory : TeaModel {
                /// <summary>
                /// <para>The actual text content of the conversation, which records the specific expression or response of the role in the conversation.</para>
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
                /// <item><description><para>user: User</para>
                /// </description></item>
                /// <item><description><para>assistant: Assistant</para>
                /// </description></item>
                /// <item><description><para>system: System</para>
                /// </description></item>
                /// <item><description><para>function: Function</para>
                /// </description></item>
                /// <item><description><para>plugin: Plugin</para>
                /// </description></item>
                /// <item><description><para>tool: Tool</para>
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
            /// <para>The maximum number of retained turns for the LLM or MLLM historical conversation context. Default value: 10.</para>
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
            /// <para>You are the 1 friendly and helpful assistant, focused on providing accurate information and advice to users.</para>
            /// </summary>
            [NameInMap("LlmSystemPrompt")]
            [Validation(Required=false)]
            public string LlmSystemPrompt { get; set; }

            /// <summary>
            /// <para>The additional query parameters for the OpenAI-compatible LLM. Parameters must be in the key=value format. Multiple parameters are connected with an ampersand (&amp;). All values must be of the string type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>api-version=2024-02-01&amp;api-key=sk-xxx</para>
            /// </summary>
            [NameInMap("OpenAIExtraQuery")]
            [Validation(Required=false)]
            public string OpenAIExtraQuery { get; set; }

            /// <summary>
            /// <para>The maximum delay time for text output in milliseconds. If this time is exceeded, the cached text is forcibly output. Valid values: 1000 to 10000. A value of 0 or empty indicates no limit. Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000</para>
            /// </summary>
            [NameInMap("OutputMaxDelay")]
            [Validation(Required=false)]
            public int? OutputMaxDelay { get; set; }

            /// <summary>
            /// <para>The minimum length of text output in characters. Text shorter than this length is cached and waiting for concatenation. Valid values: 0 to 100. A value of 0 or empty indicates no limit. Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("OutputMinLength")]
            [Validation(Required=false)]
            public int? OutputMinLength { get; set; }

        }

        /// <summary>
        /// <para>The maximum idle time without interaction with the agent. The agent goes offline when this time expires. Unit: seconds. Default value: 600.</para>
        /// 
        /// <b>Example:</b>
        /// <para>600</para>
        /// </summary>
        [NameInMap("MaxIdleTime")]
        [Validation(Required=false)]
        public int? MaxIdleTime { get; set; }

        /// <summary>
        /// <para>The RTC call transfer configuration. When you call the ForwardAIAgentCall operation to transfer an RTC call (CallMode=0) to a regular phone call, this configuration specifies the line and the caller number. The transfer is allowed only if CallerNumber is configured. If CallerNumber is not configured, calling the transfer operation returns a 400 error. This configuration is read only once when the instance starts. Modifications during a call do not take effect. This configuration does not apply to inbound or outbound call transfers. For inbound and outbound call transfers, use InboundCallConfig and OutboundCallConfig respectively.</para>
        /// </summary>
        [NameInMap("TransferCallConfig")]
        [Validation(Required=false)]
        public AIAgentConfigTransferCallConfig TransferCallConfig { get; set; }
        public class AIAgentConfigTransferCallConfig : TeaModel {
            /// <summary>
            /// <para>The default callee number. This is a backup number. You must still explicitly specify the callee number when you call the transfer operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0571xxxxxxx</para>
            /// </summary>
            [NameInMap("CalledNumber")]
            [Validation(Required=false)]
            public string CalledNumber { get; set; }

            /// <summary>
            /// <para>The caller number used for call transfers. Configuring this parameter enables the RTC call transfer capability. If this parameter is not configured, the behavior remains the same as before the modification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0571xxxxxxx</para>
            /// </summary>
            [NameInMap("CallerNumber")]
            [Validation(Required=false)]
            public string CallerNumber { get; set; }

            /// <summary>
            /// <para>Specifies whether to perform real-time speech recognition for both parties (the RTC user and the transferred phone user) after the transfer is connected. When enabled, the recognition results are pushed to the client as subtitles through the RTC message channel and written to the call record. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Enabled. This is the default value.</description></item>
            /// <item><description>false: Disabled. Subtitles and call records are not generated during the transfer.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("ForwardTranscriptionEnabled")]
            [Validation(Required=false)]
            public bool? ForwardTranscriptionEnabled { get; set; }

            /// <summary>
            /// <para>The custom SIP egress gateway address. This parameter is required only when Type is set to 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sip.example.com:5060</para>
            /// </summary>
            [NameInMap("SipDomain")]
            [Validation(Required=false)]
            public string SipDomain { get; set; }

            /// <summary>
            /// <para>The line type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>0: Alibaba Cloud communication line. This is the default value.</description></item>
            /// <item><description>1: Custom SIP line.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public int? Type { get; set; }

        }

        /// <summary>
        /// <para>The speech synthesis configuration.</para>
        /// </summary>
        [NameInMap("TtsConfig")]
        [Validation(Required=false)]
        public AIAgentConfigTtsConfig TtsConfig { get; set; }
        public class AIAgentConfigTtsConfig : TeaModel {
            /// <summary>
            /// <para>The emotion. Currently, only minimax is supported. minimax supports the following 7 emotions:</para>
            /// <list type="bullet">
            /// <item><description>happy: Happy</description></item>
            /// <item><description>sad: Sad</description></item>
            /// <item><description>angry: Angry</description></item>
            /// <item><description>fearful: Fearful</description></item>
            /// <item><description>disgusted: Disgusted</description></item>
            /// <item><description>surprised: Surprised</description></item>
            /// <item><description>calm: Neutral</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>happy</para>
            /// </summary>
            [NameInMap("Emotion")]
            [Validation(Required=false)]
            public string Emotion { get; set; }

            /// <summary>
            /// <para>The TTS pronunciation correction and text replacement.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;pronunciation&quot;:[{&quot;weather&quot;:&quot;wea-ther&quot;}],&quot;replace&quot;:[{&quot;today&quot;:&quot;toda&quot;}]}</para>
            /// </summary>
            [NameInMap("HotFix")]
            [Validation(Required=false)]
            public string HotFix { get; set; }

            /// <summary>
            /// <para>The TTS natural language instruction control.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Please use a gentle and friendly female voice, and speak at a slightly slower pace</para>
            /// </summary>
            [NameInMap("Instruction")]
            [Validation(Required=false)]
            public string Instruction { get; set; }

            /// <summary>
            /// <para>The language ID. Currently, only minimax is supported. Default value: empty. This parameter enhances the recognition capability for specified minority languages and dialects, improving voice performance in those scenarios. If the specific minority language is unknown, you can set this parameter to &quot;auto&quot;, and the model will automatically determine the language. Valid values:</para>
            /// <details>
            /// <summary>Supported languages</summary>
            /// 
            /// <list type="bullet">
            /// <item><description>Chinese: Chinese</description></item>
            /// <item><description>Chinese,Yue: Cantonese</description></item>
            /// <item><description>English: English</description></item>
            /// <item><description>Arabic: Arabic</description></item>
            /// <item><description>Russian: Russian</description></item>
            /// <item><description>Spanish: Spanish</description></item>
            /// <item><description>French: French</description></item>
            /// <item><description>Portuguese: Portuguese</description></item>
            /// <item><description>German: German</description></item>
            /// <item><description>Turkish: Turkish</description></item>
            /// <item><description>Dutch: Dutch</description></item>
            /// <item><description>Ukrainian: Ukrainian</description></item>
            /// <item><description>Vietnamese: Vietnamese</description></item>
            /// <item><description>Indonesian: Indonesian</description></item>
            /// <item><description>Japanese: Japanese</description></item>
            /// <item><description>Italian: Italian</description></item>
            /// <item><description>Korean: Korean</description></item>
            /// <item><description>Thai: Thai</description></item>
            /// <item><description>Polish: Polish</description></item>
            /// <item><description>Romanian: Romanian</description></item>
            /// <item><description>Greek: Greek</description></item>
            /// <item><description>Czech: Czech</description></item>
            /// <item><description>Finnish: Finnish</description></item>
            /// <item><description>Hindi: Hindi</description></item>
            /// <item><description>auto: Automatic detection</details></description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Chinese</para>
            /// </summary>
            [NameInMap("LanguageId")]
            [Validation(Required=false)]
            public string LanguageId { get; set; }

            /// <summary>
            /// <para>The TTS model ID. Currently, only minimax is supported. Valid values:
            /// speech-01-turbo and speech-02-turbo.</para>
            /// 
            /// <b>Example:</b>
            /// <para>speech-01-turbo</para>
            /// </summary>
            [NameInMap("ModelId")]
            [Validation(Required=false)]
            public string ModelId { get; set; }

            /// <summary>
            /// <para>The TTS pronunciation rules. The array length cannot exceed 20. The rules are executed in sequence.</para>
            /// </summary>
            [NameInMap("PronunciationRules")]
            [Validation(Required=false)]
            public List<AIAgentConfigTtsConfigPronunciationRules> PronunciationRules { get; set; }
            public class AIAgentConfigTtsConfigPronunciationRules : TeaModel {
                /// <summary>
                /// <para>The target pronunciation. The length must be less than 10 characters. It must consist of Chinese characters and cannot contain spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>110</para>
                /// </summary>
                [NameInMap("Pronunciation")]
                [Validation(Required=false)]
                public string Pronunciation { get; set; }

                /// <summary>
                /// <para>The specific pronunciation rule type.
                /// Valid values:</para>
                /// <list type="bullet">
                /// <item><description>replacement: Directly replaces the Word with the Pronunciation.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>replacement</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The word to be replaced. The length must be less than 10 characters. It must consist of Chinese characters and cannot contain spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>110</para>
                /// </summary>
                [NameInMap("Word")]
                [Validation(Required=false)]
                public string Word { get; set; }

            }

            /// <summary>
            /// <para>The speech rate. Supported on all platforms.
            /// For cosyvoice, the default value is 1.0, and the valid range is 0.5 to 2.0.
            /// For minimax, the default value is 1.0, and the valid range is 0.5 to 2.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0</para>
            /// </summary>
            [NameInMap("SpeechRate")]
            [Validation(Required=false)]
            public double? SpeechRate { get; set; }

            /// <summary>
            /// <para>The voice ID. Changes take effect in the next sentence. If not specified, the voice ID configured in the agent template is used. This parameter applies only to preset TTS. Maximum length: 64 characters. For valid values, refer to <a href="https://help.aliyun.com/document_detail/449563.html">Intelligent speech effect examples</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>longcheng_v2</para>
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

        }

        /// <summary>
        /// <para>The conversation turn detection configuration.</para>
        /// </summary>
        [NameInMap("TurnDetectionConfig")]
        [Validation(Required=false)]
        public AIAgentConfigTurnDetectionConfig TurnDetectionConfig { get; set; }
        public class AIAgentConfigTurnDetectionConfig : TeaModel {
            /// <summary>
            /// <para>The eagerness level. This parameter takes effect only in Semantic mode. It controls how quickly the AI starts responding after detecting a pause:</para>
            /// <list type="bullet">
            /// <item><description>&quot;Low&quot;: Patient waiting, with a maximum waiting time of 6 seconds, reducing the risk of being interrupted.</description></item>
            /// <item><description>&quot;Medium&quot;: Balanced waiting, with a maximum waiting time of 4 seconds, suitable for most scenarios.</description></item>
            /// <item><description>&quot;High&quot;: Fast response, with a maximum waiting time of 2 seconds, improving speed but potentially increasing the risk of false cuts.</description></item>
            /// </list>
            /// <para>Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>High</para>
            /// </summary>
            [NameInMap("Eagerness")]
            [Validation(Required=false)]
            public string Eagerness { get; set; }

            /// <summary>
            /// <para>The turn detection mode.</para>
            /// <list type="bullet">
            /// <item><description><para>Normal (default): Normal mode, which does not use AI to determine semantics.</para>
            /// </description></item>
            /// <item><description><para>Semantic: Semantic mode, which uses AI to determine whether the user has finished speaking based on the context semantics.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Semantic</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The pause determination time in AI mode. Unit: milliseconds. Default value: -1.</para>
            /// <list type="bullet">
            /// <item><description><para>-1: AI automatically determines the appropriate waiting time.</para>
            /// </description></item>
            /// <item><description><para>0 to 10000: Custom waiting time. We recommend setting it to 0 to 1500 milliseconds.</para>
            /// </description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is invalid in Normal mode.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>-1</para>
            /// </summary>
            [NameInMap("SemanticWaitDuration")]
            [Validation(Required=false)]
            public int? SemanticWaitDuration { get; set; }

            /// <summary>
            /// <para>The list of keywords used to determine the end of a user&quot;s turn.</para>
            /// </summary>
            [NameInMap("TurnEndWords")]
            [Validation(Required=false)]
            public List<string> TurnEndWords { get; set; }

        }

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
        /// <para>The video content recognition configuration, which supports sending callbacks to the client with the content recognized by the algorithm in the video.</para>
        /// </summary>
        [NameInMap("VcrConfig")]
        [Validation(Required=false)]
        public AIAgentConfigVcrConfig VcrConfig { get; set; }
        public class AIAgentConfigVcrConfig : TeaModel {
            /// <summary>
            /// <para>The device recognition configuration.</para>
            /// </summary>
            [NameInMap("Equipment")]
            [Validation(Required=false)]
            public AIAgentConfigVcrConfigEquipment Equipment { get; set; }
            public class AIAgentConfigVcrConfigEquipment : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable prohibited device detection. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

            /// <summary>
            /// <para>The head motion recognition configuration.</para>
            /// </summary>
            [NameInMap("HeadMotion")]
            [Validation(Required=false)]
            public AIAgentConfigVcrConfigHeadMotion HeadMotion { get; set; }
            public class AIAgentConfigVcrConfigHeadMotion : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable head motion recognition. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

            /// <summary>
            /// <para>The invalid frame detection parameter settings.</para>
            /// </summary>
            [NameInMap("InvalidFrameMotion")]
            [Validation(Required=false)]
            public AIAgentConfigVcrConfigInvalidFrameMotion InvalidFrameMotion { get; set; }
            public class AIAgentConfigVcrConfigInvalidFrameMotion : TeaModel {
                /// <summary>
                /// <para>The delay for sending an invalid frame detection notification. After this parameter is set, the notification is triggered only after an invalid frame lasts for the specified duration. Unit: milliseconds. Default value: null. If this parameter is left empty, the configuration in the console is used during the call. Valid values: 200 to 5000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3000</para>
                /// </summary>
                [NameInMap("CallbackDelay")]
                [Validation(Required=false)]
                public int? CallbackDelay { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable invalid frame detection.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

            /// <summary>
            /// <para>The look-away detection configuration.</para>
            /// </summary>
            [NameInMap("LookAway")]
            [Validation(Required=false)]
            public AIAgentConfigVcrConfigLookAway LookAway { get; set; }
            public class AIAgentConfigVcrConfigLookAway : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable look-away detection. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

            /// <summary>
            /// <para>The people counting configuration.</para>
            /// </summary>
            [NameInMap("PeopleCount")]
            [Validation(Required=false)]
            public AIAgentConfigVcrConfigPeopleCount PeopleCount { get; set; }
            public class AIAgentConfigVcrConfigPeopleCount : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable people counting. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

            /// <summary>
            /// <para>The still frame detection configuration.</para>
            /// </summary>
            [NameInMap("StillFrameMotion")]
            [Validation(Required=false)]
            public AIAgentConfigVcrConfigStillFrameMotion StillFrameMotion { get; set; }
            public class AIAgentConfigVcrConfigStillFrameMotion : TeaModel {
                /// <summary>
                /// <para>The delay for sending a still frame detection notification. After this parameter is set, the notification is triggered only after a still frame lasts for the specified duration. Unit: milliseconds. Default value: null. If this parameter is left empty, the configuration in the console is used during the call. Valid values: 200 to 5000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3000</para>
                /// </summary>
                [NameInMap("CallbackDelay")]
                [Validation(Required=false)]
                public int? CallbackDelay { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable still frame detection. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

        }

        /// <summary>
        /// <para>The voiceprint configuration.</para>
        /// </summary>
        [NameInMap("VoiceprintConfig")]
        [Validation(Required=false)]
        public AIAgentConfigVoiceprintConfig VoiceprintConfig { get; set; }
        public class AIAgentConfigVoiceprintConfig : TeaModel {
            /// <summary>
            /// <para>The voiceprint registration mode. Default value: Explicit.</para>
            /// <table>
            /// <thead>
            /// <tr>
            /// <th>Value</th>
            /// <th>Description</th>
            /// </tr>
            /// </thead>
            /// <tbody><tr>
            /// <td>Explicit</td>
            /// <td>Explicit registration mode. Users must upload audio through the voiceprint registration API in advance to complete the registration.</td>
            /// </tr>
            /// <tr>
            /// <td>Implicit</td>
            /// <td>Implicit registration mode. User voice is automatically collected and voiceprint features are generated during the conversation.</td>
            /// </tr>
            /// </tbody></table>
            /// 
            /// <b>Example:</b>
            /// <para>Explicit</para>
            /// </summary>
            [NameInMap("RegistrationMode")]
            [Validation(Required=false)]
            public string RegistrationMode { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable voiceprint recognition. Default value: false. When voiceprint recognition is enabled, a valid voiceprint ID must be provided.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("UseVoiceprint")]
            [Validation(Required=false)]
            public bool? UseVoiceprint { get; set; }

            /// <summary>
            /// <para>The unique identity ID for voiceprint recognition. Default value: empty. The provided voiceprint ID must be registered through the voiceprint registration API. For API documentation, refer to <a href="https://help.aliyun.com/document_detail/2964738.html">Register voiceprint</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zhixiaoxia</para>
            /// </summary>
            [NameInMap("VoiceprintId")]
            [Validation(Required=false)]
            public string VoiceprintId { get; set; }

        }

        /// <summary>
        /// <para>The volume of the agent&quot;s voice.</para>
        /// <list type="bullet">
        /// <item><description><para>If left empty: The adaptive volume mode recommended by Alibaba Cloud is used by default.</para>
        /// </description></item>
        /// <item><description><para>If specified: The valid range is 0 to 400. Output volume = Voice output volume in the workflow × volume/100. Examples:</para>
        /// </description></item>
        /// </list>
        /// <ol>
        /// <item><description><para>If volume=0, the output volume is 0.</para>
        /// </description></item>
        /// <item><description><para>If volume=100, the output volume is the original volume.</para>
        /// </description></item>
        /// <item><description><para>If volume=200, the output volume is twice the original volume.</para>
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
        /// <para>The user instruction before the call starts. The agent responds to this instruction immediately after the call starts.</para>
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
