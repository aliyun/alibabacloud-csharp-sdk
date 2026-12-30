// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class CreateAiModelSourceModelRequest : TeaModel {
        /// <summary>
        /// <para>The protocols and invocation paths supported by the model.</para>
        /// </summary>
        [NameInMap("availablePaths")]
        [Validation(Required=false)]
        public List<CreateAiModelSourceModelRequestAvailablePaths> AvailablePaths { get; set; }
        public class CreateAiModelSourceModelRequestAvailablePaths : TeaModel {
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
            /// <para>The invocation path of the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>/v1/chat/completions</para>
            /// </summary>
            [NameInMap("path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>The protocol type used by the invocation path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAI/v1</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The credit pricing configuration for the model.</para>
        /// </summary>
        [NameInMap("credit")]
        [Validation(Required=false)]
        public CreateAiModelSourceModelRequestCredit Credit { get; set; }
        public class CreateAiModelSourceModelRequestCredit : TeaModel {
            /// <summary>
            /// <para>The number of credits per million cached input tokens. The value must be a non-negative number. A value of 0 indicates that cached input is free of charge.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.1</para>
            /// </summary>
            [NameInMap("cacheCost")]
            [Validation(Required=false)]
            public float? CacheCost { get; set; }

            /// <summary>
            /// <para>The number of credits per million input tokens. The value must be a non-negative number. A value of 0 indicates that the input is free of charge.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("inputCost")]
            [Validation(Required=false)]
            public float? InputCost { get; set; }

            /// <summary>
            /// <para>The number of credits per million output tokens. The value must be a non-negative number. A value of 0 indicates that the output is free of charge.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("outputCost")]
            [Validation(Required=false)]
            public float? OutputCost { get; set; }

            /// <summary>
            /// <para>The pricing method. Valid values: fixed (fixed credit pricing).</para>
            /// 
            /// <b>Example:</b>
            /// <para>fixed</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The endpoint schema version. If this parameter is left empty or set to 1, the original rules are used. If this parameter is set to 2, the confirmed invocation method is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("endpointSchemaVersion")]
        [Validation(Required=false)]
        public int? EndpointSchemaVersion { get; set; }

        /// <summary>
        /// <para>The confirmation basis returned in the preview after binding the model source. Submit this parameter together with the complete endpoint list when using the new schema.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c3a9ef417bd28e6081f502db7a3649eaf2b804cd93a16f7e48d5b03cb7926ef1</para>
        /// </summary>
        [NameInMap("expectedEndpointBasis")]
        [Validation(Required=false)]
        public string ExpectedEndpointBasis { get; set; }

        /// <summary>
        /// <para>The set of capabilities declared for the model. The key is the capability name, and the value indicates whether the capability is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;nativeStreaming&quot;:true}</para>
        /// </summary>
        [NameInMap("features")]
        [Validation(Required=false)]
        public Dictionary<string, object> Features { get; set; }

        /// <summary>
        /// <para>The token limits and input and output modality information of the model.</para>
        /// </summary>
        [NameInMap("meta")]
        [Validation(Required=false)]
        public CreateAiModelSourceModelRequestMeta Meta { get; set; }
        public class CreateAiModelSourceModelRequestMeta : TeaModel {
            /// <summary>
            /// <para>The maximum number of input tokens supported by the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32768</para>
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
            /// <para>The maximum number of context tokens supported by the model.</para>
            /// 
            /// <b>Example:</b>
            /// <para>40960</para>
            /// </summary>
            [NameInMap("maxTokens")]
            [Validation(Required=false)]
            public long? MaxTokens { get; set; }

            /// <summary>
            /// <para>The custom metering rules for non-catalog models. Both mediaTemplate and usageWeights must be configured.</para>
            /// </summary>
            [NameInMap("mediaMetering")]
            [Validation(Required=false)]
            public CreateAiModelSourceModelRequestMetaMediaMetering MediaMetering { get; set; }
            public class CreateAiModelSourceModelRequestMetaMediaMetering : TeaModel {
                /// <summary>
                /// <para>The display name of each metering metric. The key must match the metric name in dimensions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;pages&quot;:&quot;页数&quot;}</para>
                /// </summary>
                [NameInMap("labels")]
                [Validation(Required=false)]
                public Dictionary<string, string> Labels { get; set; }

                /// <summary>
                /// <para>Submit a JSON object and retain the original field names and nested structure of the rules. strategy specifies the pre-authorization method. dimensions defines the actual usage actual and the on-demand estimated usage estimate by metric. For fixed pre-authorization, use fixed_micros, in microcredits.</para>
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
                /// <para>The pricing unit of each metering metric. The key must match the metric name in dimensions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;pages&quot;:&quot;页&quot;}</para>
                /// </summary>
                [NameInMap("units")]
                [Validation(Required=false)]
                public Dictionary<string, string> Units { get; set; }

            }

            /// <summary>
            /// <para>The standard model name from the same provider reused for non-catalog models. Use this parameter together with usageWeights. Omit this parameter for standard models.</para>
            /// 
            /// <b>Example:</b>
            /// <para>wan2.7-image-pro</para>
            /// </summary>
            [NameInMap("mediaTemplate")]
            [Validation(Required=false)]
            public string MediaTemplate { get; set; }

            /// <summary>
            /// <para>The input modalities supported by the model.</para>
            /// </summary>
            [NameInMap("supportedInputModalities")]
            [Validation(Required=false)]
            public List<string> SupportedInputModalities { get; set; }

            /// <summary>
            /// <para>The output modalities supported by the model.</para>
            /// </summary>
            [NameInMap("supportedOutputModalities")]
            [Validation(Required=false)]
            public List<string> SupportedOutputModalities { get; set; }

            /// <summary>
            /// <para>The itemized unit prices. The key is the metric name or &quot;metric name:tier&quot;, and the value is an integer from 0 to 1000000000000, in microcredits.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;output_images&quot;:500000}</para>
            /// </summary>
            [NameInMap("usageWeights")]
            [Validation(Required=false)]
            public Dictionary<string, long?> UsageWeights { get; set; }

        }

        /// <summary>
        /// <para>The actual model name used by the upstream service.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>qwen-plus</para>
        /// </summary>
        [NameInMap("modelName")]
        [Validation(Required=false)]
        public string ModelName { get; set; }

        /// <summary>
        /// <para>The model source ID. Use the modelSourceId returned by CreateAiModelSource.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ms-d00000000000000000000</para>
        /// </summary>
        [NameInMap("modelSourceId")]
        [Validation(Required=false)]
        public string ModelSourceId { get; set; }

        /// <summary>
        /// <para>The idempotency token generated by the caller to identify the same creation or retry operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b1907ca4-952c-4c5f-8d1f-0aa6ae339c96</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
