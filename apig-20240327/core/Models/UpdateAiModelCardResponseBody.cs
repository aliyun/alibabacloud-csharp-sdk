// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateAiModelCardResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code. Ok is returned if the request succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateAiModelCardResponseBodyData Data { get; set; }
        public class UpdateAiModelCardResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of invocation paths supported by the model. Each item includes both path and type.</para>
            /// </summary>
            [NameInMap("availablePaths")]
            [Validation(Required=false)]
            public List<UpdateAiModelCardResponseBodyDataAvailablePaths> AvailablePaths { get; set; }
            public class UpdateAiModelCardResponseBodyDataAvailablePaths : TeaModel {
                /// <summary>
                /// <para>The model invocation path, up to 2,048 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/v1/chat/completions</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The protocol type corresponding to the path, up to 64 characters in length.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OpenAICompatible</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The credit billing information for the model. The unit is Credits per million tokens.</para>
            /// </summary>
            [NameInMap("credit")]
            [Validation(Required=false)]
            public UpdateAiModelCardResponseBodyDataCredit Credit { get; set; }
            public class UpdateAiModelCardResponseBodyDataCredit : TeaModel {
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
                /// <para>The billing type. Currently, only fixed is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fixed</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The model capability switches. The key is the name of a model capability supported by the API gateway, and the value is a Boolean value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;functionCalling&quot;:true,&quot;toolChoice&quot;:true}</para>
            /// </summary>
            [NameInMap("features")]
            [Validation(Required=false)]
            public Dictionary<string, object> Features { get; set; }

            /// <summary>
            /// <para>The ID of the AI gateway instance to which the model card belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-8c13d2b4f8a1</para>
            /// </summary>
            [NameInMap("gatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>The token limits and input and output modality information of the model.</para>
            /// </summary>
            [NameInMap("meta")]
            [Validation(Required=false)]
            public UpdateAiModelCardResponseBodyDataMeta Meta { get; set; }
            public class UpdateAiModelCardResponseBodyDataMeta : TeaModel {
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
                public UpdateAiModelCardResponseBodyDataMetaMediaMetering MediaMetering { get; set; }
                public class UpdateAiModelCardResponseBodyDataMetaMediaMetering : TeaModel {
                    /// <summary>
                    /// <para>The display name of each metering metric. The keys must match the metric names in dimensions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;pages&quot;:&quot;页数&quot;}</para>
                    /// </summary>
                    [NameInMap("labels")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Labels { get; set; }

                    /// <summary>
                    /// <para>The JSON object submitted to retain the original field names and nested structure of the rules. strategy specifies the reservation method, and dimensions defines the actual usage actual and the on-demand estimated usage estimate by metric. For fixed reservation, use fixed_micros, in millionths of a credit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;strategy&quot;:&quot;fixed&quot;,&quot;fixed_micros&quot;:1000000,&quot;dimensions&quot;:{&quot;pages&quot;:{&quot;actual&quot;:{&quot;op&quot;:&quot;count&quot;,&quot;path&quot;:&quot;output.pages&quot;}}}}</para>
                    /// </summary>
                    [NameInMap("program")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> Program { get; set; }

                    /// <summary>
                    /// <para>The custom pricing tiers. Omit this field if no tiers are used.</para>
                    /// </summary>
                    [NameInMap("tiers")]
                    [Validation(Required=false)]
                    public List<string> Tiers { get; set; }

                    /// <summary>
                    /// <para>The billing unit of each metering metric. The keys must match the metric names in dimensions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;pages&quot;:&quot;页&quot;}</para>
                    /// </summary>
                    [NameInMap("units")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Units { get; set; }

                }

                /// <summary>
                /// <para>The standard model name from the same provider reused for out-of-catalog models. Use it together with usageWeights. Omit this field for standard models.</para>
                /// 
                /// <b>Example:</b>
                /// <para>wan2.7-image-pro</para>
                /// </summary>
                [NameInMap("mediaTemplate")]
                [Validation(Required=false)]
                public string MediaTemplate { get; set; }

                /// <summary>
                /// <para>The list of input modalities supported by the model. It can contain up to 16 items, and each item cannot be empty.</para>
                /// </summary>
                [NameInMap("supportedInputModalities")]
                [Validation(Required=false)]
                public List<string> SupportedInputModalities { get; set; }

                /// <summary>
                /// <para>The list of output modalities supported by the model. It can contain up to 16 items, and each item cannot be empty.</para>
                /// </summary>
                [NameInMap("supportedOutputModalities")]
                [Validation(Required=false)]
                public List<string> SupportedOutputModalities { get; set; }

                /// <summary>
                /// <para>The itemized unit prices. The key is the metric name or metric name:tier, and the value is an integer from 0 to 1000000000000, in millionths of a credit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;output_images&quot;:500000}</para>
                /// </summary>
                [NameInMap("usageWeights")]
                [Validation(Required=false)]
                public Dictionary<string, long?> UsageWeights { get; set; }

            }

            /// <summary>
            /// <para>The model card ID. The ID is generated by the system and starts with mc-.</para>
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
            /// <para>The source of the model card. The value user is returned for instance-level model cards.</para>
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
        /// <para>The response message. success is returned if the request succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID. The ID is generated by the system to locate the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
