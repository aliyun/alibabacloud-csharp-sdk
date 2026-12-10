// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class GetModelConnectionResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. A value of SUCCESS indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The detailed information about the model connection.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetModelConnectionResponseBodyData Data { get; set; }
        public class GetModelConnectionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of API keys configured in the model connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("apiKeyCount")]
            [Validation(Required=false)]
            public int? ApiKeyCount { get; set; }

            /// <summary>
            /// <para>The list of API keys used to access the upstream model service. The list must contain at least one non-empty value.</para>
            /// </summary>
            [NameInMap("apiKeys")]
            [Validation(Required=false)]
            public List<string> ApiKeys { get; set; }

            /// <summary>
            /// <para>The model connection ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mc-1</para>
            /// </summary>
            [NameInMap("connectionId")]
            [Validation(Required=false)]
            public string ConnectionId { get; set; }

            /// <summary>
            /// <para>The time when the resource was created. The time follows the RFC 3339 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-09T00:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>Indicates whether access credentials are configured for the model connection.</para>
            /// </summary>
            [NameInMap("credentialConfigured")]
            [Validation(Required=false)]
            public bool? CredentialConfigured { get; set; }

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
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://dashscope.aliyuncs.com/compatible-mode/v1">https://dashscope.aliyuncs.com/compatible-mode/v1</a></para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The current governance configuration saved for the model connection, including rate limiting, request timeout, basic retry, and fallback model policies.</para>
            /// </summary>
            [NameInMap("governance")]
            [Validation(Required=false)]
            public GetModelConnectionResponseBodyDataGovernance Governance { get; set; }
            public class GetModelConnectionResponseBodyDataGovernance : TeaModel {
                /// <summary>
                /// <para>The fallback model configuration.</para>
                /// </summary>
                [NameInMap("fallback")]
                [Validation(Required=false)]
                public GetModelConnectionResponseBodyDataGovernanceFallback Fallback { get; set; }
                public class GetModelConnectionResponseBodyDataGovernanceFallback : TeaModel {
                    /// <summary>
                    /// <para>The fallback parameters. The entire configuration is replaced when this parameter is passed. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public GetModelConnectionResponseBodyDataGovernanceFallbackConfig Config { get; set; }
                    public class GetModelConnectionResponseBodyDataGovernanceFallbackConfig : TeaModel {
                        /// <summary>
                        /// <para>The fallback target. A value of null clears the target but retains the switch.</para>
                        /// 
                        /// <b>if can be null:</b>
                        /// <c>true</c>
                        /// </summary>
                        [NameInMap("target")]
                        [Validation(Required=false)]
                        public GetModelConnectionResponseBodyDataGovernanceFallbackConfigTarget Target { get; set; }
                        public class GetModelConnectionResponseBodyDataGovernanceFallbackConfigTarget : TeaModel {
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
                        /// <para>The trigger scope. Valid values: UPSTREAM_ONLY for upstream errors only, and GATEWAY_AND_UPSTREAM for both gateway and upstream errors.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>UPSTREAM_ONLY</para>
                        /// </summary>
                        [NameInMap("triggerScope")]
                        [Validation(Required=false)]
                        public string TriggerScope { get; set; }

                    }

                    /// <summary>
                    /// <para>The switch. Parameters are retained when the feature is disabled. Fallback is not executed when the feature is enabled and the target is empty.</para>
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
                public GetModelConnectionResponseBodyDataGovernanceRetry Retry { get; set; }
                public class GetModelConnectionResponseBodyDataGovernanceRetry : TeaModel {
                    /// <summary>
                    /// <para>The basic retry parameters. The entire configuration is replaced when this parameter is passed. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public GetModelConnectionResponseBodyDataGovernanceRetryConfig Config { get; set; }
                    public class GetModelConnectionResponseBodyDataGovernanceRetryConfig : TeaModel {
                        /// <summary>
                        /// <para>The number of retries. Valid values: 1 to 10, excluding the initial call.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2</para>
                        /// </summary>
                        [NameInMap("maxRetries")]
                        [Validation(Required=false)]
                        public int? MaxRetries { get; set; }

                    }

                    /// <summary>
                    /// <para>The switch. The original value is retained if this parameter is missing.</para>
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
                public GetModelConnectionResponseBodyDataGovernanceTimeout Timeout { get; set; }
                public class GetModelConnectionResponseBodyDataGovernanceTimeout : TeaModel {
                    /// <summary>
                    /// <para>The request timeout parameters. The entire configuration is replaced when this parameter is passed. Null values are not accepted.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>false</c>
                    /// </summary>
                    [NameInMap("config")]
                    [Validation(Required=false)]
                    public GetModelConnectionResponseBodyDataGovernanceTimeoutConfig Config { get; set; }
                    public class GetModelConnectionResponseBodyDataGovernanceTimeoutConfig : TeaModel {
                        /// <summary>
                        /// <para>The timeout period in seconds. The value must be a non-negative integer. A value of 0 indicates no limit for this item.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>60</para>
                        /// </summary>
                        [NameInMap("seconds")]
                        [Validation(Required=false)]
                        public int? Seconds { get; set; }

                    }

                    /// <summary>
                    /// <para>The switch. The original value is retained if this parameter is missing.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

            }

            /// <summary>
            /// <para>The name of the model connection. The name must be 1 to 128 non-whitespace characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>name</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The protocol to invoke the model. Currently, only OpenAI/v1 is supported. If Settings are not specified during model creation for the connection, this default value is used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OpenAI/v1</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>The model provider type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen</para>
            /// </summary>
            [NameInMap("providerType")]
            [Validation(Required=false)]
            public string ProviderType { get; set; }

            /// <summary>
            /// <para>The region ID of the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The resource status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The failure summary returned when the model connection fails to be published or when deletion fails but the connection remains in the Deleting state. This field is empty for other states.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GatewayOperationException</para>
            /// </summary>
            [NameInMap("statusReason")]
            [Validation(Required=false)]
            public string StatusReason { get; set; }

            /// <summary>
            /// <para>The time when the resource was last updated. The time follows the RFC 3339 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-09T00:00:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>The workspace ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-1</para>
            /// </summary>
            [NameInMap("workspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request processing result message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request-1</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request succeeded.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
