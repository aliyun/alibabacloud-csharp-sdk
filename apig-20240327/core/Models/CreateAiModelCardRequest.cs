// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class CreateAiModelCardRequest : TeaModel {
        /// <summary>
        /// <para>The list of API paths supported by the model. Each item must include both path and type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;path&quot;:&quot;/v1/chat/completions&quot;,&quot;type&quot;:&quot;OpenAICompatible&quot;}]</para>
        /// </summary>
        [NameInMap("availablePaths")]
        [Validation(Required=false)]
        public List<CreateAiModelCardRequestAvailablePaths> AvailablePaths { get; set; }
        public class CreateAiModelCardRequestAvailablePaths : TeaModel {
            /// <summary>
            /// <para>The path. The model invocation path, which is up to 2,048 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/v1/chat/completions</para>
            /// </summary>
            [NameInMap("path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>The protocol type corresponding to the path, which is up to 64 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAICompatible</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The credit billing information of the model. Currently, only the fixed type is supported, and the billing unit is Credits per million tokens. If this parameter is not specified, all costs default to 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;type&quot;:&quot;fixed&quot;,&quot;inputCost&quot;:1.5,&quot;outputCost&quot;:3,&quot;cacheCost&quot;:0.5}</para>
        /// </summary>
        [NameInMap("credit")]
        [Validation(Required=false)]
        public CreateAiModelCardRequestCredit Credit { get; set; }
        public class CreateAiModelCardRequestCredit : TeaModel {
            /// <summary>
            /// <para>The cost of cache hit tokens, in Credits per million tokens. The value must be greater than or equal to 0. If this parameter is not specified, the default value is 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.5</para>
            /// </summary>
            [NameInMap("cacheCost")]
            [Validation(Required=false)]
            public float? CacheCost { get; set; }

            /// <summary>
            /// <para>The cost of input tokens, in Credits per million tokens. The value must be greater than or equal to 0. If this parameter is not specified, the default value is 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1.5</para>
            /// </summary>
            [NameInMap("inputCost")]
            [Validation(Required=false)]
            public float? InputCost { get; set; }

            /// <summary>
            /// <para>The cost of output tokens, in Credits per million tokens. The value must be greater than or equal to 0. If this parameter is not specified, the default value is 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("outputCost")]
            [Validation(Required=false)]
            public float? OutputCost { get; set; }

            /// <summary>
            /// <para>The billing type. Currently, only fixed is supported. If this parameter is not specified, the default value is fixed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The model capability switches. The key must be the name of a model capability supported by API Gateway, and the value is a Boolean value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;functionCalling&quot;:true,&quot;toolChoice&quot;:true,&quot;promptCaching&quot;:false}</para>
        /// </summary>
        [NameInMap("features")]
        [Validation(Required=false)]
        public Dictionary<string, object> Features { get; set; }

        /// <summary>
        /// <para>The AI gateway instance ID. The target instance must exist, belong to the current account, and be of the AI gateway type.</para>
        /// <para>This parameter is required.</para>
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
        public CreateAiModelCardRequestMeta Meta { get; set; }
        public class CreateAiModelCardRequestMeta : TeaModel {
            /// <summary>
            /// <para>The maximum number of input tokens supported by the model. The value must be greater than or equal to 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>131072</para>
            /// </summary>
            [NameInMap("maxInputTokens")]
            [Validation(Required=false)]
            public long? MaxInputTokens { get; set; }

            /// <summary>
            /// <para>The maximum number of output tokens supported by the model. The value must be greater than or equal to 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8192</para>
            /// </summary>
            [NameInMap("maxOutputTokens")]
            [Validation(Required=false)]
            public long? MaxOutputTokens { get; set; }

            /// <summary>
            /// <para>The maximum total number of context tokens supported by the model. The value must be greater than or equal to 0.</para>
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
            public CreateAiModelCardRequestMetaMediaMetering MediaMetering { get; set; }
            public class CreateAiModelCardRequestMetaMediaMetering : TeaModel {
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
            /// <para>The list of input modalities supported by the model. The list can contain up to 16 items, and each item cannot be empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;text&quot;,&quot;image&quot;]</para>
            /// </summary>
            [NameInMap("supportedInputModalities")]
            [Validation(Required=false)]
            public List<string> SupportedInputModalities { get; set; }

            /// <summary>
            /// <para>The list of output modalities supported by the model. The list can contain up to 16 items, and each item cannot be empty.</para>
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
        /// <para>The model name. The model name must be unique within the same AI gateway instance and model provider, and be up to 256 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-plus</para>
        /// </summary>
        [NameInMap("modelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>The identifier of the model provider. It must reference an existing model provider in the target AI gateway instance and be up to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen</para>
        /// </summary>
        [NameInMap("modelProvider")]
        [Validation(Required=false)]
        public string ModelProvider { get; set; }

    }

}
