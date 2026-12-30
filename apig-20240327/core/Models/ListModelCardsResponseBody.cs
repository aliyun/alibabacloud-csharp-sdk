// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListModelCardsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code. Returns Ok when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data, which contains the list of model cards.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListModelCardsResponseBodyData> Data { get; set; }
        public class ListModelCardsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of availablePaths for the model card. Each element consists of the path and type members. The API definition does not specify the criteria for availability.</para>
            /// </summary>
            [NameInMap("availablePaths")]
            [Validation(Required=false)]
            public List<ListModelCardsResponseBodyDataAvailablePaths> AvailablePaths { get; set; }
            public class ListModelCardsResponseBodyDataAvailablePaths : TeaModel {
                /// <summary>
                /// <para>Specify /v1/chat/completions only during the conversion of new Messages.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/v1/chat/completions</para>
                /// </summary>
                [NameInMap("convertTo")]
                [Validation(Required=false)]
                public string ConvertTo { get; set; }

                /// <summary>
                /// <para>The request path of the API.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/v1/chat/completions</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The type identifier of this availablePaths record. The set of valid values is not declared in the API definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OpenAICompatible</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The endpoint declaration version. A value of default or 1 follows the original rules, and 2 uses the confirmed invocation method.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("endpointSchemaVersion")]
            [Validation(Required=false)]
            public int? EndpointSchemaVersion { get; set; }

            /// <summary>
            /// <para>The feature configuration of the model card. This is a key-value pair mapping structure. The set of keys is not declared in the API definition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;functionCall&quot;:true}</para>
            /// </summary>
            [NameInMap("features")]
            [Validation(Required=false)]
            public Dictionary<string, object> Features { get; set; }

            /// <summary>
            /// <para>The read-only pricing template. Omitted when no matching metering template is found.</para>
            /// </summary>
            [NameInMap("mediaPricing")]
            [Validation(Required=false)]
            public ListModelCardsResponseBodyDataMediaPricing MediaPricing { get; set; }
            public class ListModelCardsResponseBodyDataMediaPricing : TeaModel {
                /// <summary>
                /// <para>Divides the extracted usage by the corresponding divisor to obtain the billable quantity used to calculate credits. The default value is 1.</para>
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
                /// <para>The key is the metric name used when configuring usageWeights, and the value is the usage field path or extraction method.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;output_images&quot;:&quot;image_count&quot;}</para>
                /// </summary>
                [NameInMap("metrics")]
                [Validation(Required=false)]
                public Dictionary<string, string> Metrics { get; set; }

                /// <summary>
                /// <para>Valid values: sync for synchronous, async for asynchronous, and both for both modes. The actual available modes depend on the published endpoints.</para>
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
                /// <para>Billed by the number of generated images</para>
                /// </summary>
                [NameInMap("note")]
                [Validation(Required=false)]
                public string Note { get; set; }

                /// <summary>
                /// <para>The source description of the usage or tiers.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;output_images&quot;:&quot;usage.image_count&quot;}</para>
                /// </summary>
                [NameInMap("sources")]
                [Validation(Required=false)]
                public Dictionary<string, string> Sources { get; set; }

                /// <summary>
                /// <para>When tiers exist, metric name:tier is used as the unit price key, preserving the original case. When no tiers exist, only the metric name is used.</para>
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
            /// <para>The metadata container of the model card. The API definition in this document only declares the description member.</para>
            /// </summary>
            [NameInMap("meta")]
            [Validation(Required=false)]
            public ListModelCardsResponseBodyDataMeta Meta { get; set; }
            public class ListModelCardsResponseBodyDataMeta : TeaModel {
                /// <summary>
                /// <para>The description text of the model card.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample description text for this model card</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

            }

            /// <summary>
            /// <para>The model name, such as qwen-plus.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen-plus</para>
            /// </summary>
            [NameInMap("modelName")]
            [Validation(Required=false)]
            public string ModelName { get; set; }

            /// <term><b>Obsolete</b></term>
            /// 
            /// <summary>
            /// <para>The pricing information of the model card. This is a key-value pair mapping structure. The set of keys and billing criteria are not declared in the API definition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;input&quot;:0.004,&quot;output&quot;:0.012}</para>
            /// </summary>
            [NameInMap("pricing")]
            [Validation(Required=false)]
            [Obsolete]
            public Dictionary<string, object> Pricing { get; set; }

            /// <summary>
            /// <para>The default credits unit price per million tokens, grouped by CNY and USD. The unit price for a new model card is previewed in this currency only when modelCardDualCurrencyPricingEnabled returned by GetGateway is true and modelCardDefaultCurrency is present. Unquoted items are omitted, and 0 indicates free.</para>
            /// </summary>
            [NameInMap("pricingPerMillionTokens")]
            [Validation(Required=false)]
            public Dictionary<string, DataPricingPerMillionTokensValue> PricingPerMillionTokens { get; set; }

            /// <summary>
            /// <para>The model provider identifier corresponding to the model card.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen</para>
            /// </summary>
            [NameInMap("provider")]
            [Validation(Required=false)]
            public string Provider { get; set; }

            /// <summary>
            /// <para>The list of snapshots for the model card. The array items are mapping structures with undeclared members. The API definition does not specify the snapshot content and generation rules.</para>
            /// </summary>
            [NameInMap("snapshots")]
            [Validation(Required=false)]
            public List<Dictionary<string, object>> Snapshots { get; set; }

            /// <summary>
            /// <para>The source identifier of the model card. The set of valid values is not declared in the API definition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>user</para>
            /// </summary>
            [NameInMap("source")]
            [Validation(Required=false)]
            public string Source { get; set; }

        }

        /// <summary>
        /// <para>The response message, used to describe the request processing result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID used to track the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>393E2630-DBE7-5221-AB35-9E740675491A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
