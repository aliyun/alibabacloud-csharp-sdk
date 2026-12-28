// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateManagedAgentRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateManagedAgentRequestBody Body { get; set; }
        public class CreateManagedAgentRequestBody : TeaModel {
            /// <summary>
            /// <para>The inbound access mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>API_KEY</para>
            /// </summary>
            [NameInMap("accessMode")]
            [Validation(Required=false)]
            public string AccessMode { get; set; }

            /// <summary>
            /// <para>The user access scope.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ALL</para>
            /// </summary>
            [NameInMap("accessScope")]
            [Validation(Required=false)]
            public string AccessScope { get; set; }

            /// <summary>
            /// <para>The NAS storage mount configuration. Currently, only the AgenticFS type is supported, which is used to mount file directories from access points to agent runtime instances. This is a list of AgenticFS directory mounts. The total number of AgenticFS and OSS mounts cannot exceed 10. If omitted or set to an empty array [] during creation, no mounts are configured. If omitted during an update, the existing mounts are retained. If set to an empty array [] during an update, the mounts are cleared. Null values are not accepted.</para>
            /// </summary>
            [NameInMap("agenticFsMounts")]
            [Validation(Required=false)]
            public List<CreateManagedAgentRequestBodyAgenticFsMounts> AgenticFsMounts { get; set; }
            public class CreateManagedAgentRequestBodyAgenticFsMounts : TeaModel {
                /// <summary>
                /// <para>The ID of the NAS access point. This field is optional and must be provided in pairs with fileSystemId. It must correspond to the server and is used for display during editing and RAM authorization.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ap-0123456789abcdef0</para>
                /// </summary>
                [NameInMap("accessPointId")]
                [Validation(Required=false)]
                public string AccessPointId { get; set; }

                /// <summary>
                /// <para>The ID of the NAS file system. This field is optional and must be provided in pairs with accessPointId. It must correspond to the server and is used for display during editing and RAM authorization.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0123456789</para>
                /// </summary>
                [NameInMap("fileSystemId")]
                [Validation(Required=false)]
                public string FileSystemId { get; set; }

                /// <summary>
                /// <para>The absolute mount path in the container, such as /data/train. Mount targets must not be duplicated or form parent-child overrides, and must avoid platform-reserved directories.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/mnt/agenticfs/data</para>
                /// </summary>
                [NameInMap("mountPath")]
                [Validation(Required=false)]
                public string MountPath { get; set; }

                /// <summary>
                /// <para>The existing non-empty relative directory under the access point. This field is required and validated by the backend for each mount item. Root directories, absolute paths, and parent directory segments are not allowed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>workspace/data</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>Specifies whether to mount the directory in read-only mode. If omitted, the default value is false. This does not apply a read-only policy to the RAM role.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("readOnly")]
                [Validation(Required=false)]
                public bool? ReadOnly { get; set; }

                /// <summary>
                /// <para>The domain name of the access point. This field is required and validated by the backend for each mount item. Do not include the protocol, port, or path. Use the DomainName value from the NAS ListAccessPoints response.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ap-0123456789abcdef0.0123456789-vlm36.cn-hangzhou.nas.aliyuncs.com</para>
                /// </summary>
                [NameInMap("server")]
                [Validation(Required=false)]
                public string Server { get; set; }

            }

            /// <summary>
            /// <para>The context resource configuration.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("contextConfiguration")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyContextConfiguration ContextConfiguration { get; set; }
            public class CreateManagedAgentRequestBodyContextConfiguration : TeaModel {
                /// <summary>
                /// <para>The context resource selection.</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>false</c>
                /// </summary>
                [NameInMap("bindings")]
                [Validation(Required=false)]
                public List<CreateManagedAgentRequestBodyContextConfigurationBindings> Bindings { get; set; }
                public class CreateManagedAgentRequestBodyContextConfigurationBindings : TeaModel {
                    /// <summary>
                    /// <para>The ID of the context resource in the current workspace.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>kb-example</para>
                    /// </summary>
                    [NameInMap("resourceId")]
                    [Validation(Required=false)]
                    public string ResourceId { get; set; }

                    /// <summary>
                    /// <para>The context resource type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>KNOWLEDGE_BASE</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether to enable context resources.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>false</c>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

            /// <summary>
            /// <para>The initial elastic policy for the default endpoint.</para>
            /// </summary>
            [NameInMap("defaultEndpointElasticityPolicy")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicy DefaultEndpointElasticityPolicy { get; set; }
            public class CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicy : TeaModel {
                /// <summary>
                /// <para>The dynamic policy configurations.</para>
                /// </summary>
                [NameInMap("dynamicPolicy")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicyDynamicPolicy DynamicPolicy { get; set; }
                public class CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicyDynamicPolicy : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable the dynamic policy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The complete list of dynamic policies.</para>
                    /// </summary>
                    [NameInMap("policies")]
                    [Validation(Required=false)]
                    public List<CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicyDynamicPolicyPolicies> Policies { get; set; }
                    public class CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicyDynamicPolicyPolicies : TeaModel {
                        /// <summary>
                        /// <para>The end time of the validity period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-12-01T00:00:00</para>
                        /// </summary>
                        [NameInMap("endTime")]
                        [Validation(Required=false)]
                        public string EndTime { get; set; }

                        /// <summary>
                        /// <para>The policy identifier.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>policy-weekday</para>
                        /// </summary>
                        [NameInMap("id")]
                        [Validation(Required=false)]
                        public string Id { get; set; }

                        /// <summary>
                        /// <para>The policy priority.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>5</para>
                        /// </summary>
                        [NameInMap("priority")]
                        [Validation(Required=false)]
                        public int? Priority { get; set; }

                        /// <summary>
                        /// <para>The repeat cycle.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>weekly</para>
                        /// </summary>
                        [NameInMap("repeat")]
                        [Validation(Required=false)]
                        public string Repeat { get; set; }

                        /// <summary>
                        /// <para>The start time of the validity period.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2026-11-01T00:00:00</para>
                        /// </summary>
                        [NameInMap("startTime")]
                        [Validation(Required=false)]
                        public string StartTime { get; set; }

                        /// <summary>
                        /// <para>The cycle trigger time points.</para>
                        /// </summary>
                        [NameInMap("timePoints")]
                        [Validation(Required=false)]
                        public List<CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicyDynamicPolicyPoliciesTimePoints> TimePoints { get; set; }
                        public class CreateManagedAgentRequestBodyDefaultEndpointElasticityPolicyDynamicPolicyPoliciesTimePoints : TeaModel {
                            /// <summary>
                            /// <para>The target maximum number of instances.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>5</para>
                            /// </summary>
                            [NameInMap("maxInstances")]
                            [Validation(Required=false)]
                            public int? MaxInstances { get; set; }

                            /// <summary>
                            /// <para>The target minimum number of instances.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>1</para>
                            /// </summary>
                            [NameInMap("minInstances")]
                            [Validation(Required=false)]
                            public int? MinInstances { get; set; }

                            /// <summary>
                            /// <para>The day of month list.</para>
                            /// </summary>
                            [NameInMap("monthDays")]
                            [Validation(Required=false)]
                            public List<int?> MonthDays { get; set; }

                            /// <summary>
                            /// <para>The trigger time.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>09:00:00</para>
                            /// </summary>
                            [NameInMap("time")]
                            [Validation(Required=false)]
                            public string Time { get; set; }

                            /// <summary>
                            /// <para>The weekday list.</para>
                            /// </summary>
                            [NameInMap("weekdays")]
                            [Validation(Required=false)]
                            public List<int?> Weekdays { get; set; }

                        }

                        /// <summary>
                        /// <para>The policy time zone.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Asia/Shanghai</para>
                        /// </summary>
                        [NameInMap("timeZone")]
                        [Validation(Required=false)]
                        public string TimeZone { get; set; }

                        /// <summary>
                        /// <para>The policy validity period type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>range</para>
                        /// </summary>
                        [NameInMap("validity")]
                        [Validation(Required=false)]
                        public string Validity { get; set; }

                    }

                }

                /// <summary>
                /// <para>Specifies whether to enable the automatic elasticity mode.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The reserved maximum number of base instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("maxSandboxCount")]
                [Validation(Required=false)]
                public int? MaxSandboxCount { get; set; }

                /// <summary>
                /// <para>The minimum number of idle sessions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("minIdleSessions")]
                [Validation(Required=false)]
                public int? MinIdleSessions { get; set; }

                /// <summary>
                /// <para>The reserved minimum number of base instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("minSandboxCount")]
                [Validation(Required=false)]
                public int? MinSandboxCount { get; set; }

                /// <summary>
                /// <para>The endpoint elasticity type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>SESSION_WATERLINE</para>
                /// </summary>
                [NameInMap("scalingMode")]
                [Validation(Required=false)]
                public string ScalingMode { get; set; }

            }

            /// <summary>
            /// <para>The description of the managed Harness agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Agent for code review</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The environment configuration.</para>
            /// </summary>
            [NameInMap("environment")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyEnvironment Environment { get; set; }
            public class CreateManagedAgentRequestBodyEnvironment : TeaModel {
                /// <summary>
                /// <para>The list of credential references.</para>
                /// </summary>
                [NameInMap("credentialReferences")]
                [Validation(Required=false)]
                public List<CreateManagedAgentRequestBodyEnvironmentCredentialReferences> CredentialReferences { get; set; }
                public class CreateManagedAgentRequestBodyEnvironmentCredentialReferences : TeaModel {
                    /// <summary>
                    /// <para>The ID of the credential.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cred-1</para>
                    /// </summary>
                    [NameInMap("credentialId")]
                    [Validation(Required=false)]
                    public string CredentialId { get; set; }

                }

                /// <summary>
                /// <para>The list of environment variables.</para>
                /// </summary>
                [NameInMap("variables")]
                [Validation(Required=false)]
                public List<CreateManagedAgentRequestBodyEnvironmentVariables> Variables { get; set; }
                public class CreateManagedAgentRequestBodyEnvironmentVariables : TeaModel {
                    /// <summary>
                    /// <para>The name of the environment variable.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>API_KEY</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The value of the environment variable.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sk-xxxx</para>
                    /// </summary>
                    [NameInMap("value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

            }

            /// <summary>
            /// <para>The runtime framework object. If omitted, the default value is qwenpaw. Supported values are qwenpaw and qodercli. The type cannot be changed after creation.</para>
            /// </summary>
            [NameInMap("harness")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyHarness Harness { get; set; }
            public class CreateManagedAgentRequestBodyHarness : TeaModel {
                /// <summary>
                /// <para>The runtime framework configuration.</para>
                /// </summary>
                [NameInMap("configuration")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyHarnessConfiguration Configuration { get; set; }
                public class CreateManagedAgentRequestBodyHarnessConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The ID of the account key record in the qodercli connector. You can query this ID by calling the ListConnectors operation. Do not use the original key. This field can be omitted if there is only one record, but must be specified if there are multiple records. Leave this field empty for qwenpaw.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>key-example</para>
                    /// </summary>
                    [NameInMap("connectorServiceAccountKey")]
                    [Validation(Required=false)]
                    public string ConnectorServiceAccountKey { get; set; }

                    /// <summary>
                    /// <para>The name of the connector account bound to qodercli. Leave this field empty for qwenpaw.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>my-connector-key</para>
                    /// </summary>
                    [NameInMap("connectorServiceAccountName")]
                    [Validation(Required=false)]
                    public string ConnectorServiceAccountName { get; set; }

                }

                /// <summary>
                /// <para>The type of the runtime framework. This field is required when the harness object is provided. Valid values are qwenpaw and qodercli.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qodercli</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The optional human-in-the-loop (HITL) configurations. You can set <c>hitl.askUser.enabled</c> to specify whether to allow the agent to ask questions. Valid values: true and false. If <c>hitl</c> is omitted or set to null during creation, this configuration is not set and no default value is automatically populated.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("hitl")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyHitl Hitl { get; set; }
            public class CreateManagedAgentRequestBodyHitl : TeaModel {
                /// <summary>
                /// <para>The optional agent question configurations. An empty object or null is allowed. The default value of <c>enabled</c> is not automatically populated.</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>true</c>
                /// </summary>
                [NameInMap("askUser")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyHitlAskUser AskUser { get; set; }
                public class CreateManagedAgentRequestBodyHitlAskUser : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to allow the agent to confirm details or collect required information through a form when executing a task. A value of true indicates that the feature is enabled, and a value of false indicates that the feature is explicitly disabled. If the field is missing or set to null, it indicates that the feature is not specified, which is not equivalent to false.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>true</c>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

            }

            /// <summary>
            /// <para>The agent instruction, which is used to guide the behavior of the agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a code review assistant</para>
            /// </summary>
            [NameInMap("instruction")]
            [Validation(Required=false)]
            public string Instruction { get; set; }

            /// <summary>
            /// <para>The optional memory scope configurations (<c>memory.scope</c>). Supported modes include <c>none</c>, <c>agent_identity</c>, <c>appflow</c>, <c>custom</c>, and <c>custom_mapping</c>. For <c>custom_mapping</c>, JSONPath parameter mapping is supported in the <c>mapping</c> field, which consumes <c>agentId</c>, <c>userId</c>, and <c>teamId</c>. <c>sessionId</c> is a reserved field and is not consumed by the current runtime. If this parameter is omitted or set to null, the configuration is not set.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("memory")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyMemory Memory { get; set; }
            public class CreateManagedAgentRequestBodyMemory : TeaModel {
                /// <summary>
                /// <para>The memory scope configurations for the managed agent, which are projected to <c>spec.memory.scope</c> in <c>agent.yaml</c>.</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>true</c>
                /// </summary>
                [NameInMap("scope")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyMemoryScope Scope { get; set; }
                public class CreateManagedAgentRequestBodyMemoryScope : TeaModel {
                    /// <summary>
                    /// <para>This parameter is valid only when <c>mode</c> is set to <c>custom_mapping</c>. It is prohibited to pass this parameter in other modes, including <c>custom</c>. It extracts <c>agentId</c>, <c>userId</c>, and <c>teamId</c> from the request body by using a single-value JSONPath. <c>sessionId</c> is a reserved field, is not consumed by the current runtime, and is automatically managed by the system. If this parameter is omitted, set to null, or set to <c>{}</c>, the default <c>none</c> mode is used.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>true</c>
                    /// </summary>
                    [NameInMap("mapping")]
                    [Validation(Required=false)]
                    public CreateManagedAgentRequestBodyMemoryScopeMapping Mapping { get; set; }
                    public class CreateManagedAgentRequestBodyMemoryScopeMapping : TeaModel {
                        /// <summary>
                        /// <para>The optional single-value JSONPath that starts with <c>$</c> and is up to 256 bytes in length. It is used to extract the <c>agentId</c> for memory isolation from the request body. If it is not configured or does not match, it is omitted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.forwardedProps.customer.agentId</para>
                        /// </summary>
                        [NameInMap("agentId")]
                        [Validation(Required=false)]
                        public string AgentId { get; set; }

                        /// <summary>
                        /// <para>The reserved field that is not consumed by the current runtime. The <c>sessionId</c> is automatically managed by the system. This is an optional single-value JSONPath that starts with <c>$</c> and is up to 256 bytes in length. The control plane validates the format, retains the storage and return values, and does not project it to the runtime configurations.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.threadId</para>
                        /// </summary>
                        [NameInMap("sessionId")]
                        [Validation(Required=false)]
                        public string SessionId { get; set; }

                        /// <summary>
                        /// <para>The optional single-value JSONPath that starts with <c>$</c> and is up to 256 bytes in length. It is used to extract the <c>teamId</c> for memory isolation from the request body. If it is not configured or does not match, it is omitted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.forwardedProps.customer.teamId</para>
                        /// </summary>
                        [NameInMap("teamId")]
                        [Validation(Required=false)]
                        public string TeamId { get; set; }

                        /// <summary>
                        /// <para>The optional single-value JSONPath that starts with <c>$</c> and is up to 256 bytes in length. It is used to extract the <c>userId</c> for memory isolation from the request body. If it is not configured or does not match, it is omitted.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.forwardedProps.customer.uid</para>
                        /// </summary>
                        [NameInMap("userId")]
                        [Validation(Required=false)]
                        public string UserId { get; set; }

                    }

                    /// <summary>
                    /// <para>The memory scope policy mode. Valid values: <c>none</c> (default mode), <c>agent_identity</c> (user authentication), <c>appflow</c> (IM integration), <c>custom</c> (explicit parameter passing), and <c>custom_mapping</c> (parameter specification).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>custom</para>
                    /// </summary>
                    [NameInMap("mode")]
                    [Validation(Required=false)]
                    public string Mode { get; set; }

                }

            }

            /// <summary>
            /// <para>The model configuration.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("model")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyModel Model { get; set; }
            public class CreateManagedAgentRequestBodyModel : TeaModel {
                /// <summary>
                /// <para>For qwenpaw, use the workspace model connection ID. For qodercli, use the available model identifier returned by the ListConnectorModels operation.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mc-1</para>
                /// </summary>
                [NameInMap("modelConnectionId")]
                [Validation(Required=false)]
                public string ModelConnectionId { get; set; }

                /// <summary>
                /// <para>For qwenpaw, use the name of the upstream model created under the model connection. This field is required for qwenpaw and can be omitted for qodercli.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen-max</para>
                /// </summary>
                [NameInMap("modelName")]
                [Validation(Required=false)]
                public string ModelName { get; set; }

                /// <summary>
                /// <para>The model token quota configuration. If this field is not passed, no quota is configured.</para>
                /// </summary>
                [NameInMap("quota")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyModelQuota Quota { get; set; }
                public class CreateManagedAgentRequestBodyModelQuota : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable the token quota. If not specified, the default value is true. If set to false, the quota is disabled and existing quota rules are deleted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The quota limit type. This field is required and validated by the backend when the quota is enabled. Fixed value: token.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>token</para>
                    /// </summary>
                    [NameInMap("limitType")]
                    [Validation(Required=false)]
                    public string LimitType { get; set; }

                    /// <summary>
                    /// <para>The statistical period for the quota. This field is required and validated by the backend when the quota is enabled. Valid values: day (daily) and month (monthly).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>day</para>
                    /// </summary>
                    [NameInMap("periodType")]
                    [Validation(Required=false)]
                    public string PeriodType { get; set; }

                    /// <summary>
                    /// <para>The maximum number of tokens allowed to be consumed in a single period. This field is required and validated by the backend when the quota is enabled. The value must be greater than 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1000000</para>
                    /// </summary>
                    [NameInMap("usageLimit")]
                    [Validation(Required=false)]
                    public long? UsageLimit { get; set; }

                }

                /// <summary>
                /// <para>The thinking level.</para>
                /// 
                /// <b>Example:</b>
                /// <para>high</para>
                /// </summary>
                [NameInMap("thinkingLevel")]
                [Validation(Required=false)]
                public string ThinkingLevel { get; set; }

            }

            /// <summary>
            /// <para>The name of the managed Harness agent.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-agent</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The runtime network configuration. If provided, you must include both accessInternet.enabled and accessVpc.enabled. Actual access is subject to workspace network restrictions.</para>
            /// </summary>
            [NameInMap("network")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyNetwork Network { get; set; }
            public class CreateManagedAgentRequestBodyNetwork : TeaModel {
                /// <summary>
                /// <para>The public network access configuration.</para>
                /// </summary>
                [NameInMap("accessInternet")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyNetworkAccessInternet AccessInternet { get; set; }
                public class CreateManagedAgentRequestBodyNetworkAccessInternet : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to allow access to the Internet.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

                /// <summary>
                /// <para>The VPC access configuration.</para>
                /// </summary>
                [NameInMap("accessVpc")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyNetworkAccessVpc AccessVpc { get; set; }
                public class CreateManagedAgentRequestBodyNetworkAccessVpc : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to allow access to the VPC.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

            }

            /// <summary>
            /// <para>The list of OSS directory mounts. The total number of items in this list and agenticFsMounts cannot exceed 10. During an update, this list is replaced entirely. Pass an empty array [] to clear the list.</para>
            /// </summary>
            [NameInMap("ossMounts")]
            [Validation(Required=false)]
            public List<CreateManagedAgentRequestBodyOssMounts> OssMounts { get; set; }
            public class CreateManagedAgentRequestBodyOssMounts : TeaModel {
                /// <summary>
                /// <para>The name of the OSS bucket. This parameter is required for each mount item and is validated by the backend.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bucket-001</para>
                /// </summary>
                [NameInMap("bucketName")]
                [Validation(Required=false)]
                public string BucketName { get; set; }

                /// <summary>
                /// <para>The absolute mount path in the container, such as /data/train. Mount targets must not be duplicated or form parent-child overrides, and must avoid platform-reserved directories.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/mnt/oss/datasets</para>
                /// </summary>
                [NameInMap("mountPath")]
                [Validation(Required=false)]
                public string MountPath { get; set; }

                /// <summary>
                /// <para>The non-empty relative object directory prefix in the bucket. This parameter is required for each mount item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>datasets</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>Specifies whether to mount the directory in read-only mode. Default value: false.</para>
                /// </summary>
                [NameInMap("readOnly")]
                [Validation(Required=false)]
                public bool? ReadOnly { get; set; }

            }

            /// <summary>
            /// <para>The prompt variable declarations.</para>
            /// </summary>
            [NameInMap("promptVariables")]
            [Validation(Required=false)]
            public List<CreateManagedAgentRequestBodyPromptVariables> PromptVariables { get; set; }
            public class CreateManagedAgentRequestBodyPromptVariables : TeaModel {
                /// <summary>
                /// <para>The default value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("defaultValue")]
                [Validation(Required=false)]
                public string DefaultValue { get; set; }

                /// <summary>
                /// <para>The variable description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>desc</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The variable name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>brand</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

            }

            /// <summary>
            /// <para>The runtime configuration. You must provide both compute and sessionPolicy. Omitted fields in hpa use default values.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("runtime")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyRuntime Runtime { get; set; }
            public class CreateManagedAgentRequestBodyRuntime : TeaModel {
                /// <summary>
                /// <para>The compute configuration.</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("compute")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyRuntimeCompute Compute { get; set; }
                public class CreateManagedAgentRequestBodyRuntimeCompute : TeaModel {
                    /// <summary>
                    /// <para>The compute specifications.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>STANDARD</para>
                    /// </summary>
                    [NameInMap("computeClass")]
                    [Validation(Required=false)]
                    public string ComputeClass { get; set; }

                }

                /// <summary>
                /// <para>The elasticity and session configuration. Omitted fields use default values. To retain the original policy during an update, submit the complete hpa object or omit the entire runtime object.</para>
                /// </summary>
                [NameInMap("hpa")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyRuntimeHpa Hpa { get; set; }
                public class CreateManagedAgentRequestBodyRuntimeHpa : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable elastic scaling. Default value: false.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The maximum number of concurrent sessions allowed per instance. Valid values: 1 to 20. Default value: 20.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20</para>
                    /// </summary>
                    [NameInMap("maxConcurrentSessionsPerSandbox")]
                    [Validation(Required=false)]
                    public int? MaxConcurrentSessionsPerSandbox { get; set; }

                    /// <summary>
                    /// <para>The maximum number of instances. Valid values: 0 to 100. Default value: 10. The value cannot be less than minSandboxCount.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("maxSandboxCount")]
                    [Validation(Required=false)]
                    public int? MaxSandboxCount { get; set; }

                    /// <summary>
                    /// <para>The minimum number of instances. Valid values: 0 to 100. Default value: 1. The value cannot be greater than maxSandboxCount.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("minSandboxCount")]
                    [Validation(Required=false)]
                    public int? MinSandboxCount { get; set; }

                    /// <summary>
                    /// <para>The maximum idle time for a session, in seconds. Valid values: 60 to 86400. Default value: 600.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3600</para>
                    /// </summary>
                    [NameInMap("sessionTtlSeconds")]
                    [Validation(Required=false)]
                    public int? SessionTtlSeconds { get; set; }

                }

                /// <summary>
                /// <para>The session policy configuration.</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("sessionPolicy")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyRuntimeSessionPolicy SessionPolicy { get; set; }
                public class CreateManagedAgentRequestBodyRuntimeSessionPolicy : TeaModel {
                    /// <summary>
                    /// <para>The name of the request header for session identification. This parameter is required when type is set to ISOLATED_HEADER_FIELD and must be a valid HTTP request header name. Do not specify this parameter for other policies.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>X-Session-Id</para>
                    /// </summary>
                    [NameInMap("headerName")]
                    [Validation(Required=false)]
                    public string HeaderName { get; set; }

                    /// <summary>
                    /// <para>The type of the session policy.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DISABLED</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>The list of skill configurations.</para>
            /// </summary>
            [NameInMap("skills")]
            [Validation(Required=false)]
            public List<CreateManagedAgentRequestBodySkills> Skills { get; set; }
            public class CreateManagedAgentRequestBodySkills : TeaModel {
                /// <summary>
                /// <para>The name of the skill.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>code-analysis</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The source type of the skill. REFERENCE references an AI Registry asset, and STATIC is statically provided with the deployment artifact.</para>
                /// 
                /// <b>Example:</b>
                /// <para>REFERENCE</para>
                /// </summary>
                [NameInMap("sourceType")]
                [Validation(Required=false)]
                public string SourceType { get; set; }

                /// <summary>
                /// <para>The skill version field for backward compatibility with legacy requests. For new requests, use sourceType and versionSelector. Do not submit this field in combination with sourceType.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.0.0</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

                /// <summary>
                /// <para>The version selector for the skill reference. Supports LABEL for tags and VERSION for specific versions. If omitted, LABEL/latest is used. Selectors are not provided for STATIC sources.</para>
                /// </summary>
                [NameInMap("versionSelector")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodySkillsVersionSelector VersionSelector { get; set; }
                public class CreateManagedAgentRequestBodySkillsVersionSelector : TeaModel {
                    /// <summary>
                    /// <para>The type of the version selector. LABEL selects by tag, and VERSION selects by specific version.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LABEL</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The value of the selector. For LABEL, this is the tag name, such as latest. For VERSION, this is the specific version number.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>latest</para>
                    /// </summary>
                    [NameInMap("value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

            }

            /// <summary>
            /// <para>The list of sub-agent configurations.</para>
            /// </summary>
            [NameInMap("subAgents")]
            [Validation(Required=false)]
            public List<CreateManagedAgentRequestBodySubAgents> SubAgents { get; set; }
            public class CreateManagedAgentRequestBodySubAgents : TeaModel {
                /// <summary>
                /// <para>The instruction for the sub-agent.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Please review the code</para>
                /// </summary>
                [NameInMap("instruction")]
                [Validation(Required=false)]
                public string Instruction { get; set; }

                /// <summary>
                /// <para>The name of the sub-agent.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>reviewer-agent</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The list of skills for the sub-agent.</para>
                /// </summary>
                [NameInMap("skills")]
                [Validation(Required=false)]
                public List<CreateManagedAgentRequestBodySubAgentsSkills> Skills { get; set; }
                public class CreateManagedAgentRequestBodySubAgentsSkills : TeaModel {
                    /// <summary>
                    /// <para>The name of the skill.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>web-search</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The version of the skill.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0.0</para>
                    /// </summary>
                    [NameInMap("version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

            }

            /// <summary>
            /// <para>The agent template configuration.</para>
            /// </summary>
            [NameInMap("template")]
            [Validation(Required=false)]
            public CreateManagedAgentRequestBodyTemplate Template { get; set; }
            public class CreateManagedAgentRequestBodyTemplate : TeaModel {
                /// <summary>
                /// <para>The AI Registry template configuration.</para>
                /// </summary>
                [NameInMap("aiRegistry")]
                [Validation(Required=false)]
                public CreateManagedAgentRequestBodyTemplateAiRegistry AiRegistry { get; set; }
                public class CreateManagedAgentRequestBodyTemplateAiRegistry : TeaModel {
                    /// <summary>
                    /// <para>The name of the template in the AI Registry.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>code-review-template</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The version of the template in the AI Registry.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0.0</para>
                    /// </summary>
                    [NameInMap("version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

            }

            /// <summary>
            /// <para>The list of tool configurations.</para>
            /// </summary>
            [NameInMap("tools")]
            [Validation(Required=false)]
            public List<CreateManagedAgentRequestBodyTools> Tools { get; set; }
            public class CreateManagedAgentRequestBodyTools : TeaModel {
                /// <summary>
                /// <para>The tool name.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>code-reviewer</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The tool type.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MCP</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>A reserved query parameter. The backend currently does not provide idempotency guarantees for deduplication or recovery of original acceptance results based on this identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>client-token-1</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
