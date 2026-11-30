// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class AIAgentOutboundCallConfig : TeaModel {
        /// <summary>
        /// <para>The ambient sound configuration for calls.</para>
        /// </summary>
        [NameInMap("AmbientSoundConfig")]
        [Validation(Required=false)]
        public AIAgentOutboundCallConfigAmbientSoundConfig AmbientSoundConfig { get; set; }
        public class AIAgentOutboundCallConfigAmbientSoundConfig : TeaModel {
            /// <summary>
            /// <para>The ID of the ambient sound for calls. You can obtain this ID in the advanced configurations of the agent configuration in the console.</para>
            /// 
            /// <b>Example:</b>
            /// <para>f67901c595834************</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The volume of the background sound for calls. Valid values: 0 to 100. A value of 0 indicates that the background sound is turned off.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("Volume")]
            [Validation(Required=false)]
            public int? Volume { get; set; }

        }

        /// <summary>
        /// <para>The speech recognition configuration.</para>
        /// </summary>
        [NameInMap("AsrConfig")]
        [Validation(Required=false)]
        public AIAgentOutboundCallConfigAsrConfig AsrConfig { get; set; }
        public class AIAgentOutboundCallConfigAsrConfig : TeaModel {
            /// <summary>
            /// <para>The list of ASR hotwords. The list supports a maximum of 128 hotwords.</para>
            /// </summary>
            [NameInMap("AsrHotWords")]
            [Validation(Required=false)]
            public List<string> AsrHotWords { get; set; }

            /// <summary>
            /// <para>The language ID for ASR. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>zh_mandarin: Chinese</para>
            /// </description></item>
            /// <item><description><para>en: English</para>
            /// </description></item>
            /// <item><description><para>zh_en: Mixed Chinese and English</para>
            /// </description></item>
            /// <item><description><para>es: Spanish</para>
            /// </description></item>
            /// <item><description><para>jp: Japanese</para>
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
            /// <para>The silence duration threshold for speech segmentation. Silence longer than this threshold is treated as a pause. Valid values: 200 to 1200, in milliseconds. Default value: 400.</para>
            /// 
            /// <b>Example:</b>
            /// <para>400</para>
            /// </summary>
            [NameInMap("AsrMaxSilence")]
            [Validation(Required=false)]
            public int? AsrMaxSilence { get; set; }

            /// <summary>
            /// <para>The pass-through parameters for custom ASR integration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mode=fast&amp;sample=16000&amp;format=wav</para>
            /// </summary>
            [NameInMap("CustomParams")]
            [Validation(Required=false)]
            public string CustomParams { get; set; }

            /// <summary>
            /// <para>The minimum duration threshold for voice activity detection, which is used to control the sensitivity of interruptions. A value of 0 disables this feature. Valid values: 200 to 2000, in milliseconds. Common values are 200 to 500, which correspond to 1 to 4 words. Default value: empty, which indicates that this feature does not take effect.</para>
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
            /// <item><description>1 to 10: A higher value indicates that it is more difficult to interrupt the speech.</description></item>
            /// <item><description>11: Significantly different from previous values, with lower voice damage during pre-processing and stronger anti-interference capability.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("VadLevel")]
            [Validation(Required=false)]
            public int? VadLevel { get; set; }

        }

        /// <summary>
        /// <para>The automatic speech configuration module for the agent, which includes LLM waiting prompts and user long-time silence inquiries.</para>
        /// </summary>
        [NameInMap("AutoSpeechConfig")]
        [Validation(Required=false)]
        public AIAgentOutboundCallConfigAutoSpeechConfig AutoSpeechConfig { get; set; }
        public class AIAgentOutboundCallConfigAutoSpeechConfig : TeaModel {
            /// <summary>
            /// <para>The broadcast configuration when the LLM response is delayed.</para>
            /// </summary>
            [NameInMap("LlmPending")]
            [Validation(Required=false)]
            public AIAgentOutboundCallConfigAutoSpeechConfigLlmPending LlmPending { get; set; }
            public class AIAgentOutboundCallConfigAutoSpeechConfigLlmPending : TeaModel {
                /// <summary>
                /// <para>The collection of inquiry prompts. A maximum of 10 prompts are supported. The length of each prompt cannot exceed 100 characters. The sum of probabilities must be 100%.</para>
                /// </summary>
                [NameInMap("Messages")]
                [Validation(Required=false)]
                public List<AIAgentOutboundCallConfigAutoSpeechConfigLlmPendingMessages> Messages { get; set; }
                public class AIAgentOutboundCallConfigAutoSpeechConfigLlmPendingMessages : TeaModel {
                    /// <summary>
                    /// <para>The selection probability of the prompt. Valid values: 0 to 1, which correspond to 0% to 100%.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.5</para>
                    /// </summary>
                    [NameInMap("Probability")]
                    [Validation(Required=false)]
                    public double? Probability { get; set; }

                    /// <summary>
                    /// <para>The text of the inquiry prompt. The maximum length is 100 characters.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Just a moment</para>
                    /// </summary>
                    [NameInMap("Text")]
                    [Validation(Required=false)]
                    public string Text { get; set; }

                }

                /// <summary>
                /// <para>The selection mode for the LLM waiting prompt. Valid values: probability and ai_select. probability indicates that a prompt is randomly selected based on the probability of each prompt in Messages. ai_select indicates that the AI selects an appropriate waiting prompt based on the conversation context. If this parameter is not specified, the default value in the management DTO is ai_select. The effect of AI selection depends on the support of the deployed engine.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ai_select</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The waiting time threshold for the LLM response. If this time is exceeded, a broadcast prompt is triggered. This parameter is required. Unit: milliseconds. Valid values: 500 to 10000. Set this parameter based on the actual usage of the LLM.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3000</para>
                /// </summary>
                [NameInMap("WaitTime")]
                [Validation(Required=false)]
                public int? WaitTime { get; set; }

            }

            /// <summary>
            /// <para>The inquiry broadcast configuration when the user is silent for a long time.</para>
            /// </summary>
            [NameInMap("UserIdle")]
            [Validation(Required=false)]
            public AIAgentOutboundCallConfigAutoSpeechConfigUserIdle UserIdle { get; set; }
            public class AIAgentOutboundCallConfigAutoSpeechConfigUserIdle : TeaModel {
                /// <summary>
                /// <para>The hang-up closing word. It is broadcast before the call is hung up after the user does not respond for a long time. The maximum length is 200 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>I’m hanging up, goodbye.</para>
                /// </summary>
                [NameInMap("HangupEndWord")]
                [Validation(Required=false)]
                public string HangupEndWord { get; set; }

                /// <summary>
                /// <para>The maximum number of inquiries. Valid values: 0 to 10. This parameter is required. If this number is exceeded, no more inquiries are triggered and the call is directly closed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("MaxRepeats")]
                [Validation(Required=false)]
                public int? MaxRepeats { get; set; }

                /// <summary>
                /// <para>The collection of inquiry prompts. A maximum of 10 prompts are supported. The length of each prompt cannot exceed 100 characters. The sum of probabilities must be 100%.</para>
                /// </summary>
                [NameInMap("Messages")]
                [Validation(Required=false)]
                public List<AIAgentOutboundCallConfigAutoSpeechConfigUserIdleMessages> Messages { get; set; }
                public class AIAgentOutboundCallConfigAutoSpeechConfigUserIdleMessages : TeaModel {
                    /// <summary>
                    /// <para>The selection probability of the prompt. Valid values: 0 to 1, which correspond to 0% to 100%.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.5</para>
                    /// </summary>
                    [NameInMap("Probability")]
                    [Validation(Required=false)]
                    public double? Probability { get; set; }

                    /// <summary>
                    /// <para>The text of the inquiry prompt. The maximum length is 100 characters.</para>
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
        public AIAgentOutboundCallConfigBackChannelingConfig BackChannelingConfig { get; set; }
        public class AIAgentOutboundCallConfigBackChannelingConfig : TeaModel {
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            [NameInMap("Probability")]
            [Validation(Required=false)]
            public double? Probability { get; set; }

            [NameInMap("TriggerStage")]
            [Validation(Required=false)]
            public string TriggerStage { get; set; }

            [NameInMap("Words")]
            [Validation(Required=false)]
            public AIAgentOutboundCallConfigBackChannelingConfigWords Words { get; set; }
            public class AIAgentOutboundCallConfigBackChannelingConfigWords : TeaModel {
                [NameInMap("Probability")]
                [Validation(Required=false)]
                public double? Probability { get; set; }

                [NameInMap("Text")]
                [Validation(Required=false)]
                public string Text { get; set; }

            }

        }

        /// <summary>
        /// <para>The backchanneling feature configuration module. After this feature is enabled, the system randomly broadcasts short backchanneling words at specific trigger times.</para>
        /// </summary>
        [NameInMap("BackChannelingConfigs")]
        [Validation(Required=false)]
        public List<AIAgentOutboundCallConfigBackChannelingConfigs> BackChannelingConfigs { get; set; }
        public class AIAgentOutboundCallConfigBackChannelingConfigs : TeaModel {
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
            /// <para>The trigger time for backchanneling. Valid values:</para>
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
            /// <para>The collection of backchanneling phrases. A maximum of 10 phrases are supported. Each phrase can be up to 20 characters in length, and the sum of probabilities must be 1.0.</para>
            /// </summary>
            [NameInMap("Words")]
            [Validation(Required=false)]
            public List<AIAgentOutboundCallConfigBackChannelingConfigsWords> Words { get; set; }
            public class AIAgentOutboundCallConfigBackChannelingConfigsWords : TeaModel {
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
                /// <para>The text of the phrase. The text can be up to 20 characters in length and supports multiple languages. This parameter is required.</para>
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
        /// <para>Specifies whether to enable intelligent segmentation. After this feature is enabled, fragmented sentences spoken by the user are intelligently merged into a single sentence. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableIntelligentSegment")]
        [Validation(Required=false)]
        public bool? EnableIntelligentSegment { get; set; }

        /// <summary>
        /// <para>The parameters for experimental features. Contact technical support if you have any requirements.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("ExperimentalConfig")]
        [Validation(Required=false)]
        public string ExperimentalConfig { get; set; }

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
        /// <para>The delay time for the greeting message. Unit: milliseconds. Default value: 0. Valid values: 0 to 5000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("GreetingDelay")]
        [Validation(Required=false)]
        public int? GreetingDelay { get; set; }

        /// <summary>
        /// <para>The speech interruption policy configuration.</para>
        /// </summary>
        [NameInMap("InterruptConfig")]
        [Validation(Required=false)]
        public AIAgentOutboundCallConfigInterruptConfig InterruptConfig { get; set; }
        public class AIAgentOutboundCallConfigInterruptConfig : TeaModel {
            /// <term><b>Obsolete</b></term>
            [NameInMap("Eagerness")]
            [Validation(Required=false)]
            [Obsolete]
            public string Eagerness { get; set; }

            /// <summary>
            /// <para>Specifies whether to support speech interruption. Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("EnableVoiceInterrupt")]
            [Validation(Required=false)]
            public bool? EnableVoiceInterrupt { get; set; }

            /// <summary>
            /// <para>The specific words or phrases that trigger conversation interruption.</para>
            /// </summary>
            [NameInMap("InterruptWords")]
            [Validation(Required=false)]
            public List<string> InterruptWords { get; set; }

            /// <summary>
            /// <para>Specifies whether to retain the interrupt words and send them to the LLM. Default value: false.</para>
            /// <remarks>
            /// <para>Example: If the interrupt word is &quot;wait&quot;, the phrase &quot;wait how is the weather today&quot; is changed to &quot;how is the weather today&quot; after the interrupt word is discarded and sent to the LLM.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("KeepInterruptWordsForLLM")]
            [Validation(Required=false)]
            public bool? KeepInterruptWordsForLLM { get; set; }

            /// <summary>
            /// <para>The ASR processing policy in No Interrupting mode. Valid values:</para>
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
        public AIAgentOutboundCallConfigLlmConfig LlmConfig { get; set; }
        public class AIAgentOutboundCallConfigLlmConfig : TeaModel {
            /// <summary>
            /// <para>The parameters for Alibaba Cloud Model Studio Application Center. For the parameter format, refer to <a href="https://help.aliyun.com/document_detail/2858132.html">Alibaba Cloud Model Studio Application Center parameters</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;{&quot;biz_params&quot;:{&quot;user_defined_params&quot;:{&quot;your_plugin_id&quot;:{&quot;article_index&quot;:2}}},&quot;memory_id&quot;:&quot;your_memory_id&quot;,&quot;image_list&quot;:[&quot;<a href="https://your_image_url%5C%22%5D,%5C%22rag_options%5C%22:%7B%5C%22pipeline_ids%5C%22:%5B%5C%22your_id%5C%22%5D,%5C%22file_ids%5C%22:%5B%5C%22DocumentID1%5C%22,%5C%22DocumentID2%5C%22%5D,%5C%22metadata_filter%5C%22:%7B%5C%22name%5C%22:%5C%22ZhangSan%5C%22%7D,%5C%22structured_filter%5C%22:%7B%5C%22key1%5C%22:%5C%22value1%5C%22,%5C%22key2%5C%22:%5C%22value2%5C%22%7D,%5C%22tags%5C%22:%5B%5C%22Tag1%5C%22,%5C%22Tag2%5C%22%5D%7D%7D">https://your_image_url\&quot;],\&quot;rag_options\&quot;:{\&quot;pipeline_ids\&quot;:[\&quot;your_id\&quot;],\&quot;file_ids\&quot;:[\&quot;DocumentID1\&quot;,\&quot;DocumentID2\&quot;],\&quot;metadata_filter\&quot;:{\&quot;name\&quot;:\&quot;ZhangSan\&quot;},\&quot;structured_filter\&quot;:{\&quot;key1\&quot;:\&quot;value1\&quot;,\&quot;key2\&quot;:\&quot;value2\&quot;},\&quot;tags\&quot;:[\&quot;Tag1\&quot;,\&quot;Tag2\&quot;]}}</a>&quot;</para>
            /// </summary>
            [NameInMap("BailianAppParams")]
            [Validation(Required=false)]
            public string BailianAppParams { get; set; }

            /// <summary>
            /// <para>The list of function mappings, which is used to map agent capabilities to LLM functions. Currently, only function calling with user-defined OpenAI-compatible LLMs is supported.</para>
            /// </summary>
            [NameInMap("FunctionMap")]
            [Validation(Required=false)]
            public List<AIAgentOutboundCallConfigLlmConfigFunctionMap> FunctionMap { get; set; }
            public class AIAgentOutboundCallConfigLlmConfigFunctionMap : TeaModel {
                /// <summary>
                /// <para>The name of the built-in feature provided by the Alibaba Cloud agent system. Currently, only hangup is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hangup</para>
                /// </summary>
                [NameInMap("Function")]
                [Validation(Required=false)]
                public string Function { get; set; }

                /// <summary>
                /// <para>The name of the LLM function that corresponds to this feature. This name is customized by the user and is used to call the corresponding feature in the LLM. For the user-defined LLM protocol, refer to <a href="https://help.aliyun.com/document_detail/2839094.html">Standard LLM API</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hangup</para>
                /// </summary>
                [NameInMap("MatchFunction")]
                [Validation(Required=false)]
                public string MatchFunction { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether the LLM message history is consistent with the text-to-speech (TTS) playback content. Default value: false. After this feature is enabled, the saved LLM messages are consistent with the TTS playback content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("HistorySyncWithTTS")]
            [Validation(Required=false)]
            public bool? HistorySyncWithTTS { get; set; }

            /// <summary>
            /// <para>Specifies whether to send the complete LLM result to the client after the LLM generates the result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("LlmCompleteReply")]
            [Validation(Required=false)]
            public bool? LlmCompleteReply { get; set; }

            /// <summary>
            /// <para>The conversation history context of the LLM or MLLM.</para>
            /// </summary>
            [NameInMap("LlmHistory")]
            [Validation(Required=false)]
            public List<AIAgentOutboundCallConfigLlmConfigLlmHistory> LlmHistory { get; set; }
            public class AIAgentOutboundCallConfigLlmConfigLlmHistory : TeaModel {
                /// <summary>
                /// <para>The actual text content of the conversation, which records the specific expressions or responses of the role in the conversation.</para>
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
            /// <para>The maximum number of retained turns for the LLM or MLLM conversation history context. Default value: 10.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("LlmHistoryLimit")]
            [Validation(Required=false)]
            public int? LlmHistoryLimit { get; set; }

            /// <summary>
            /// <para>The system prompt for the LLM after the call is initiated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a friendly and helpful assistant, focused on providing users with accurate information and advice.</para>
            /// </summary>
            [NameInMap("LlmSystemPrompt")]
            [Validation(Required=false)]
            public string LlmSystemPrompt { get; set; }

            /// <summary>
            /// <para>The additional query parameters for the OpenAI-compatible LLM. Parameters must be in the key=value format. Multiple parameters are connected by an ampersand (&amp;). All values must be of the string type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>api-version=2024-02-01&amp;api-key=sk-xxx</para>
            /// </summary>
            [NameInMap("OpenAIExtraQuery")]
            [Validation(Required=false)]
            public string OpenAIExtraQuery { get; set; }

            /// <summary>
            /// <para>The maximum delay time for text output, in milliseconds. If this time is exceeded, the cached text is forcibly output. Valid values: 1000 to 10000. A value of 0 or empty indicates no limit. Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000</para>
            /// </summary>
            [NameInMap("OutputMaxDelay")]
            [Validation(Required=false)]
            public string OutputMaxDelay { get; set; }

            /// <summary>
            /// <para>The minimum length of text output, in characters. Text shorter than this length is cached and concatenated. Valid values: 0 to 100. A value of 0 or empty indicates no limit. Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("OutputMinLength")]
            [Validation(Required=false)]
            public int? OutputMinLength { get; set; }

        }

        /// <summary>
        /// <para>The maximum waiting time without interaction with the agent. If this time is exceeded, the agent goes offline. Unit: seconds. Default value: 600.</para>
        /// 
        /// <b>Example:</b>
        /// <para>600</para>
        /// </summary>
        [NameInMap("MaxIdleTime")]
        [Validation(Required=false)]
        public int? MaxIdleTime { get; set; }

        /// <summary>
        /// <para>The speech synthesis configuration.</para>
        /// </summary>
        [NameInMap("TtsConfig")]
        [Validation(Required=false)]
        public AIAgentOutboundCallConfigTtsConfig TtsConfig { get; set; }
        public class AIAgentOutboundCallConfigTtsConfig : TeaModel {
            /// <summary>
            /// <para>The emotion. Currently, only MiniMax is supported. MiniMax supports the following seven emotions:</para>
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
            /// <para>The language ID. Currently, only MiniMax is supported. Default value: empty. This parameter enhances the recognition capability for specified minority languages and dialects, and improves the speech performance in these scenarios. If the minority language type is not specified, you can set this parameter to auto, and the model automatically determines the language type. Valid values:</para>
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
            /// <para>The model ID. Currently, only MiniMax is supported. Valid values: speech-01-turbo and speech-02-turbo.</para>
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
            public List<AIAgentOutboundCallConfigTtsConfigPronunciationRules> PronunciationRules { get; set; }
            public class AIAgentOutboundCallConfigTtsConfigPronunciationRules : TeaModel {
                /// <summary>
                /// <para>The target pronunciation. The length must be less than 10 characters. It must consist of Chinese characters and cannot contain spaces.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Dashi Lane</para>
                /// </summary>
                [NameInMap("Pronunciation")]
                [Validation(Required=false)]
                public string Pronunciation { get; set; }

                /// <summary>
                /// <para>The specific pronunciation rule type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>replacement: The rule that directly replaces the word with the pronunciation.</description></item>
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
                /// <para>Dashi Lane</para>
                /// </summary>
                [NameInMap("Word")]
                [Validation(Required=false)]
                public string Word { get; set; }

            }

            /// <summary>
            /// <para>The speech rate. This parameter is supported on all platforms. For CosyVoice, the default value is 1.0, and the valid values are 0.5 to 2.0. For MiniMax, the default value is 1.0, and the valid values are 0.5 to 2.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.0</para>
            /// </summary>
            [NameInMap("SpeechRate")]
            [Validation(Required=false)]
            public double? SpeechRate { get; set; }

            /// <summary>
            /// <para>The voice ID. Changes take effect in the next sentence. If this parameter is not specified, the voice ID configured in the agent template is used. This parameter takes effect only for preset TTS. The input length cannot exceed 64 characters. For valid values, refer to <a href="https://help.aliyun.com/document_detail/449563.html">Intelligent speech effect examples</a>.</para>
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
        public AIAgentOutboundCallConfigTurnDetectionConfig TurnDetectionConfig { get; set; }
        public class AIAgentOutboundCallConfigTurnDetectionConfig : TeaModel {
            /// <summary>
            /// <para>The eagerness level. This parameter takes effect only in Semantic mode. It controls the speed at which the AI initiates a response after detecting a pause. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Low: Waits patiently with a maximum waiting time of 6 seconds to reduce the risk of being interrupted.</description></item>
            /// <item><description>Medium: Balances the waiting time with a maximum waiting time of 4 seconds, which is suitable for most scenarios.</description></item>
            /// <item><description>High: Responds quickly with a maximum waiting time of 2 seconds, which improves speed but may increase the risk of false cuts.</description></item>
            /// </list>
            /// <para>Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Low</para>
            /// </summary>
            [NameInMap("Eagerness")]
            [Validation(Required=false)]
            public string Eagerness { get; set; }

            /// <summary>
            /// <para>The turn detection mode. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>Normal: The normal mode, which does not use AI to determine semantics.</para>
            /// </description></item>
            /// <item><description><para>Semantic: Uses AI to determine whether the user has finished speaking based on the context semantics.</para>
            /// </description></item>
            /// </list>
            /// <para>Default value: Normal.</para>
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
            /// <item><description><para>0 to 10000: Custom waiting time. We recommend that you set this value to 0 to 1500.</para>
            /// </description></item>
            /// </list>
            /// <para>Note: This parameter is invalid in Normal mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>-1</para>
            /// </summary>
            [NameInMap("SemanticWaitDuration")]
            [Validation(Required=false)]
            public int? SemanticWaitDuration { get; set; }

            /// <summary>
            /// <para>The list of keywords used to determine the end of a user turn.</para>
            /// </summary>
            [NameInMap("TurnEndWords")]
            [Validation(Required=false)]
            public List<string> TurnEndWords { get; set; }

        }

    }

}
