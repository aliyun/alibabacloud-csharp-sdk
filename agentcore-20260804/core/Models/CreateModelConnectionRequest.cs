// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateModelConnectionRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateModelConnectionRequestBody Body { get; set; }
        public class CreateModelConnectionRequestBody : TeaModel {
            /// <summary>
            /// <para>The list of API keys used to access the upstream model service. The list must contain at least one non-empty value.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("apiKeys")]
            [Validation(Required=false)]
            public List<string> ApiKeys { get; set; }

            /// <summary>
            /// <para>The description of the model connection. The description can be up to 255 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>description</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The absolute HTTP or HTTPS URL of the upstream model service. The URL can be up to 1,024 characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://dashscope.aliyuncs.com/compatible-mode/v1">https://dashscope.aliyuncs.com/compatible-mode/v1</a></para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The model governance configuration. You can configure throttling, request timeout, basic retry, and fallback model policies when you create a connection. Policies that are not provided are not enabled.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("governance")]
            [Validation(Required=false)]
            public CreateModelConnectionRequestBodyGovernance Governance { get; set; }
            public class CreateModelConnectionRequestBodyGovernance : TeaModel {
                /// <summary>
                /// <para>The fallback model configuration.</para>
                /// </summary>
                [NameInMap("fallback")]
                [Validation(Required=false)]
                public CreateModelConnectionRequestBodyGovernanceFallback Fallback { get; set; }
                public class CreateModelConnectionRequestBodyGovernanceFallback : TeaModel {
                    /// <summary>
                    /// <para>The fallback parameters. When this parameter is passed, the entire configuration is replaced. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public CreateModelConnectionRequestBodyGovernanceFallbackConfig Config { get; set; }
                    public class CreateModelConnectionRequestBodyGovernanceFallbackConfig : TeaModel {
                        /// <summary>
                        /// <para>The fallback target. A value of null indicates that the target is cleared, but the switch is retained.</para>
                        /// 
                        /// <b>if can be null:</b>
                        /// <c>true</c>
                        /// </summary>
                        [NameInMap("target")]
                        [Validation(Required=false)]
                        public CreateModelConnectionRequestBodyGovernanceFallbackConfigTarget Target { get; set; }
                        public class CreateModelConnectionRequestBodyGovernanceFallbackConfigTarget : TeaModel {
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
                            /// <para>The ID of the model in the fallback connection.</para>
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
                    /// <para>Specifies whether to enable the feature. If the feature is disabled, the parameters are retained. If the feature is enabled and the target is empty, the fallback is not executed.</para>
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
                public CreateModelConnectionRequestBodyGovernanceRetry Retry { get; set; }
                public class CreateModelConnectionRequestBodyGovernanceRetry : TeaModel {
                    /// <summary>
                    /// <para>The basic retry parameters. When this parameter is passed, the entire configuration is replaced. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public CreateModelConnectionRequestBodyGovernanceRetryConfig Config { get; set; }
                    public class CreateModelConnectionRequestBodyGovernanceRetryConfig : TeaModel {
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
                    /// <para>Specifies whether to enable the feature. If this parameter is missing, the original value is retained.</para>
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
                public CreateModelConnectionRequestBodyGovernanceTimeout Timeout { get; set; }
                public class CreateModelConnectionRequestBodyGovernanceTimeout : TeaModel {
                    /// <summary>
                    /// <para>The request timeout parameters. When this parameter is passed, the entire configuration is replaced. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public CreateModelConnectionRequestBodyGovernanceTimeoutConfig Config { get; set; }
                    public class CreateModelConnectionRequestBodyGovernanceTimeoutConfig : TeaModel {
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
                    /// <para>Specifies whether to enable the feature. If this parameter is missing, the original value is retained.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

            }

            /// <summary>
            /// <para>The name of the model connection. The name must be 1 to 128 non-whitespace characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>name</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The model invoke protocol. Currently, only OpenAI/v1 is supported. If the Settings are not specified during model creation, this default value is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAI/v1</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The model provider type. Predefined providers can be queried by calling <a href="https://api.aliyun.com/document/AgentCore/2026-08-04/ListPredefinedModelProviders">ListPredefinedModelProviders</a>. The custom, anthropic, and gemini types are also supported.</para>
            /// <para>This parameter is required.</para>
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
