// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateModelConnectionRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateModelConnectionRequestBody Body { get; set; }
        public class UpdateModelConnectionRequestBody : TeaModel {
            /// <summary>
            /// <para>The list of API keys used to access the upstream model service. The list must contain at least one non-empty value. When submitted, the provided list completely replaces all existing keys. If omitted or set to null, the original key list is retained.</para>
            /// </summary>
            [NameInMap("apiKeys")]
            [Validation(Required=false)]
            public List<string> ApiKeys { get; set; }

            /// <summary>
            /// <para>The description of the model connection. The maximum length is 255 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>description</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The absolute HTTP or HTTPS URL of the upstream model service. The maximum length is 1,024 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://dashscope.aliyuncs.com/compatible-mode/v1">https://dashscope.aliyuncs.com/compatible-mode/v1</a></para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The model governance configurations. Only the policies provided in this request are updated. Omitted policies remain unchanged. The enabled parameter of each policy controls whether the policy is enabled or disabled. When config is provided, it completely replaces the parameters of the policy.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("governance")]
            [Validation(Required=false)]
            public UpdateModelConnectionRequestBodyGovernance Governance { get; set; }
            public class UpdateModelConnectionRequestBodyGovernance : TeaModel {
                /// <summary>
                /// <para>The fallback model configuration.</para>
                /// </summary>
                [NameInMap("fallback")]
                [Validation(Required=false)]
                public UpdateModelConnectionRequestBodyGovernanceFallback Fallback { get; set; }
                public class UpdateModelConnectionRequestBodyGovernanceFallback : TeaModel {
                    /// <summary>
                    /// <para>The fallback parameters. When provided, the parameters completely replace the existing ones. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public UpdateModelConnectionRequestBodyGovernanceFallbackConfig Config { get; set; }
                    public class UpdateModelConnectionRequestBodyGovernanceFallbackConfig : TeaModel {
                        /// <summary>
                        /// <para>The fallback target. A value of null clears the target but retains the switch status.</para>
                        /// 
                        /// <b>if can be null:</b>
                        /// <c>true</c>
                        /// </summary>
                        [NameInMap("target")]
                        [Validation(Required=false)]
                        public UpdateModelConnectionRequestBodyGovernanceFallbackConfigTarget Target { get; set; }
                        public class UpdateModelConnectionRequestBodyGovernanceFallbackConfigTarget : TeaModel {
                            /// <summary>
                            /// <para>The ID of the fallback connection in the same workspace.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>mc-2</para>
                            /// </summary>
                            [NameInMap("connectionId")]
                            [Validation(Required=false)]
                            public string ConnectionId { get; set; }

                            /// <summary>
                            /// <para>The model ID in the fallback connection.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>model-1</para>
                            /// </summary>
                            [NameInMap("modelId")]
                            [Validation(Required=false)]
                            public string ModelId { get; set; }

                        }

                        /// <summary>
                        /// <para>The trigger scope. UPSTREAM_ONLY indicates upstream errors only. GATEWAY_AND_UPSTREAM indicates both gateway and upstream errors.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>UPSTREAM_ONLY</para>
                        /// </summary>
                        [NameInMap("triggerScope")]
                        [Validation(Required=false)]
                        public string TriggerScope { get; set; }

                    }

                    /// <summary>
                    /// <para>Specifies whether the fallback policy is enabled. If disabled, the parameters are retained. If enabled and the target is empty, the fallback is not executed.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

                /// <summary>
                /// <para>The basic retry configuration.</para>
                /// </summary>
                [NameInMap("retry")]
                [Validation(Required=false)]
                public UpdateModelConnectionRequestBodyGovernanceRetry Retry { get; set; }
                public class UpdateModelConnectionRequestBodyGovernanceRetry : TeaModel {
                    /// <summary>
                    /// <para>The basic retry parameters. When provided, the parameters completely replace the existing ones. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public UpdateModelConnectionRequestBodyGovernanceRetryConfig Config { get; set; }
                    public class UpdateModelConnectionRequestBodyGovernanceRetryConfig : TeaModel {
                        /// <summary>
                        /// <para>The maximum number of retries. Valid values: 1 to 10. This number does not include the initial call.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("maxRetries")]
                        [Validation(Required=false)]
                        public int? MaxRetries { get; set; }

                    }

                    /// <summary>
                    /// <para>Specifies whether the timeout policy is enabled. If this parameter is missing, the original value is retained.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

                /// <summary>
                /// <para>The request timeout configuration.</para>
                /// </summary>
                [NameInMap("timeout")]
                [Validation(Required=false)]
                public UpdateModelConnectionRequestBodyGovernanceTimeout Timeout { get; set; }
                public class UpdateModelConnectionRequestBodyGovernanceTimeout : TeaModel {
                    /// <summary>
                    /// <para>The request timeout parameters. When provided, the parameters completely replace the existing ones. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public UpdateModelConnectionRequestBodyGovernanceTimeoutConfig Config { get; set; }
                    public class UpdateModelConnectionRequestBodyGovernanceTimeoutConfig : TeaModel {
                        /// <summary>
                        /// <para>The timeout period in seconds. The value must be a non-negative integer. A value of 0 indicates no limit.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>60</para>
                        /// </summary>
                        [NameInMap("seconds")]
                        [Validation(Required=false)]
                        public int? Seconds { get; set; }

                    }

                    /// <summary>
                    /// <para>Specifies whether the timeout policy is enabled. If this parameter is missing, the original value is retained.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

            }

            /// <summary>
            /// <para>The name of the model connection. The length is 1 to 128 non-whitespace characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>name</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The model invoke protocol. Currently, only OpenAI/v1 is supported. If the Settings are not provided during model creation for the connection, this default value is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAI/v1</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The model provider type. You can query predefined providers by calling <a href="https://api.aliyun.com/document/AgentCore/2026-08-04/ListPredefinedModelProviders">ListPredefinedModelProviders</a>. Custom, anthropic, and gemini are also supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen</para>
            /// </summary>
            [NameInMap("providerType")]
            [Validation(Required=false)]
            public string ProviderType { get; set; }

        }

        /// <summary>
        /// <para>The client token used for idempotence. This parameter is not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>client-token-1</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
