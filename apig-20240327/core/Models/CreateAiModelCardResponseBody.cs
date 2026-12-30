// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class CreateAiModelCardResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The model card information returned upon successful creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;modelCardId&quot;:&quot;mc-8c13d2b4f8a1&quot;,&quot;gatewayId&quot;:&quot;gw-8c13d2b4f8a1&quot;,&quot;modelProvider&quot;:&quot;qwen&quot;,&quot;modelName&quot;:&quot;qwen-plus&quot;,&quot;source&quot;:&quot;user&quot;,&quot;credit&quot;:{&quot;type&quot;:&quot;fixed&quot;,&quot;inputCost&quot;:1.5,&quot;outputCost&quot;:3,&quot;cacheCost&quot;:0.5},&quot;features&quot;:{&quot;functionCalling&quot;:true,&quot;toolChoice&quot;:true},&quot;meta&quot;:{&quot;maxInputTokens&quot;:131072,&quot;maxOutputTokens&quot;:8192,&quot;maxTokens&quot;:131072,&quot;supportedInputModalities&quot;:[&quot;text&quot;,&quot;image&quot;],&quot;supportedOutputModalities&quot;:[&quot;text&quot;]},&quot;availablePaths&quot;:[{&quot;path&quot;:&quot;/v1/chat/completions&quot;,&quot;type&quot;:&quot;OpenAICompatible&quot;}],&quot;updateTime&quot;:&quot;2026-07-14 18:30:00&quot;}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateAiModelCardResponseBodyData Data { get; set; }
        public class CreateAiModelCardResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of invocation paths supported by the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;path&quot;:&quot;/v1/chat/completions&quot;,&quot;type&quot;:&quot;OpenAICompatible&quot;}]</para>
            /// </summary>
            [NameInMap("availablePaths")]
            [Validation(Required=false)]
            public List<CreateAiModelCardResponseBodyDataAvailablePaths> AvailablePaths { get; set; }
            public class CreateAiModelCardResponseBodyDataAvailablePaths : TeaModel {
                /// <summary>
                /// <para>The model invocation path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/v1/chat/completions</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The protocol type corresponding to the path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OpenAICompatible</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The credit billing information of the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;:&quot;fixed&quot;,&quot;inputCost&quot;:1.5,&quot;outputCost&quot;:3,&quot;cacheCost&quot;:0.5}</para>
            /// </summary>
            [NameInMap("credit")]
            [Validation(Required=false)]
            public CreateAiModelCardResponseBodyDataCredit Credit { get; set; }
            public class CreateAiModelCardResponseBodyDataCredit : TeaModel {
                /// <summary>
                /// <para>The cache hit token cost, in Credits per million tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.5</para>
                /// </summary>
                [NameInMap("cacheCost")]
                [Validation(Required=false)]
                public float? CacheCost { get; set; }

                /// <summary>
                /// <para>The input token cost, in Credits per million tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.5</para>
                /// </summary>
                [NameInMap("inputCost")]
                [Validation(Required=false)]
                public float? InputCost { get; set; }

                /// <summary>
                /// <para>The output token cost, in Credits per million tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("outputCost")]
                [Validation(Required=false)]
                public float? OutputCost { get; set; }

                /// <summary>
                /// <para>The billing type. The current value is fixed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fixed</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The model feature switches.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;functionCalling&quot;:true,&quot;toolChoice&quot;:true}</para>
            /// </summary>
            [NameInMap("features")]
            [Validation(Required=false)]
            public Dictionary<string, object> Features { get; set; }

            /// <summary>
            /// <para>The instance ID of the AI gateway to which the model card belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-8c13d2b4f8a1</para>
            /// </summary>
            [NameInMap("gatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>The token limits and input and output modality information of the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;maxInputTokens&quot;:131072,&quot;maxOutputTokens&quot;:8192,&quot;maxTokens&quot;:131072,&quot;supportedInputModalities&quot;:[&quot;text&quot;,&quot;image&quot;],&quot;supportedOutputModalities&quot;:[&quot;text&quot;]}</para>
            /// </summary>
            [NameInMap("meta")]
            [Validation(Required=false)]
            public CreateAiModelCardResponseBodyDataMeta Meta { get; set; }
            public class CreateAiModelCardResponseBodyDataMeta : TeaModel {
                /// <summary>
                /// <para>The maximum number of input tokens supported by the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>131072</para>
                /// </summary>
                [NameInMap("maxInputTokens")]
                [Validation(Required=false)]
                public long? MaxInputTokens { get; set; }

                /// <summary>
                /// <para>The maximum number of output tokens supported by the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8192</para>
                /// </summary>
                [NameInMap("maxOutputTokens")]
                [Validation(Required=false)]
                public long? MaxOutputTokens { get; set; }

                /// <summary>
                /// <para>The maximum total number of context tokens supported by the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>131072</para>
                /// </summary>
                [NameInMap("maxTokens")]
                [Validation(Required=false)]
                public long? MaxTokens { get; set; }

                /// <summary>
                /// <para>The custom metering rules for out-of-catalog models. Both mediaTemplate and usageWeights must be configured.</para>
                /// </summary>
                [NameInMap("mediaMetering")]
                [Validation(Required=false)]
                public CreateAiModelCardResponseBodyDataMetaMediaMetering MediaMetering { get; set; }
                public class CreateAiModelCardResponseBodyDataMetaMediaMetering : TeaModel {
                    /// <summary>
                    /// <para>The display name of each metering metric. The key must be consistent with the metric name in dimensions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;pages&quot;:&quot;页数&quot;}</para>
                    /// </summary>
                    [NameInMap("labels")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Labels { get; set; }

                    /// <summary>
                    /// <para>The custom usage extraction rules. Submit a JSON object and retain the original field names and nested structure of the rules. The strategy field specifies the reservation method. The dimensions field defines the actual usage as actual and the on-demand estimated usage as estimate based on metrics. For fixed reservation, use fixed_micros, in millionths of a Credit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;strategy&quot;:&quot;fixed&quot;,&quot;fixed_micros&quot;:1000000,&quot;dimensions&quot;:{&quot;pages&quot;:{&quot;actual&quot;:{&quot;op&quot;:&quot;count&quot;,&quot;path&quot;:&quot;output.pages&quot;}}}}</para>
                    /// </summary>
                    [NameInMap("program")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> Program { get; set; }

                    /// <summary>
                    /// <para>The custom pricing tiers. Omit this parameter if no tiers are defined.</para>
                    /// </summary>
                    [NameInMap("tiers")]
                    [Validation(Required=false)]
                    public List<string> Tiers { get; set; }

                    /// <summary>
                    /// <para>The pricing unit of each metering metric. The key must be consistent with the metric name in dimensions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;pages&quot;:&quot;页&quot;}</para>
                    /// </summary>
                    [NameInMap("units")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Units { get; set; }

                }

                /// <summary>
                /// <para>The standard model name of the same provider reused for out-of-catalog models. Use this parameter together with usageWeights. Omit this parameter for standard models.</para>
                /// 
                /// <b>Example:</b>
                /// <para>wan2.7-image-pro</para>
                /// </summary>
                [NameInMap("mediaTemplate")]
                [Validation(Required=false)]
                public string MediaTemplate { get; set; }

                /// <summary>
                /// <para>The list of input modalities supported by the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;text&quot;,&quot;image&quot;]</para>
                /// </summary>
                [NameInMap("supportedInputModalities")]
                [Validation(Required=false)]
                public List<string> SupportedInputModalities { get; set; }

                /// <summary>
                /// <para>The list of output modalities supported by the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;text&quot;]</para>
                /// </summary>
                [NameInMap("supportedOutputModalities")]
                [Validation(Required=false)]
                public List<string> SupportedOutputModalities { get; set; }

                /// <summary>
                /// <para>The itemized unit prices. The key is the metric name or &quot;metric name:tier&quot;, and the value is an integer from 0 to 1,000,000,000,000, in millionths of a Credit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;output_images&quot;:500000}</para>
                /// </summary>
                [NameInMap("usageWeights")]
                [Validation(Required=false)]
                public Dictionary<string, long?> UsageWeights { get; set; }

            }

            /// <summary>
            /// <para>The model card ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mc-8c13d2b4f8a1</para>
            /// </summary>
            [NameInMap("modelCardId")]
            [Validation(Required=false)]
            public string ModelCardId { get; set; }

            /// <summary>
            /// <para>The model name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen-plus</para>
            /// </summary>
            [NameInMap("modelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <summary>
            /// <para>The identifier of the model provider.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen</para>
            /// </summary>
            [NameInMap("modelProvider")]
            [Validation(Required=false)]
            public string ModelProvider { get; set; }

            /// <summary>
            /// <para>The source of the model card. The current value is user.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The last update time of the model card, in the yyyy-MM-dd HH:mm:ss format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-07-14 18:30:00</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
