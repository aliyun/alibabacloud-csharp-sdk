// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListAiModelCardsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code. The value Ok is returned if the request is successful.</para>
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
        public ListAiModelCardsResponseBodyData Data { get; set; }
        public class ListAiModelCardsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of model cards.</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<ListAiModelCardsResponseBodyDataItems> Items { get; set; }
            public class ListAiModelCardsResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The list of call paths supported by the model. Each item includes both a path and a type.</para>
                /// </summary>
                [NameInMap("availablePaths")]
                [Validation(Required=false)]
                public List<ListAiModelCardsResponseBodyDataItemsAvailablePaths> AvailablePaths { get; set; }
                public class ListAiModelCardsResponseBodyDataItemsAvailablePaths : TeaModel {
                    /// <summary>
                    /// <para>The model call path, up to 2,048 characters in length.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/v1/chat/completions</para>
                    /// </summary>
                    [NameInMap("path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The protocol type for the path, up to 64 characters in length.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>OpenAICompatible</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The credit billing information of the model. The billing unit is credits per million tokens.</para>
                /// </summary>
                [NameInMap("credit")]
                [Validation(Required=false)]
                public ListAiModelCardsResponseBodyDataItemsCredit Credit { get; set; }
                public class ListAiModelCardsResponseBodyDataItemsCredit : TeaModel {
                    /// <summary>
                    /// <para>The cache hit token cost. The unit is credits per million tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.5</para>
                    /// </summary>
                    [NameInMap("cacheCost")]
                    [Validation(Required=false)]
                    public float? CacheCost { get; set; }

                    /// <summary>
                    /// <para>The input token cost. The unit is credits per million tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.5</para>
                    /// </summary>
                    [NameInMap("inputCost")]
                    [Validation(Required=false)]
                    public float? InputCost { get; set; }

                    /// <summary>
                    /// <para>The output token cost. The unit is credits per million tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("outputCost")]
                    [Validation(Required=false)]
                    public float? OutputCost { get; set; }

                    /// <summary>
                    /// <para>The billing type. Only the value fixed is supported.</para>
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
                /// <para>The read-only pricing template. This parameter is omitted if no matching metering template is found.</para>
                /// </summary>
                [NameInMap("mediaPricing")]
                [Validation(Required=false)]
                public ListAiModelCardsResponseBodyDataItemsMediaPricing MediaPricing { get; set; }
                public class ListAiModelCardsResponseBodyDataItemsMediaPricing : TeaModel {
                    /// <summary>
                    /// <para>Divides the extracted usage by the corresponding divisor to obtain the billable quantity used to calculate credits. Default value: 1.</para>
                    /// </summary>
                    [NameInMap("divisors")]
                    [Validation(Required=false)]
                    public Dictionary<string, long?> Divisors { get; set; }

                    /// <summary>
                    /// <para>The model type corresponding to the template. Valid values: image, video, audio, and text.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>image</para>
                    /// </summary>
                    [NameInMap("kind")]
                    [Validation(Required=false)]
                    public string Kind { get; set; }

                    /// <summary>
                    /// <para>The display names of the metrics.</para>
                    /// </summary>
                    [NameInMap("labels")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Labels { get; set; }

                    /// <summary>
                    /// <para>The metering metrics. The key is the metric name used when configuring usageWeights, and the value is the usage field path or extraction method.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;output_images&quot;:&quot;image_count&quot;}</para>
                    /// </summary>
                    [NameInMap("metrics")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Metrics { get; set; }

                    /// <summary>
                    /// <para>The invocation mode. sync indicates synchronous invocation, async indicates asynchronous invocation, and both indicates that the template supports both modes. The actual available modes depend on the published endpoints.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sync</para>
                    /// </summary>
                    [NameInMap("mode")]
                    [Validation(Required=false)]
                    public string Mode { get; set; }

                    /// <summary>
                    /// <para>The template description.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Billed based on the number of generated images</para>
                    /// </summary>
                    [NameInMap("note")]
                    [Validation(Required=false)]
                    public string Note { get; set; }

                    /// <summary>
                    /// <para>The source descriptions of the usage or tiers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;output_images&quot;:&quot;usage.image_count&quot;}</para>
                    /// </summary>
                    [NameInMap("sources")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Sources { get; set; }

                    /// <summary>
                    /// <para>The pricing tiers. If tiers exist, metric name:tier is used as the unit price key, and the original case is retained. If no tiers exist, only the metric name is used.</para>
                    /// </summary>
                    [NameInMap("tiers")]
                    [Validation(Required=false)]
                    public List<string> Tiers { get; set; }

                    /// <summary>
                    /// <para>The pricing units of the metrics.</para>
                    /// </summary>
                    [NameInMap("units")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Units { get; set; }

                }

                /// <summary>
                /// <para>The token limits and the input and output modality information of the model.</para>
                /// </summary>
                [NameInMap("meta")]
                [Validation(Required=false)]
                public ListAiModelCardsResponseBodyDataItemsMeta Meta { get; set; }
                public class ListAiModelCardsResponseBodyDataItemsMeta : TeaModel {
                    /// <summary>
                    /// <para>The maximum number of input tokens supported by the model. The value is greater than or equal to 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>131072</para>
                    /// </summary>
                    [NameInMap("maxInputTokens")]
                    [Validation(Required=false)]
                    public long? MaxInputTokens { get; set; }

                    /// <summary>
                    /// <para>The maximum number of output tokens supported by the model. The value is greater than or equal to 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>8192</para>
                    /// </summary>
                    [NameInMap("maxOutputTokens")]
                    [Validation(Required=false)]
                    public long? MaxOutputTokens { get; set; }

                    /// <summary>
                    /// <para>The maximum total number of context tokens supported by the model. The value is greater than or equal to 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>131072</para>
                    /// </summary>
                    [NameInMap("maxTokens")]
                    [Validation(Required=false)]
                    public long? MaxTokens { get; set; }

                    /// <summary>
                    /// <para>The custom metering rules for out-of-catalog models. You must configure both mediaTemplate and usageWeights.</para>
                    /// </summary>
                    [NameInMap("mediaMetering")]
                    [Validation(Required=false)]
                    public ListAiModelCardsResponseBodyDataItemsMetaMediaMetering MediaMetering { get; set; }
                    public class ListAiModelCardsResponseBodyDataItemsMetaMediaMetering : TeaModel {
                        /// <summary>
                        /// <para>The display name of each metering metric. The key is consistent with the metric name in dimensions.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;pages&quot;:&quot;页数&quot;}</para>
                        /// </summary>
                        [NameInMap("labels")]
                        [Validation(Required=false)]
                        public Dictionary<string, string> Labels { get; set; }

                        /// <summary>
                        /// <para>The JSON object that retains the original field names and nested structure of the rules. The strategy field specifies the reservation method. The dimensions field defines the actual usage actual and the on-demand estimated usage estimate by metric. For fixed reservation, fixed_micros is used. The unit is one millionth of a credit.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>{&quot;strategy&quot;:&quot;fixed&quot;,&quot;fixed_micros&quot;:1000000,&quot;dimensions&quot;:{&quot;pages&quot;:{&quot;actual&quot;:{&quot;op&quot;:&quot;count&quot;,&quot;path&quot;:&quot;output.pages&quot;}}}}</para>
                        /// </summary>
                        [NameInMap("program")]
                        [Validation(Required=false)]
                        public Dictionary<string, object> Program { get; set; }

                        /// <summary>
                        /// <para>The custom pricing tiers. This parameter is omitted if no tiers are configured.</para>
                        /// </summary>
                        [NameInMap("tiers")]
                        [Validation(Required=false)]
                        public List<string> Tiers { get; set; }

                        /// <summary>
                        /// <para>The pricing unit of each metering metric. The key is consistent with the metric name in dimensions.</para>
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
                    /// </summary>
                    [NameInMap("supportedInputModalities")]
                    [Validation(Required=false)]
                    public List<string> SupportedInputModalities { get; set; }

                    /// <summary>
                    /// <para>The list of output modalities supported by the model. The list can contain up to 16 items, and each item cannot be empty.</para>
                    /// </summary>
                    [NameInMap("supportedOutputModalities")]
                    [Validation(Required=false)]
                    public List<string> SupportedOutputModalities { get; set; }

                    /// <summary>
                    /// <para>The itemized unit prices. The key is the metric name or metric name:tier, and the value is an integer from 0 to 1,000,000,000,000. The unit is one millionth of a credit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;output_images&quot;:500000}</para>
                    /// </summary>
                    [NameInMap("usageWeights")]
                    [Validation(Required=false)]
                    public Dictionary<string, long?> UsageWeights { get; set; }

                }

                /// <summary>
                /// <para>The model card ID generated by the system. The ID starts with mc-.</para>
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
                /// <para>The link to the model metadata.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="http://https://dashscope-intl.aliyuncs.com">http://https://dashscope-intl.aliyuncs.com</a></para>
                /// </summary>
                [NameInMap("sourceURL")]
                [Validation(Required=false)]
                public string SourceURL { get; set; }

                /// <summary>
                /// <para>The most recent update time of the model card, in the yyyy-MM-dd HH:mm:ss format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-07-14 18:30:00</para>
                /// </summary>
                [NameInMap("updateTime")]
                [Validation(Required=false)]
                public string UpdateTime { get; set; }

            }

            /// <summary>
            /// <para>The current page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of model cards that match the query conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("totalSize")]
            [Validation(Required=false)]
            public int? TotalSize { get; set; }

        }

        /// <summary>
        /// <para>The response message. The value success is returned if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID generated by the system to trace the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
