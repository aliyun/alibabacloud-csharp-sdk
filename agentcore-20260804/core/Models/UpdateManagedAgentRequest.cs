// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateManagedAgentRequest : TeaModel {
        /// <summary>
        /// <para>The request body.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateManagedAgentRequestBody Body { get; set; }
        public class UpdateManagedAgentRequestBody : TeaModel {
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
            /// <para>The NAS storage mount configuration. Currently, the AgenticFS type is supported to mount file directories in access points to agent runtime instances. The AgenticFS directory mount list can contain up to 10 items in total with ossMounts. Omitting it or passing [] during creation indicates no mounts. Omitting it during an update retains the original configuration, and passing [] clears it. It does not accept null.</para>
            /// </summary>
            [NameInMap("agenticFsMounts")]
            [Validation(Required=false)]
            public List<UpdateManagedAgentRequestBodyAgenticFsMounts> AgenticFsMounts { get; set; }
            public class UpdateManagedAgentRequestBodyAgenticFsMounts : TeaModel {
                /// <summary>
                /// <para>The NAS access point ID. It is optional and provided in pairs with fileSystemId. It must correspond to the server and is used for UI display and RAM authorization.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ap-0123456789abcdef0</para>
                /// </summary>
                [NameInMap("accessPointId")]
                [Validation(Required=false)]
                public string AccessPointId { get; set; }

                /// <summary>
                /// <para>The NAS file system ID. It is optional and provided in pairs with accessPointId. It must correspond to the server and is used for UI display and RAM authorization.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0123456789</para>
                /// </summary>
                [NameInMap("fileSystemId")]
                [Validation(Required=false)]
                public string FileSystemId { get; set; }

                /// <summary>
                /// <para>The absolute mount path within the container, such as /data/train. Mount targets must not be duplicated or form parent-child overrides, and must avoid platform-reserved directories.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/mnt/agenticfs/data</para>
                /// </summary>
                [NameInMap("mountPath")]
                [Validation(Required=false)]
                public string MountPath { get; set; }

                /// <summary>
                /// <para>The existing non-empty relative directory under the AccessPoint. It is required for each mount item and validated by the backend. The root directory, absolute paths, or parent directory segments are not allowed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>workspace/data</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>Specifies whether to mount as read-only. It defaults to false if omitted. This is not a RAM role read-only policy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("readOnly")]
                [Validation(Required=false)]
                public bool? ReadOnly { get; set; }

                /// <summary>
                /// <para>The AccessPoint domain name. It is required for each mount item and validated by the backend. It excludes the protocol, port, or path, and takes the DomainName from the NAS ListAccessPoints response.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ap-0123456789abcdef0.0123456789-vlm36.cn-hangzhou.nas.aliyuncs.com</para>
                /// </summary>
                [NameInMap("server")]
                [Validation(Required=false)]
                public string Server { get; set; }

            }

            /// <summary>
            /// <para>The context resource configuration patch.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("contextConfiguration")]
            [Validation(Required=false)]
            public UpdateManagedAgentRequestBodyContextConfiguration ContextConfiguration { get; set; }
            public class UpdateManagedAgentRequestBodyContextConfiguration : TeaModel {
                /// <summary>
                /// <para>The context resource selection.</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>false</c>
                /// </summary>
                [NameInMap("bindings")]
                [Validation(Required=false)]
                public List<UpdateManagedAgentRequestBodyContextConfigurationBindings> Bindings { get; set; }
                public class UpdateManagedAgentRequestBodyContextConfigurationBindings : TeaModel {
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
            public UpdateManagedAgentRequestBodyEnvironment Environment { get; set; }
            public class UpdateManagedAgentRequestBodyEnvironment : TeaModel {
                /// <summary>
                /// <para>The list of credential references.</para>
                /// </summary>
                [NameInMap("credentialReferences")]
                [Validation(Required=false)]
                public List<UpdateManagedAgentRequestBodyEnvironmentCredentialReferences> CredentialReferences { get; set; }
                public class UpdateManagedAgentRequestBodyEnvironmentCredentialReferences : TeaModel {
                    /// <summary>
                    /// <para>The credential ID.</para>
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
                public List<UpdateManagedAgentRequestBodyEnvironmentVariables> Variables { get; set; }
                public class UpdateManagedAgentRequestBodyEnvironmentVariables : TeaModel {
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
            /// <para>The runtime framework object. Omitting it retains the original framework. When provided, the type must be the same as that during creation, and the account binding of the same type of framework can be updated.</para>
            /// </summary>
            [NameInMap("harness")]
            [Validation(Required=false)]
            public UpdateManagedAgentRequestBodyHarness Harness { get; set; }
            public class UpdateManagedAgentRequestBodyHarness : TeaModel {
                /// <summary>
                /// <para>The runtime framework configuration.</para>
                /// </summary>
                [NameInMap("configuration")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyHarnessConfiguration Configuration { get; set; }
                public class UpdateManagedAgentRequestBodyHarnessConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The account key record ID in the qodercli Connector. It is queried through ListConnectors and is not the original key. It can be omitted if there is only one record, but must be specified if there are multiple records. Do not specify this field for qwenpaw.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>key-example</para>
                    /// </summary>
                    [NameInMap("connectorServiceAccountKey")]
                    [Validation(Required=false)]
                    public string ConnectorServiceAccountKey { get; set; }

                    /// <summary>
                    /// <para>The connector account name bound to qodercli. Do not specify this field for qwenpaw.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>my-connector-key</para>
                    /// </summary>
                    [NameInMap("connectorServiceAccountName")]
                    [Validation(Required=false)]
                    public string ConnectorServiceAccountName { get; set; }

                }

                /// <summary>
                /// <para>The runtime framework type. It is required when harness is provided and must be consistent with that during creation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qodercli</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The optional human-in-the-loop (HITL) configuration patch. Omitting the entire hitl field retains the original configuration. Setting hitl.askUser.enabled to true enables questioning, and setting it to false explicitly disables it. Explicitly passing {&quot;hitl&quot;:null} in the request clears the HITL configuration. Disabling (false) and clearing the configuration have different meanings. Unpassed values must not be automatically filled with false.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("hitl")]
            [Validation(Required=false)]
            public UpdateManagedAgentRequestBodyHitl Hitl { get; set; }
            public class UpdateManagedAgentRequestBodyHitl : TeaModel {
                /// <summary>
                /// <para>The optional agent questioning configuration. Empty objects or null are allowed. The default value of enabled is not automatically filled.</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>true</c>
                /// </summary>
                [NameInMap("askUser")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyHitlAskUser AskUser { get; set; }
                public class UpdateManagedAgentRequestBodyHitlAskUser : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to allow the agent to confirm details or collect required information through forms when executing tasks. A value of true indicates that it is enabled, and a value of false indicates that it is explicitly disabled. A missing field or a value of null indicates that it is unspecified, which is not equivalent to false.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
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
            /// <para>The agent instruction used to guide the behavior of the agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a code review assistant</para>
            /// </summary>
            [NameInMap("instruction")]
            [Validation(Required=false)]
            public string Instruction { get; set; }

            /// <summary>
            /// <para>The memory configuration patch.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("memory")]
            [Validation(Required=false)]
            public UpdateManagedAgentRequestBodyMemory Memory { get; set; }
            public class UpdateManagedAgentRequestBodyMemory : TeaModel {
                /// <summary>
                /// <para>The memory scope configuration.</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>true</c>
                /// </summary>
                [NameInMap("scope")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyMemoryScope Scope { get; set; }
                public class UpdateManagedAgentRequestBodyMemoryScope : TeaModel {
                    /// <summary>
                    /// <para>The custom parameter mapping.</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>true</c>
                    /// </summary>
                    [NameInMap("mapping")]
                    [Validation(Required=false)]
                    public UpdateManagedAgentRequestBodyMemoryScopeMapping Mapping { get; set; }
                    public class UpdateManagedAgentRequestBodyMemoryScopeMapping : TeaModel {
                        /// <summary>
                        /// <para>The AgentID mapping path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.forwardedProps.customer.agentId</para>
                        /// </summary>
                        [NameInMap("agentId")]
                        [Validation(Required=false)]
                        public string AgentId { get; set; }

                        /// <summary>
                        /// <para>The SessionID mapping path (reserved).</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.threadId</para>
                        /// </summary>
                        [NameInMap("sessionId")]
                        [Validation(Required=false)]
                        public string SessionId { get; set; }

                        /// <summary>
                        /// <para>The TeamID mapping path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.forwardedProps.customer.teamId</para>
                        /// </summary>
                        [NameInMap("teamId")]
                        [Validation(Required=false)]
                        public string TeamId { get; set; }

                        /// <summary>
                        /// <para>The UserID mapping path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>$.forwardedProps.customer.uid</para>
                        /// </summary>
                        [NameInMap("userId")]
                        [Validation(Required=false)]
                        public string UserId { get; set; }

                    }

                    /// <summary>
                    /// <para>The memory scope mode.</para>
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
            /// </summary>
            [NameInMap("model")]
            [Validation(Required=false)]
            public UpdateManagedAgentRequestBodyModel Model { get; set; }
            public class UpdateManagedAgentRequestBodyModel : TeaModel {
                /// <summary>
                /// <para>The model connection ID. For qwenpaw, use the workspace model connection ID. For qodercli, use the available model identifier returned by ListConnectorModels.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mc-1</para>
                /// </summary>
                [NameInMap("modelConnectionId")]
                [Validation(Required=false)]
                public string ModelConnectionId { get; set; }

                /// <summary>
                /// <para>The name of the upstream model created under the model connection. This parameter is required for qwenpaw and can be omitted for qodercli.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen-max</para>
                /// </summary>
                [NameInMap("modelName")]
                [Validation(Required=false)]
                public string ModelName { get; set; }

                /// <summary>
                /// <para>The model token quota configuration. If this parameter is not specified, no quota is configured.</para>
                /// </summary>
                [NameInMap("quota")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyModelQuota Quota { get; set; }
                public class UpdateManagedAgentRequestBodyModelQuota : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable the token quota. Default value: true. If set to false, the quota is disabled and existing quota rules are deleted.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The quota limit type. This parameter is required and validated by the backend when the quota is enabled. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>token: Limits by token count.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>token</para>
                    /// </summary>
                    [NameInMap("limitType")]
                    [Validation(Required=false)]
                    public string LimitType { get; set; }

                    /// <summary>
                    /// <para>The statistical period for the quota. This parameter is required and validated by the backend when the quota is enabled. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>day: Daily.</description></item>
                    /// <item><description>month: Monthly.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>day</para>
                    /// </summary>
                    [NameInMap("periodType")]
                    [Validation(Required=false)]
                    public string PeriodType { get; set; }

                    /// <summary>
                    /// <para>The maximum number of tokens allowed to be consumed in a single period. This parameter is required and validated by the backend when the quota is enabled. The value must be greater than 0.</para>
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
            /// 
            /// <b>Example:</b>
            /// <para>my-agent</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The runtime network configuration. If provided, you must include both accessInternet.enabled and accessVpc.enabled. Actual access is subject to the workspace network restrictions.</para>
            /// </summary>
            [NameInMap("network")]
            [Validation(Required=false)]
            public UpdateManagedAgentRequestBodyNetwork Network { get; set; }
            public class UpdateManagedAgentRequestBodyNetwork : TeaModel {
                /// <summary>
                /// <para>The public network access configuration.</para>
                /// </summary>
                [NameInMap("accessInternet")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyNetworkAccessInternet AccessInternet { get; set; }
                public class UpdateManagedAgentRequestBodyNetworkAccessInternet : TeaModel {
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
                public UpdateManagedAgentRequestBodyNetworkAccessVpc AccessVpc { get; set; }
                public class UpdateManagedAgentRequestBodyNetworkAccessVpc : TeaModel {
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
            /// <para>The list of OSS directory mounts. A maximum of 10 items are allowed in total with agenticFsMounts. The entire list is replaced during an update. Pass an empty array [] to clear the list.</para>
            /// </summary>
            [NameInMap("ossMounts")]
            [Validation(Required=false)]
            public List<UpdateManagedAgentRequestBodyOssMounts> OssMounts { get; set; }
            public class UpdateManagedAgentRequestBodyOssMounts : TeaModel {
                /// <summary>
                /// <para>The name of the OSS bucket. This field is required and validated by the backend for each mount item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>bucket-001</para>
                /// </summary>
                [NameInMap("bucketName")]
                [Validation(Required=false)]
                public string BucketName { get; set; }

                /// <summary>
                /// <para>The absolute mount path within the container, such as /data/train. Mount targets must not be duplicated or form parent-child overrides, and must avoid platform-reserved directories.</para>
                /// 
                /// <b>Example:</b>
                /// <para>/mnt/oss/datasets</para>
                /// </summary>
                [NameInMap("mountPath")]
                [Validation(Required=false)]
                public string MountPath { get; set; }

                /// <summary>
                /// <para>The non-empty relative object directory prefix in the bucket. This field is required for each mount item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>datasets</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>Specifies whether to mount the directory as read-only. Default value: false.</para>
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
            public List<UpdateManagedAgentRequestBodyPromptVariables> PromptVariables { get; set; }
            public class UpdateManagedAgentRequestBodyPromptVariables : TeaModel {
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
            /// <para>The runtime configuration. If a complete configuration already exists, the server merges the submitted fields with the existing configuration for validation. You can submit only compute, sessionPolicy, or hpa. Omitted fields retain their original values. When setting the configuration for the first time or resetting it after clearing, you must provide both compute and sessionPolicy. Explicitly passing null for runtime clears the entire configuration. You cannot clear compute or sessionPolicy individually.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>true</c>
            /// </summary>
            [NameInMap("runtime")]
            [Validation(Required=false)]
            public UpdateManagedAgentRequestBodyRuntime Runtime { get; set; }
            public class UpdateManagedAgentRequestBodyRuntime : TeaModel {
                /// <summary>
                /// <para>The compute specifications. You can update this field individually if a complete runtime configuration exists. Omitted values retain their original settings. You must specify computeClass when submitting compute.</para>
                /// </summary>
                [NameInMap("compute")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyRuntimeCompute Compute { get; set; }
                public class UpdateManagedAgentRequestBodyRuntimeCompute : TeaModel {
                    /// <summary>
                    /// <para>The compute specification.</para>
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
                /// <para>The auto scaling and session configuration. Fields are merged, and omitted fields retain their original values. You can update the concurrency limit or idle timeout individually without submitting enabled or the instance count limits. For the default endpoints of Router and hybrid ingress, use UpdateServiceEndpoint to toggle auto scaling.</para>
                /// </summary>
                [NameInMap("hpa")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyRuntimeHpa Hpa { get; set; }
                public class UpdateManagedAgentRequestBodyRuntimeHpa : TeaModel {
                    /// <summary>
                    /// <para>The auto scaling switch. For Router and hybrid ingress, omit this field or keep its original value, and use UpdateServiceEndpoint to toggle the switch. Toggling it directly returns InvalidParameter.Runtime.Hpa.Enabled. For backward compatibility with legacy forms, if you submit runtime.compute.computeClass, enabled=true, and the other four non-empty HPA fields simultaneously, the original switch state is retained. If the original value is false, the return value and query result remain false even if the update succeeds. For pure GATEWAY_API default ingress, you can modify the switch through this operation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The maximum number of concurrent sessions per instance. Valid values: 1 to 100. Omitted values retain their original settings. Explicitly passing null resets the value to 20. For example, if the original value is 5, it remains 5 after you update only the idle timeout.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>20</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>true</c>
                    /// </summary>
                    [NameInMap("maxConcurrentSessionsPerSandbox")]
                    [Validation(Required=false)]
                    public int? MaxConcurrentSessionsPerSandbox { get; set; }

                    /// <summary>
                    /// <para>The maximum number of instances. Valid values: 0 to 100. The value cannot be less than the updated minimum limit. Omitted values retain their original settings. You can modify this field when the default endpoint inherits the agent configuration. If an independent elastic policy already exists, use UpdateServiceEndpoint to modify it.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("maxSandboxCount")]
                    [Validation(Required=false)]
                    public int? MaxSandboxCount { get; set; }

                    /// <summary>
                    /// <para>The minimum number of instances. Valid values: 0 to 100. The value cannot exceed the updated maximum limit. Omitted values retain their original settings. You can modify this field when the default endpoint inherits the agent configuration. If an independent elastic policy already exists, use UpdateServiceEndpoint to modify it.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("minSandboxCount")]
                    [Validation(Required=false)]
                    public int? MinSandboxCount { get; set; }

                    /// <summary>
                    /// <para>The session idle timeout in seconds. Valid values: 20 to 86400. Omitted values retain their original settings. Explicitly passing null resets the value to 600 seconds. For example, if the original value is 3600, it remains 3600 after you update only the concurrency limit.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3600</para>
                    /// 
                    /// <b>if can be null:</b>
                    /// <c>true</c>
                    /// </summary>
                    [NameInMap("sessionTtlSeconds")]
                    [Validation(Required=false)]
                    public int? SessionTtlSeconds { get; set; }

                }

                /// <summary>
                /// <para>The session policy. You can update this field individually if a complete runtime configuration exists. Omitted values retain their original settings. You must specify type when submitting sessionPolicy.</para>
                /// </summary>
                [NameInMap("sessionPolicy")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyRuntimeSessionPolicy SessionPolicy { get; set; }
                public class UpdateManagedAgentRequestBodyRuntimeSessionPolicy : TeaModel {
                    /// <summary>
                    /// <para>The name of the request header used for session identification. This field is required when type is set to ISOLATED_HEADER_FIELD and must be a valid HTTP request header name. Do not specify this field for other policy types.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>X-Session-Id</para>
                    /// </summary>
                    [NameInMap("headerName")]
                    [Validation(Required=false)]
                    public string HeaderName { get; set; }

                    /// <summary>
                    /// <para>The session policy type.</para>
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
            public List<UpdateManagedAgentRequestBodySkills> Skills { get; set; }
            public class UpdateManagedAgentRequestBodySkills : TeaModel {
                /// <summary>
                /// <para>The skill name.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>code-analysis</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The skill source type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>REFERENCE: References an AI Registry asset.</description></item>
                /// <item><description>STATIC: Statically provided with the deployment artifact.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>REFERENCE</para>
                /// </summary>
                [NameInMap("sourceType")]
                [Validation(Required=false)]
                public string SourceType { get; set; }

                /// <summary>
                /// <para>The skill version field for backward compatibility with legacy requests. For new requests, use sourceType and versionSelector. Do not submit this parameter together with sourceType.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.0.0</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

                /// <summary>
                /// <para>The version selector for the skill reference. Supports LABEL for tags and VERSION for specific versions. If omitted, LABEL/latest is used. No selector is provided for STATIC sources.</para>
                /// </summary>
                [NameInMap("versionSelector")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodySkillsVersionSelector VersionSelector { get; set; }
                public class UpdateManagedAgentRequestBodySkillsVersionSelector : TeaModel {
                    /// <summary>
                    /// <para>The version selector type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>VERSION: Selects by specific version.</description></item>
                    /// <item><description>LABEL: Selects by tag.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>LABEL</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The selector value. When the type is LABEL, this is the tag name, such as latest. When the type is VERSION, this is the specific version number.</para>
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
            public List<UpdateManagedAgentRequestBodySubAgents> SubAgents { get; set; }
            public class UpdateManagedAgentRequestBodySubAgents : TeaModel {
                /// <summary>
                /// <para>The sub-agent instruction.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Review the code</para>
                /// </summary>
                [NameInMap("instruction")]
                [Validation(Required=false)]
                public string Instruction { get; set; }

                /// <summary>
                /// <para>The sub-agent name.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>reviewer-agent</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The list of sub-agent skills.</para>
                /// </summary>
                [NameInMap("skills")]
                [Validation(Required=false)]
                public List<UpdateManagedAgentRequestBodySubAgentsSkills> Skills { get; set; }
                public class UpdateManagedAgentRequestBodySubAgentsSkills : TeaModel {
                    /// <summary>
                    /// <para>The skill name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>web-search</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The skill version.</para>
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
            public UpdateManagedAgentRequestBodyTemplate Template { get; set; }
            public class UpdateManagedAgentRequestBodyTemplate : TeaModel {
                /// <summary>
                /// <para>The AI Registry template configuration.</para>
                /// </summary>
                [NameInMap("aiRegistry")]
                [Validation(Required=false)]
                public UpdateManagedAgentRequestBodyTemplateAiRegistry AiRegistry { get; set; }
                public class UpdateManagedAgentRequestBodyTemplateAiRegistry : TeaModel {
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
            public List<UpdateManagedAgentRequestBodyTools> Tools { get; set; }
            public class UpdateManagedAgentRequestBodyTools : TeaModel {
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
        /// <para>The reserved query parameter. The backend currently does not provide idempotency guarantees for deduplication or restoring original acceptance results based on this identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>client-token-1</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
