// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListModelCardsResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code. Returns OK when the request is successful.</para>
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
            /// <para>The list of available paths for the model card. Each element consists of the path and type members. The API definition does not specify the criteria for determining availability.</para>
            /// </summary>
            [NameInMap("availablePaths")]
            [Validation(Required=false)]
            public List<ListModelCardsResponseBodyDataAvailablePaths> AvailablePaths { get; set; }
            public class ListModelCardsResponseBodyDataAvailablePaths : TeaModel {
                /// <summary>
                /// <para>Specify /v1/chat/completions only when converting to the new Messages format.</para>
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
                /// <para>The type identifier of the available path record. The set of valid values is not declared in the API definition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OpenAICompatible</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The endpoint declaration version. A default value or 1 follows the original rules, and 2 uses the confirmed invocation method.</para>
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
            /// <para>The metadata container of the model card. The API definition in this document declares only the description member.</para>
            /// </summary>
            [NameInMap("meta")]
            [Validation(Required=false)]
            public ListModelCardsResponseBodyDataMeta Meta { get; set; }
            public class ListModelCardsResponseBodyDataMeta : TeaModel {
                /// <summary>
                /// <para>The description text of the model card.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample description text for the model card</para>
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
            /// <para>The pricing information of the model card. This is a key-value pair mapping structure. The set of keys and the billing criteria are not declared in the API definition.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;input&quot;:0.004,&quot;output&quot;:0.012}</para>
            /// </summary>
            [NameInMap("pricing")]
            [Validation(Required=false)]
            [Obsolete]
            public Dictionary<string, object> Pricing { get; set; }

            /// <summary>
            /// <para>The default credits unit price per million tokens, grouped by CNY and USD. The unit price for a new model card is previewed in this currency only when modelCardDualCurrencyPricingEnabled returned by GetGateway is true and modelCardDefaultCurrency is present. Unquoted items are omitted, and 0 indicates free of charge.</para>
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
            /// <para>The list of snapshots for the model card. Array items are mapping structures with undeclared members. The API definition does not specify the snapshot content and generation rules.</para>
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
        /// <para>The response message that describes the request processing result.</para>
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
