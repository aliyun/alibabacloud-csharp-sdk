// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListLlmTemplatesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of returned data objects.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListLlmTemplatesResponseBodyData> Data { get; set; }
        public class ListLlmTemplatesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>When querying by model group, only wuying-plan returns capability codes consistent with the model catalog. An empty array is returned if no matching capabilities are found, and the field is omitted if no model pool data is matched.</para>
            /// </summary>
            [NameInMap("Capabilities")]
            [Validation(Required=false)]
            public List<string> Capabilities { get; set; }

            /// <summary>
            /// <para>The model configuration JSON object.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{
            ///     &quot;id&quot;: &quot;qwen3.6-plus&quot;,
            ///     &quot;cost&quot;: {
            ///         &quot;input&quot;: 0,
            ///         &quot;output&quot;: 0,
            ///         &quot;cacheRead&quot;: 0,
            ///         &quot;cacheWrite&quot;: 0
            ///     },
            ///     &quot;name&quot;: &quot;Qwen3.6-Plus&quot;,
            ///     &quot;input&quot;: [&quot;image&quot;, &quot;text&quot;],
            ///     &quot;compat&quot;: {
            ///         &quot;supportsUsageInStreaming&quot;: true
            ///     },
            ///     &quot;maxTokens&quot;: 65536,
            ///     &quot;reasoning&quot;: false,
            ///     &quot;contextWindow&quot;: 1000000
            /// }</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The credit consumption multiplier. If this field is empty, the model does not participate in credit billing.</para>
            /// </summary>
            [NameInMap("CreditMultiplier")]
            [Validation(Required=false)]
            public ListLlmTemplatesResponseBodyDataCreditMultiplier CreditMultiplier { get; set; }
            public class ListLlmTemplatesResponseBodyDataCreditMultiplier : TeaModel {
                /// <summary>
                /// <para>The upper limit of the multiplier. If this field is empty, there is no upper limit. For example, if Min is 1 and Max is empty, it is displayed as starting from 1x.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Max")]
                [Validation(Required=false)]
                public float? Max { get; set; }

                /// <summary>
                /// <para>The lower limit of the multiplier. When this value is equal to the maximum multiplier, it is a fixed multiplier. For example, if Min and Max are both 2, it is displayed as 2x.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("Min")]
                [Validation(Required=false)]
                public float? Min { get; set; }

            }

            /// <summary>
            /// <para>The template description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen Plus series models</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The list of model features, such as function-calling, web-search, and structured-outputs.</para>
            /// </summary>
            [NameInMap("Features")]
            [Validation(Required=false)]
            public List<string> Features { get; set; }

            /// <summary>
            /// <para>The inference metadata, including request and response modalities.</para>
            /// </summary>
            [NameInMap("InferenceMetadata")]
            [Validation(Required=false)]
            public ListLlmTemplatesResponseBodyDataInferenceMetadata InferenceMetadata { get; set; }
            public class ListLlmTemplatesResponseBodyDataInferenceMetadata : TeaModel {
                /// <summary>
                /// <para>The list of request modalities, such as Text, Image, and Audio.</para>
                /// </summary>
                [NameInMap("RequestModality")]
                [Validation(Required=false)]
                public List<string> RequestModality { get; set; }

                /// <summary>
                /// <para>The list of response modalities, such as Text, Image, and Audio.</para>
                /// </summary>
                [NameInMap("ResponseModality")]
                [Validation(Required=false)]
                public List<string> ResponseModality { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether the model is the default model in the associated model group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsDefaultModel")]
            [Validation(Required=false)]
            public bool? IsDefaultModel { get; set; }

            /// <summary>
            /// <para>The model code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen3.6-plus</para>
            /// </summary>
            [NameInMap("LlmCode")]
            [Validation(Required=false)]
            public string LlmCode { get; set; }

            /// <summary>
            /// <para>The model template ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>llmt-xxxx</para>
            /// </summary>
            [NameInMap("LlmTemplateId")]
            [Validation(Required=false)]
            public string LlmTemplateId { get; set; }

            /// <summary>
            /// <para>The model information, such as the context window size and the maximum number of input/output tokens.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;contextWindow&quot;:1000000,&quot;maxInputTokens&quot;:1048576,&quot;maxOutputTokens&quot;:1048576,&quot;maxReasoningTokens&quot;:1048576,&quot;reasoningMaxInputTokens&quot;:1048576,&quot;reasoningMaxOutputTokens&quot;:1048576}</para>
            /// </summary>
            [NameInMap("ModelInfo")]
            [Validation(Required=false)]
            public Dictionary<string, object> ModelInfo { get; set; }

            /// <summary>
            /// <para>The template name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Qwen3.6-Plus</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of pricing information.</para>
            /// </summary>
            [NameInMap("Prices")]
            [Validation(Required=false)]
            public List<ListLlmTemplatesResponseBodyDataPrices> Prices { get; set; }
            public class ListLlmTemplatesResponseBodyDataPrices : TeaModel {
                /// <summary>
                /// <para>The list of prices within the range.</para>
                /// </summary>
                [NameInMap("Prices")]
                [Validation(Required=false)]
                public List<ListLlmTemplatesResponseBodyDataPricesPrices> Prices { get; set; }
                public class ListLlmTemplatesResponseBodyDataPricesPrices : TeaModel {
                    /// <summary>
                    /// <para>The price in string format, such as 0.2.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20</para>
                    /// </summary>
                    [NameInMap("Price")]
                    [Validation(Required=false)]
                    public string Price { get; set; }

                    /// <summary>
                    /// <para>The name of the price, such as input, output, or image generation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Input</para>
                    /// </summary>
                    [NameInMap("PriceName")]
                    [Validation(Required=false)]
                    public string PriceName { get; set; }

                    /// <summary>
                    /// <para>The price unit, such as per image or per 1,000 tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>per million tokens</para>
                    /// </summary>
                    [NameInMap("PriceUnit")]
                    [Validation(Required=false)]
                    public string PriceUnit { get; set; }

                }

                /// <summary>
                /// <para>The name of the range, such as Default or 0-1M tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Default</para>
                /// </summary>
                [NameInMap("RangeName")]
                [Validation(Required=false)]
                public string RangeName { get; set; }

            }

            /// <summary>
            /// <para>The ID of the parent model provider template.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mpt-xxxx</para>
            /// </summary>
            [NameInMap("ProviderTemplateId")]
            [Validation(Required=false)]
            public string ProviderTemplateId { get; set; }

            /// <summary>
            /// <para>The time when the model was published. The time follows the ISO 8601 standard, such as 2026-03-04T06:25:17.000+00:00.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-03-04T06:25:17.000+00:00</para>
            /// </summary>
            [NameInMap("PublishedTime")]
            [Validation(Required=false)]
            public string PublishedTime { get; set; }

            /// <summary>
            /// <para>The authorization scope of the associated model group. This field is returned only when SmartModel is set to true. Valid values: ALL_USER (all users), USER_MIXED (specified users and user groups), and RESOURCE_MIXED (specified resources).</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALL_USER</para>
            /// </summary>
            [NameInMap("RefScope")]
            [Validation(Required=false)]
            public string RefScope { get; set; }

            /// <summary>
            /// <para>The number of route policies configured for the model tier. This field is returned only when SmartModel is set to true. If no policies are configured for the tier, 0 is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RoutePolicyCount")]
            [Validation(Required=false)]
            public int? RoutePolicyCount { get; set; }

            /// <summary>
            /// <para>The listing status of the model in the associated provider directory when you query common groups by ModelTemplateId. Enabled indicates that the model is listed. Disabled indicates that the model is explicitly delisted. This field is omitted when no authoritative basis is available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Enabled</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The current page number of the query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of query results per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
