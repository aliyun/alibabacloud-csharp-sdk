// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListMcpsResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The list data.</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListMcpsResponseBodyItems> Items { get; set; }
        public class ListMcpsResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The list of MCP service addresses.</para>
            /// </summary>
            [NameInMap("addresses")]
            [Validation(Required=false)]
            public List<string> Addresses { get; set; }

            /// <summary>
            /// <para>The applied revision number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("appliedRevision")]
            [Validation(Required=false)]
            public long? AppliedRevision { get; set; }

            /// <summary>
            /// <para>The applied sources and tool selection. This field is returned only when includeVirtualConfig is set to true.</para>
            /// </summary>
            [NameInMap("appliedVirtualConfig")]
            [Validation(Required=false)]
            public ListMcpsResponseBodyItemsAppliedVirtualConfig AppliedVirtualConfig { get; set; }
            public class ListMcpsResponseBodyItemsAppliedVirtualConfig : TeaModel {
                /// <summary>
                /// <para>The source MCPs selected for the virtual MCP. This field is required for virtual MCPs. Specify 1 to 10 different source MCPs.</para>
                /// </summary>
                [NameInMap("sources")]
                [Validation(Required=false)]
                public List<ListMcpsResponseBodyItemsAppliedVirtualConfigSources> Sources { get; set; }
                public class ListMcpsResponseBodyItemsAppliedVirtualConfigSources : TeaModel {
                    /// <summary>
                    /// <para>The source MCP ID in the current workspace. This field is required for virtual MCPs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp-server-source-1</para>
                    /// </summary>
                    [NameInMap("mcpServerId")]
                    [Validation(Required=false)]
                    public string McpServerId { get; set; }

                    /// <summary>
                    /// <para>The manually selected tools. This field is required for virtual MCPs. Specify at least one tool per source and up to 100 tools across all sources.</para>
                    /// </summary>
                    [NameInMap("tools")]
                    [Validation(Required=false)]
                    public List<ListMcpsResponseBodyItemsAppliedVirtualConfigSourcesTools> Tools { get; set; }
                    public class ListMcpsResponseBodyItemsAppliedVirtualConfigSourcesTools : TeaModel {
                        /// <summary>
                        /// <para>The definition digest obtained from the ListMcpTools operation or validation results of the source MCP. This field is required for virtual MCPs. The client must pass this value back as is without calculating it. It is used only to manually update the validation baseline and does not freeze the runtime schema.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</para>
                        /// </summary>
                        [NameInMap("expectedDigest")]
                        [Validation(Required=false)]
                        public string ExpectedDigest { get; set; }

                        /// <summary>
                        /// <para>The name of the source tool. This field is required for virtual MCPs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>get-current-time</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>The backend authentication configuration. The enabled field specifies whether the configuration is enabled. The directProxy field specifies custom authentication headers for the direct proxy. The httpToMcp field specifies the list of OpenAPI credentials for HTTP_TO_MCP.</para>
            /// </summary>
            [NameInMap("auth")]
            [Validation(Required=false)]
            public ListMcpsResponseBodyItemsAuth Auth { get; set; }
            public class ListMcpsResponseBodyItemsAuth : TeaModel {
                /// <summary>
                /// <para>The API Key authentication configuration for callers of code-deployed MCP.</para>
                /// </summary>
                [NameInMap("codePackage")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsAuthCodePackage CodePackage { get; set; }
                public class ListMcpsResponseBodyItemsAuthCodePackage : TeaModel {
                    /// <summary>
                    /// <para>The API Key used to verify MCP callers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example-api-key</para>
                    /// </summary>
                    [NameInMap("apiKey")]
                    [Validation(Required=false)]
                    public string ApiKey { get; set; }

                    /// <summary>
                    /// <para>The name of the request header that carries the API Key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>X-API-Key</para>
                    /// </summary>
                    [NameInMap("headerName")]
                    [Validation(Required=false)]
                    public string HeaderName { get; set; }

                }

                /// <summary>
                /// <para>The direct proxy authentication configuration.</para>
                /// </summary>
                [NameInMap("directProxy")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsAuthDirectProxy DirectProxy { get; set; }
                public class ListMcpsResponseBodyItemsAuthDirectProxy : TeaModel {
                    /// <summary>
                    /// <para>The name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp-example</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The value of the authentication parameter.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example-credential</para>
                    /// </summary>
                    [NameInMap("value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether the configuration is enabled.</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The list of HTTP_TO_MCP authentication configurations.</para>
                /// </summary>
                [NameInMap("httpToMcp")]
                [Validation(Required=false)]
                public List<ListMcpsResponseBodyItemsAuthHttpToMcp> HttpToMcp { get; set; }
                public class ListMcpsResponseBodyItemsAuthHttpToMcp : TeaModel {
                    /// <summary>
                    /// <para>The authentication credential.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example-credential</para>
                    /// </summary>
                    [NameInMap("credential")]
                    [Validation(Required=false)]
                    public string Credential { get; set; }

                    /// <summary>
                    /// <para>The ID of the authentication scheme.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp-1234567890abcdef</para>
                    /// </summary>
                    [NameInMap("id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp-example</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The location of the credential.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>header</para>
                    /// </summary>
                    [NameInMap("position")]
                    [Validation(Required=false)]
                    public string Position { get; set; }

                    /// <summary>
                    /// <para>The type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>basic</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

            }

            /// <summary>
            /// <para>The saved legacy or modern backend policy, which is separate from the transport indicated by protocol and does not indicate verification. This field is not saved for newly created CODE_PACKAGE. For historical CODE_PACKAGE, the existing value does not control Function Compute session affinity or gateway protocol. For the actual protocol, refer to OriginProbe.LastResult.ActualConfiguration.BackendMcpProtocol. Returns null for historically unspecified values and HTTP_TO_MCP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>modern</para>
            /// </summary>
            [NameInMap("backendMcpProtocol")]
            [Validation(Required=false)]
            public string BackendMcpProtocol { get; set; }

            /// <summary>
            /// <para>The time when the MCP was created, in ISO 8601 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-23T00:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The custom tags. Multiple tags are supported.</para>
            /// </summary>
            [NameInMap("customTags")]
            [Validation(Required=false)]
            public List<string> CustomTags { get; set; }

            /// <summary>
            /// <para>The deployment configuration for code-deployed MCP.</para>
            /// </summary>
            [NameInMap("deploymentConfig")]
            [Validation(Required=false)]
            public ListMcpsResponseBodyItemsDeploymentConfig DeploymentConfig { get; set; }
            public class ListMcpsResponseBodyItemsDeploymentConfig : TeaModel {
                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para>The MCP entry access control.</para>
                /// </summary>
                [NameInMap("accessControl")]
                [Validation(Required=false)]
                [Obsolete]
                public ListMcpsResponseBodyItemsDeploymentConfigAccessControl AccessControl { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigAccessControl : TeaModel {
                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para>The ID of the AgentCore credential that is referenced when mode is set to CREDENTIAL.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>credential-id</para>
                    /// </summary>
                    [NameInMap("credentialId")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public string CredentialId { get; set; }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para>Specifies whether to enable entry access control.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public bool? Enabled { get; set; }

                    /// <term><b>Obsolete</b></term>
                    /// 
                    /// <summary>
                    /// <para>The access control mode. ANONYMOUS indicates anonymous access, and CREDENTIAL indicates the use of AgentCore access credentials.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CREDENTIAL</para>
                    /// </summary>
                    [NameInMap("mode")]
                    [Validation(Required=false)]
                    [Obsolete]
                    public string Mode { get; set; }

                }

                /// <summary>
                /// <para>The Agent Identity configuration.</para>
                /// </summary>
                [NameInMap("agentIdentityConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigAgentIdentityConfiguration AgentIdentityConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigAgentIdentityConfiguration : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether authorization is enabled.</para>
                    /// </summary>
                    [NameInMap("authorizationEnabled")]
                    [Validation(Required=false)]
                    public bool? AuthorizationEnabled { get; set; }

                    /// <summary>
                    /// <para>The credential provider ARN.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs:agentidentity:cn-hangzhou:1234567890123456:provider/example</para>
                    /// </summary>
                    [NameInMap("credentialProviderArn")]
                    [Validation(Required=false)]
                    public string CredentialProviderArn { get; set; }

                    /// <summary>
                    /// <para>The credential provider type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>oauth2</para>
                    /// </summary>
                    [NameInMap("credentialProviderType")]
                    [Validation(Required=false)]
                    public string CredentialProviderType { get; set; }

                    /// <summary>
                    /// <para>Specifies whether Agent Identity is enabled.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

                /// <summary>
                /// <para>The artifact type. Code indicates a ZIP code package, and Container indicates a custom container.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Code</para>
                /// </summary>
                [NameInMap("artifactType")]
                [Validation(Required=false)]
                public string ArtifactType { get; set; }

                /// <summary>
                /// <para>The code package configuration.</para>
                /// </summary>
                [NameInMap("codeConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigCodeConfiguration CodeConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigCodeConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The temporary code package token returned by GetMcpCodePackageUploadUrl. It is used to create or update a code deployment after a presigned upload is completed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>upload-token</para>
                    /// </summary>
                    [NameInMap("codePackageToken")]
                    [Validation(Required=false)]
                    public string CodePackageToken { get; set; }

                    /// <summary>
                    /// <para>The complete startup command, passed sequentially by parameter boundaries. For example, when using supergateway to start a stdio MCP, pass supergateway, --stdio, the complete subcommand, and the remaining parameters.</para>
                    /// </summary>
                    [NameInMap("command")]
                    [Validation(Required=false)]
                    public List<string> Command { get; set; }

                    /// <summary>
                    /// <para>The code package runtime. Valid values: python3.13, nodejs22, and java17.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>python3.13</para>
                    /// </summary>
                    [NameInMap("language")]
                    [Validation(Required=false)]
                    public string Language { get; set; }

                    /// <summary>
                    /// <para>The name of the OSS bucket that belongs to the current Alibaba Cloud account, resides in the same region as the workspace, and starts with agentcore-. This prefix matches the default oss:GetObject authorization scope of AliyunServiceRoleForAgentCore. You must provide this parameter together with ossObjectName. This parameter is mutually exclusive with codePackageToken. Explicitly specifying this parameter during an update triggers a new deployment generation. The original value is returned as-is in queries, and the platform does not retain a copy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>agentcore-my-bucket-hz</para>
                    /// </summary>
                    [NameInMap("ossBucketName")]
                    [Validation(Required=false)]
                    public string OssBucketName { get; set; }

                    /// <summary>
                    /// <para>The relative object key of the ZIP code package in the customer-owned OSS bucket in the same region. The key must end with .zip and cannot start with a forward slash (/) or a backslash (). You must provide this parameter together with ossBucketName. Explicitly specifying this parameter during an update triggers a new deployment generation. The original value is returned as-is in queries.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp/releases/server-v1.zip</para>
                    /// </summary>
                    [NameInMap("ossObjectName")]
                    [Validation(Required=false)]
                    public string OssObjectName { get; set; }

                }

                /// <summary>
                /// <para>The custom container configuration.</para>
                /// </summary>
                [NameInMap("containerConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigContainerConfiguration ContainerConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigContainerConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The ACR instance ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cri-example</para>
                    /// </summary>
                    [NameInMap("acrInstanceId")]
                    [Validation(Required=false)]
                    public string AcrInstanceId { get; set; }

                    /// <summary>
                    /// <para>The startup command.</para>
                    /// </summary>
                    [NameInMap("command")]
                    [Validation(Required=false)]
                    public List<string> Command { get; set; }

                    /// <summary>
                    /// <para>The container entrypoint parameters.</para>
                    /// </summary>
                    [NameInMap("entrypoint")]
                    [Validation(Required=false)]
                    public List<string> Entrypoint { get; set; }

                    /// <summary>
                    /// <para>The container image address.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>registry.cn-hangzhou.aliyuncs.com/example/mcp:1.0.0</para>
                    /// </summary>
                    [NameInMap("image")]
                    [Validation(Required=false)]
                    public string Image { get; set; }

                    /// <summary>
                    /// <para>The image registry type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ACR</para>
                    /// </summary>
                    [NameInMap("imageRegistryType")]
                    [Validation(Required=false)]
                    public string ImageRegistryType { get; set; }

                    /// <summary>
                    /// <para>The MCP runtime mode. Custom containers currently need to expose the standard MCP themselves. The value is SELF_HOSTED.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SELF_HOSTED</para>
                    /// </summary>
                    [NameInMap("mcpRuntimeMode")]
                    [Validation(Required=false)]
                    public string McpRuntimeMode { get; set; }

                    /// <summary>
                    /// <para>The custom image registry configuration. This configuration takes effect only when ImageRegistryType is set to CUSTOM. It is used to configure image pull authentication, TLS certificate verification, and private network pull settings.</para>
                    /// </summary>
                    [NameInMap("registryConfig")]
                    [Validation(Required=false)]
                    public ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfig RegistryConfig { get; set; }
                    public class ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfig : TeaModel {
                        /// <summary>
                        /// <para>The image registry authentication configuration. Specify this field when the image registry requires username and password authentication.</para>
                        /// </summary>
                        [NameInMap("authConfig")]
                        [Validation(Required=false)]
                        public ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfigAuthConfig AuthConfig { get; set; }
                        public class ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfigAuthConfig : TeaModel {
                            /// <summary>
                            /// <para>The image registry password. The password is encrypted and stored on the server, and is not returned during queries. Omit this field during updates to retain the existing password.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>example-password</para>
                            /// </summary>
                            [NameInMap("password")]
                            [Validation(Required=false)]
                            public string Password { get; set; }

                            /// <summary>
                            /// <para>The image registry username.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>puller</para>
                            /// </summary>
                            [NameInMap("userName")]
                            [Validation(Required=false)]
                            public string UserName { get; set; }

                        }

                        /// <summary>
                        /// <para>The TLS certificate verification configuration for the image registry.</para>
                        /// </summary>
                        [NameInMap("certConfig")]
                        [Validation(Required=false)]
                        public ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfigCertConfig CertConfig { get; set; }
                        public class ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfigCertConfig : TeaModel {
                            /// <summary>
                            /// <para>Specifies whether to skip the verification of the image registry TLS certificate. A value of true indicates that the verification is skipped. Default value: false.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>false</para>
                            /// </summary>
                            [NameInMap("insecure")]
                            [Validation(Required=false)]
                            public bool? Insecure { get; set; }

                            /// <summary>
                            /// <para>The Base64-encoded root CA certificate of the image registry, used to verify self-signed certificates.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>LS0tLS1CRUdJTi...</para>
                            /// </summary>
                            [NameInMap("rootCaCertBase64")]
                            [Validation(Required=false)]
                            public string RootCaCertBase64 { get; set; }

                        }

                        /// <summary>
                        /// <para>The network configuration for pulling images. Specify this field only when the image registry is accessible only within a VPC. Function Compute (FC) pulls images through this network.</para>
                        /// </summary>
                        [NameInMap("networkConfig")]
                        [Validation(Required=false)]
                        public ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfigNetworkConfig NetworkConfig { get; set; }
                        public class ListMcpsResponseBodyItemsDeploymentConfigContainerConfigurationRegistryConfigNetworkConfig : TeaModel {
                            /// <summary>
                            /// <para>The ID of the security group used to pull images.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>sg-example</para>
                            /// </summary>
                            [NameInMap("securityGroupId")]
                            [Validation(Required=false)]
                            public string SecurityGroupId { get; set; }

                            /// <summary>
                            /// <para>The ID of the vSwitch used to pull images.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>vsw-example</para>
                            /// </summary>
                            [NameInMap("vSwitchId")]
                            [Validation(Required=false)]
                            public string VSwitchId { get; set; }

                            /// <summary>
                            /// <para>The ID of the VPC where the image repository resides.</para>
                            /// 
                            /// <b>Example:</b>
                            /// <para>vpc-example</para>
                            /// </summary>
                            [NameInMap("vpcId")]
                            [Validation(Required=false)]
                            public string VpcId { get; set; }

                        }

                    }

                    /// <summary>
                    /// <para>The container source type. Currently fixed to CONTAINER_IMAGE.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CONTAINER_IMAGE</para>
                    /// </summary>
                    [NameInMap("sourceType")]
                    [Validation(Required=false)]
                    public string SourceType { get; set; }

                }

                /// <summary>
                /// <para>The hook configuration.</para>
                /// </summary>
                [NameInMap("hookConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigHookConfiguration HookConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigHookConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The ordered hook list. Executes PRE_LIST_TOOLS, PRE_CALL_TOOL, POST_LIST_TOOLS, and POST_CALL_TOOL hooks in the array order.</para>
                    /// </summary>
                    [NameInMap("hooks")]
                    [Validation(Required=false)]
                    public List<ListMcpsResponseBodyItemsDeploymentConfigHookConfigurationHooks> Hooks { get; set; }
                    public class ListMcpsResponseBodyItemsDeploymentConfigHookConfigurationHooks : TeaModel {
                        /// <summary>
                        /// <para>The hook API version.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1.0</para>
                        /// </summary>
                        [NameInMap("apiVersion")]
                        [Validation(Required=false)]
                        public string ApiVersion { get; set; }

                        /// <summary>
                        /// <para>The hook description.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Record MCP tool invocation</para>
                        /// </summary>
                        [NameInMap("description")]
                        [Validation(Required=false)]
                        public string Description { get; set; }

                        /// <summary>
                        /// <para>Specifies whether the hook is enabled.</para>
                        /// </summary>
                        [NameInMap("enabled")]
                        [Validation(Required=false)]
                        public bool? Enabled { get; set; }

                        /// <summary>
                        /// <para>The hook event.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>PRE_CALL_TOOL</para>
                        /// </summary>
                        [NameInMap("event")]
                        [Validation(Required=false)]
                        public string Event { get; set; }

                        /// <summary>
                        /// <para>The hook request headers.</para>
                        /// </summary>
                        [NameInMap("headers")]
                        [Validation(Required=false)]
                        public Dictionary<string, string> Headers { get; set; }

                        /// <summary>
                        /// <para>The hook timeout. The unit is milliseconds.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>3000</para>
                        /// </summary>
                        [NameInMap("timeout")]
                        [Validation(Required=false)]
                        public int? Timeout { get; set; }

                        /// <summary>
                        /// <para>The hook callback URL.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="https://example.com/mcp-hook">https://example.com/mcp-hook</a></para>
                        /// </summary>
                        [NameInMap("url")]
                        [Validation(Required=false)]
                        public string Url { get; set; }

                    }

                }

                /// <summary>
                /// <para>The log configuration.</para>
                /// </summary>
                [NameInMap("logConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigLogConfiguration LogConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigLogConfiguration : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to collect instance metrics.</para>
                    /// </summary>
                    [NameInMap("enableInstanceMetrics")]
                    [Validation(Required=false)]
                    public bool? EnableInstanceMetrics { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to collect request metrics.</para>
                    /// </summary>
                    [NameInMap("enableRequestMetrics")]
                    [Validation(Required=false)]
                    public bool? EnableRequestMetrics { get; set; }

                    /// <summary>
                    /// <para>The start rule for splitting Function Compute logs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>DefaultRegex</para>
                    /// </summary>
                    [NameInMap("logBeginRule")]
                    [Validation(Required=false)]
                    public string LogBeginRule { get; set; }

                    /// <summary>
                    /// <para>The name of the Logstore.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp-logs</para>
                    /// </summary>
                    [NameInMap("logstore")]
                    [Validation(Required=false)]
                    public string Logstore { get; set; }

                    /// <summary>
                    /// <para>The name of the Simple Log Service project.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>agentcore-mcp-logs</para>
                    /// </summary>
                    [NameInMap("project")]
                    [Validation(Required=false)]
                    public string Project { get; set; }

                }

                /// <summary>
                /// <para>The MCP session configuration.</para>
                /// </summary>
                [NameInMap("mcpConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigMcpConfiguration McpConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigMcpConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The MCP endpoint path, such as /mcp or /sse.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/mcp</para>
                    /// </summary>
                    [NameInMap("endpointPath")]
                    [Validation(Required=false)]
                    public string EndpointPath { get; set; }

                    /// <summary>
                    /// <para>Currently fixed at 1.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("sessionConcurrencyPerInstance")]
                    [Validation(Required=false)]
                    public int? SessionConcurrencyPerInstance { get; set; }

                    /// <summary>
                    /// <para>The session idle timeout period, in seconds. Default value: 1800.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1800</para>
                    /// </summary>
                    [NameInMap("sessionIdleTimeoutSeconds")]
                    [Validation(Required=false)]
                    public int? SessionIdleTimeoutSeconds { get; set; }

                    /// <summary>
                    /// <para>The maximum session lifetime, in seconds. Default value: 21600.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>21600</para>
                    /// </summary>
                    [NameInMap("sessionMaxLifetimeSeconds")]
                    [Validation(Required=false)]
                    public int? SessionMaxLifetimeSeconds { get; set; }

                    /// <summary>
                    /// <para>Applicable only to StreamableHTTP. Default value for creation: STATEFUL. If omitted during an update, the original value is retained. STATELESS disables Function Compute session affinity, and the stdio gateway does not enable stateful mode. Native HTTP services must support stateless MCP.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>STATEFUL</para>
                    /// </summary>
                    [NameInMap("sessionMode")]
                    [Validation(Required=false)]
                    public string SessionMode { get; set; }

                }

                /// <summary>
                /// <para>The NAS storage configuration.</para>
                /// </summary>
                [NameInMap("nasConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigNasConfiguration NasConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigNasConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The user group ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1000</para>
                    /// </summary>
                    [NameInMap("groupId")]
                    [Validation(Required=false)]
                    public int? GroupId { get; set; }

                    /// <summary>
                    /// <para>The list of NAS mount targets.</para>
                    /// </summary>
                    [NameInMap("mountPoints")]
                    [Validation(Required=false)]
                    public List<ListMcpsResponseBodyItemsDeploymentConfigNasConfigurationMountPoints> MountPoints { get; set; }
                    public class ListMcpsResponseBodyItemsDeploymentConfigNasConfigurationMountPoints : TeaModel {
                        /// <summary>
                        /// <para>Specifies whether to enable TLS.</para>
                        /// </summary>
                        [NameInMap("enableTls")]
                        [Validation(Required=false)]
                        public bool? EnableTls { get; set; }

                        /// <summary>
                        /// <para>The local mount directory.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/mnt/data</para>
                        /// </summary>
                        [NameInMap("mountDir")]
                        [Validation(Required=false)]
                        public string MountDir { get; set; }

                        /// <summary>
                        /// <para>The NAS server address.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>example.cn-hangzhou.nas.aliyuncs.com</para>
                        /// </summary>
                        [NameInMap("serverAddr")]
                        [Validation(Required=false)]
                        public string ServerAddr { get; set; }

                    }

                    /// <summary>
                    /// <para>The user ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1000</para>
                    /// </summary>
                    [NameInMap("userId")]
                    [Validation(Required=false)]
                    public int? UserId { get; set; }

                }

                /// <summary>
                /// <para>The network configuration.</para>
                /// </summary>
                [NameInMap("networkConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigNetworkConfiguration NetworkConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigNetworkConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The network mode.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PUBLIC</para>
                    /// </summary>
                    [NameInMap("networkMode")]
                    [Validation(Required=false)]
                    public string NetworkMode { get; set; }

                    /// <summary>
                    /// <para>The ID of the security group.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-example</para>
                    /// </summary>
                    [NameInMap("securityGroupId")]
                    [Validation(Required=false)]
                    public string SecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>The list of vSwitch IDs.</para>
                    /// </summary>
                    [NameInMap("vSwitchIds")]
                    [Validation(Required=false)]
                    public List<string> VSwitchIds { get; set; }

                    /// <summary>
                    /// <para>The ID of the VPC.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vpc-example</para>
                    /// </summary>
                    [NameInMap("vpcId")]
                    [Validation(Required=false)]
                    public string VpcId { get; set; }

                }

                /// <summary>
                /// <para>The OSS mount configuration.</para>
                /// </summary>
                [NameInMap("ossMountConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigOssMountConfiguration OssMountConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigOssMountConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The OSS mount points list.</para>
                    /// </summary>
                    [NameInMap("mountPoints")]
                    [Validation(Required=false)]
                    public List<ListMcpsResponseBodyItemsDeploymentConfigOssMountConfigurationMountPoints> MountPoints { get; set; }
                    public class ListMcpsResponseBodyItemsDeploymentConfigOssMountConfigurationMountPoints : TeaModel {
                        /// <summary>
                        /// <para>The OSS bucket name.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>example-bucket</para>
                        /// </summary>
                        [NameInMap("bucketName")]
                        [Validation(Required=false)]
                        public string BucketName { get; set; }

                        /// <summary>
                        /// <para>The OSS bucket path.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/data</para>
                        /// </summary>
                        [NameInMap("bucketPath")]
                        [Validation(Required=false)]
                        public string BucketPath { get; set; }

                        /// <summary>
                        /// <para>The OSS service access endpoint.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para><a href="https://oss-cn-hangzhou.aliyuncs.com">https://oss-cn-hangzhou.aliyuncs.com</a></para>
                        /// </summary>
                        [NameInMap("endpoint")]
                        [Validation(Required=false)]
                        public string Endpoint { get; set; }

                        /// <summary>
                        /// <para>The local mount directory.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/mnt/data</para>
                        /// </summary>
                        [NameInMap("mountDir")]
                        [Validation(Required=false)]
                        public string MountDir { get; set; }

                        /// <summary>
                        /// <para>Specifies whether the mount point is read-only.</para>
                        /// </summary>
                        [NameInMap("readOnly")]
                        [Validation(Required=false)]
                        public bool? ReadOnly { get; set; }

                    }

                }

                /// <summary>
                /// <para>The parameter transformation and result enhancement configuration.</para>
                /// </summary>
                [NameInMap("parameterTransformConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigParameterTransformConfiguration ParameterTransformConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigParameterTransformConfiguration : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether parameter transformation and result enhancement are enabled.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The reserved reference for the parameter transformation and result enhancement rule set.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rules-1</para>
                    /// </summary>
                    [NameInMap("ruleSetId")]
                    [Validation(Required=false)]
                    public string RuleSetId { get; set; }

                    /// <summary>
                    /// <para>The transformation rule version.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("version")]
                    [Validation(Required=false)]
                    public string Version { get; set; }

                }

                /// <summary>
                /// <para>The MCP proxy configuration.</para>
                /// </summary>
                [NameInMap("proxyConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigProxyConfiguration ProxyConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigProxyConfiguration : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether the MCP proxy is enabled.</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                }

                /// <summary>
                /// <para>The runtime and resource configuration.</para>
                /// </summary>
                [NameInMap("runtimeConfiguration")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsDeploymentConfigRuntimeConfiguration RuntimeConfiguration { get; set; }
                public class ListMcpsResponseBodyItemsDeploymentConfigRuntimeConfiguration : TeaModel {
                    /// <summary>
                    /// <para>The CPU size, in cores. Default value: 0.25.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.25</para>
                    /// </summary>
                    [NameInMap("cpu")]
                    [Validation(Required=false)]
                    public double? Cpu { get; set; }

                    /// <summary>
                    /// <para>The size of the ephemeral disk, in MB. Valid values: 512 and 10240.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>512</para>
                    /// </summary>
                    [NameInMap("diskSize")]
                    [Validation(Required=false)]
                    public int? DiskSize { get; set; }

                    /// <summary>
                    /// <para>The environment variables.</para>
                    /// </summary>
                    [NameInMap("environmentVariables")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> EnvironmentVariables { get; set; }

                    /// <summary>
                    /// <para>The ARN of the RAM role used by user code to access downstream Alibaba Cloud resources.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs:ram::1234567890123456:role/agentcore-mcp-execution</para>
                    /// </summary>
                    [NameInMap("executionRoleArn")]
                    [Validation(Required=false)]
                    public string ExecutionRoleArn { get; set; }

                    /// <summary>
                    /// <para>Default value: 200.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>200</para>
                    /// </summary>
                    [NameInMap("instanceConcurrency")]
                    [Validation(Required=false)]
                    public int? InstanceConcurrency { get; set; }

                    /// <summary>
                    /// <para>The memory size, in MB. Default value: 512.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>512</para>
                    /// </summary>
                    [NameInMap("memory")]
                    [Validation(Required=false)]
                    public int? Memory { get; set; }

                    /// <summary>
                    /// <para>Default value: 9000.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>9000</para>
                    /// </summary>
                    [NameInMap("port")]
                    [Validation(Required=false)]
                    public int? Port { get; set; }

                    /// <summary>
                    /// <para>The timeout period, in seconds. Default value: 300.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>300</para>
                    /// </summary>
                    [NameInMap("timeout")]
                    [Validation(Required=false)]
                    public int? Timeout { get; set; }

                }

            }

            /// <summary>
            /// <para>The description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>A sample description that illustrates the purpose of the resource</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The MCP endpoint that can be invoked by users or agents. This field is empty before the deployment is completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/mcp">https://example.com/mcp</a></para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The name of the Function Compute function corresponding to the CODE_PACKAGE MCP. This field is empty before deployment is complete or for other MCP types.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agentcore-mcp-example</para>
            /// </summary>
            [NameInMap("functionName")]
            [Validation(Required=false)]
            public string FunctionName { get; set; }

            /// <summary>
            /// <para>The ID of the most recent tool validation for the current target assembly.</para>
            /// 
            /// <b>Example:</b>
            /// <para>val-1234567890</para>
            /// </summary>
            [NameInMap("lastValidationId")]
            [Validation(Required=false)]
            public string LastValidationId { get; set; }

            /// <summary>
            /// <para>The validation status of the current target assembly. Valid values: PENDING, RUNNING, PAUSED, COMPLETED, PARTIAL_FAILED, FAILED, and CANCELED. After a batch task is completed, the status is determined as COMPLETED or PARTIAL_FAILED based on the result of the current MCP. To view details, call the GetMcp operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETED</para>
            /// </summary>
            [NameInMap("lastValidationStatus")]
            [Validation(Required=false)]
            public string LastValidationStatus { get; set; }

            /// <summary>
            /// <para>The MCP source marketplace template.</para>
            /// </summary>
            [NameInMap("marketSource")]
            [Validation(Required=false)]
            public ListMcpsResponseBodyItemsMarketSource MarketSource { get; set; }
            public class ListMcpsResponseBodyItemsMarketSource : TeaModel {
                /// <summary>
                /// <para>The MCP marketplace template ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>market-1</para>
                /// </summary>
                [NameInMap("marketItemId")]
                [Validation(Required=false)]
                public string MarketItemId { get; set; }

            }

            /// <summary>
            /// <para>The MCP service ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mcp-1234567890abcdef</para>
            /// </summary>
            [NameInMap("mcpServerId")]
            [Validation(Required=false)]
            public string McpServerId { get; set; }

            /// <summary>
            /// <para>The name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mcp-example</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The official usage tag, which is managed by the server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>KNOWLEDGE_BASE</para>
            /// </summary>
            [NameInMap("officialTag")]
            [Validation(Required=false)]
            public string OfficialTag { get; set; }

            /// <summary>
            /// <para>Reuses the read-only progress of existing release tasks. It does not change the primary status of the resource and is empty when there is no historical operation information.</para>
            /// </summary>
            [NameInMap("operation")]
            [Validation(Required=false)]
            public ListMcpsResponseBodyItemsOperation Operation { get; set; }
            public class ListMcpsResponseBodyItemsOperation : TeaModel {
                /// <summary>
                /// <para>The desensitized error of the current publish operation. This field indicates gateway or production link failures that occur after the origin server validation passes.</para>
                /// </summary>
                [NameInMap("error")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsOperationError Error { get; set; }
                public class ListMcpsResponseBodyItemsOperationError : TeaModel {
                    /// <summary>
                    /// <para>Returns only bounded diagnostic codes and does not return the original error body from the origin.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PROBE_TIMEOUT</para>
                    /// </summary>
                    [NameInMap("code")]
                    [Validation(Required=false)]
                    public string Code { get; set; }

                    /// <summary>
                    /// <para>The necessary diagnostics that are trimmed and desensitized, excluding credentials or original responses.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>The probe deadline was exceeded.</para>
                    /// </summary>
                    [NameInMap("message")]
                    [Validation(Required=false)]
                    public string Message { get; set; }

                    /// <summary>
                    /// <para>Indicates whether it is suitable to retry according to a restricted policy. It does not trigger automatic retries.</para>
                    /// </summary>
                    [NameInMap("retryable")]
                    [Validation(Required=false)]
                    public bool? Retryable { get; set; }

                    /// <summary>
                    /// <para>MAGIC, ROUTER, NETWORK, ORIGIN, or UNKNOWN. It is determined only based on actual evidence.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>UNKNOWN</para>
                    /// </summary>
                    [NameInMap("source")]
                    [Validation(Required=false)]
                    public string Source { get; set; }

                    /// <summary>
                    /// <para>The detection or release stage where the error occurred.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>INITIALIZE</para>
                    /// </summary>
                    [NameInMap("stage")]
                    [Validation(Required=false)]
                    public string Stage { get; set; }

                }

                /// <summary>
                /// <para>The identifier of the current or most recent release operation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3541f1af-87cc-45d1-a28e-94ec5633b931</para>
                /// </summary>
                [NameInMap("operationId")]
                [Validation(Required=false)]
                public string OperationId { get; set; }

                /// <summary>
                /// <para>Compute deployment, origin verification, summary saving, gateway release, ingress credential synchronization, formal link verification, or deployment submission. Old tasks retain their original stage semantics.</para>
                /// 
                /// <b>Example:</b>
                /// <para>VALIDATE_ORIGIN</para>
                /// </summary>
                [NameInMap("stage")]
                [Validation(Required=false)]
                public string Stage { get; set; }

                /// <summary>
                /// <para>PENDING, RUNNING, SUCCEEDED, or FAILED.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RUNNING</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>Currently PUBLISH.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PUBLISH</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The time in ISO 8601 UTC format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-19T08:30:00Z</para>
                /// </summary>
                [NameInMap("updatedAt")]
                [Validation(Required=false)]
                public string UpdatedAt { get; set; }

            }

            /// <summary>
            /// <para>The ID of the most recent virtual MCP publish task. You can use this ID to query and locate asynchronous publish results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task-1234567890</para>
            /// </summary>
            [NameInMap("operationTaskId")]
            [Validation(Required=false)]
            public string OperationTaskId { get; set; }

            /// <summary>
            /// <para>Returns the minimal origin verification summary of the most recent task only for code deployment. It is empty for direct proxy and HTTP-to-MCP. Queries do not trigger probing.</para>
            /// </summary>
            [NameInMap("originProbe")]
            [Validation(Required=false)]
            public ListMcpsResponseBodyItemsOriginProbe OriginProbe { get; set; }
            public class ListMcpsResponseBodyItemsOriginProbe : TeaModel {
                /// <summary>
                /// <para>Returned only for CODE_PACKAGE. It is cleared when a new task starts and is empty if no verification has been performed or if the old task did not perform verification. If a subsequent release fails, this summary is retained, which does not indicate real-time health or the active version status.</para>
                /// </summary>
                [NameInMap("lastResult")]
                [Validation(Required=false)]
                public ListMcpsResponseBodyItemsOriginProbeLastResult LastResult { get; set; }
                public class ListMcpsResponseBodyItemsOriginProbeLastResult : TeaModel {
                    /// <summary>
                    /// <para>The actual configuration confirmed by evidence in this verification. It is empty when no confirmed information is available and is not inferred from the expected configuration.</para>
                    /// </summary>
                    [NameInMap("actualConfiguration")]
                    [Validation(Required=false)]
                    public ListMcpsResponseBodyItemsOriginProbeLastResultActualConfiguration ActualConfiguration { get; set; }
                    public class ListMcpsResponseBodyItemsOriginProbeLastResultActualConfiguration : TeaModel {
                        /// <summary>
                        /// <para>The verified legacy or modern policy. It is empty when not confirmed.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>modern</para>
                        /// </summary>
                        [NameInMap("backendMcpProtocol")]
                        [Validation(Required=false)]
                        public string BackendMcpProtocol { get; set; }

                        /// <summary>
                        /// <para>The verified SSE or StreamableHTTP. It is empty when not confirmed.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>StreamableHTTP</para>
                        /// </summary>
                        [NameInMap("protocol")]
                        [Validation(Required=false)]
                        public string Protocol { get; set; }

                        /// <summary>
                        /// <para>The actual negotiated or selected and verified date version. It is empty when not confirmed.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>2025-03-26</para>
                        /// </summary>
                        [NameInMap("protocolVersion")]
                        [Validation(Required=false)]
                        public string ProtocolVersion { get; set; }

                        /// <summary>
                        /// <para>STATEFUL, STATELESS, or NOT_APPLICABLE. It is empty when not confirmed.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>STATELESS</para>
                        /// </summary>
                        [NameInMap("sessionMode")]
                        [Validation(Required=false)]
                        public string SessionMode { get; set; }

                    }

                    /// <summary>
                    /// <para>Empty upon success. It only saves the desensitized diagnostics required for this verification.</para>
                    /// </summary>
                    [NameInMap("error")]
                    [Validation(Required=false)]
                    public ListMcpsResponseBodyItemsOriginProbeLastResultError Error { get; set; }
                    public class ListMcpsResponseBodyItemsOriginProbeLastResultError : TeaModel {
                        /// <summary>
                        /// <para>Returns only bounded diagnostic codes and does not return the original error body from the origin.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>PROBE_TIMEOUT</para>
                        /// </summary>
                        [NameInMap("code")]
                        [Validation(Required=false)]
                        public string Code { get; set; }

                        /// <summary>
                        /// <para>The necessary diagnostics that are trimmed and desensitized, excluding credentials or original responses.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>The probe deadline was exceeded.</para>
                        /// </summary>
                        [NameInMap("message")]
                        [Validation(Required=false)]
                        public string Message { get; set; }

                        /// <summary>
                        /// <para>Indicates whether it is suitable to retry according to a restricted policy. It does not trigger automatic retries.</para>
                        /// </summary>
                        [NameInMap("retryable")]
                        [Validation(Required=false)]
                        public bool? Retryable { get; set; }

                        /// <summary>
                        /// <para>MAGIC, ROUTER, NETWORK, ORIGIN, or UNKNOWN. It is determined only based on actual evidence.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>UNKNOWN</para>
                        /// </summary>
                        [NameInMap("source")]
                        [Validation(Required=false)]
                        public string Source { get; set; }

                        /// <summary>
                        /// <para>The detection or release stage where the error occurred.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>INITIALIZE</para>
                        /// </summary>
                        [NameInMap("stage")]
                        [Validation(Required=false)]
                        public string Stage { get; set; }

                    }

                    /// <summary>
                    /// <para>The time of this origin verification in ISO 8601 UTC format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-11-19T08:30:00Z</para>
                    /// </summary>
                    [NameInMap("probedAt")]
                    [Validation(Required=false)]
                    public string ProbedAt { get; set; }

                    /// <summary>
                    /// <para>CONNECT, DISCOVER, INITIALIZE, SESSION_CHECK, CLEANUP, or COMPLETE.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>COMPLETE</para>
                    /// </summary>
                    [NameInMap("stage")]
                    [Validation(Required=false)]
                    public string Stage { get; set; }

                    /// <summary>
                    /// <para>SUCCESS or FAILED. It is SUCCESS if the protocol and applicable session checks pass. Not declaring any capabilities does not affect the pass status.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SUCCESS</para>
                    /// </summary>
                    [NameInMap("status")]
                    [Validation(Required=false)]
                    public string Status { get; set; }

                }

            }

            /// <summary>
            /// <para>The optional saved origin MCP protocol date display metadata in YYYY-MM-DD format. It can be specified during creation and modified during updates. If omitted during an update, the current value is retained. It is only used for saving and displaying information. It is not a software version, does not restrict the external gateway protocol, does not control backend requests, and does not indicate that real-time verification has passed. Returns null if omitted during creation and not updated, historically missing, or HTTP_TO_MCP. No default value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-03-26</para>
            /// </summary>
            [NameInMap("originProtocolVersion")]
            [Validation(Required=false)]
            public string OriginProtocolVersion { get; set; }

            /// <summary>
            /// <para>The access permission mode. PUBLIC indicates public access. CONTROLLED indicates access controlled by permission rules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CONTROLLED</para>
            /// </summary>
            [NameInMap("permissionMode")]
            [Validation(Required=false)]
            public string PermissionMode { get; set; }

            /// <summary>
            /// <para>The MCP protocol.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SSE</para>
            /// </summary>
            [NameInMap("protocol")]
            [Validation(Required=false)]
            public string Protocol { get; set; }

            /// <summary>
            /// <para>Read-only. Records the image address and digest read from Function Compute (FC) for the current active deployment. The deployment still uses the tag in deploymentConfig.containerConfiguration.image. This field is not used as a deployment input parameter. This field is empty when the deployment is not yet active or the image digest is not obtained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>registry.example.com/mcp@sha256:0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("resolvedImageUri")]
            [Validation(Required=false)]
            public string ResolvedImageUri { get; set; }

            /// <summary>
            /// <para>The target revision number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

            /// <summary>
            /// <para>The number of selected sources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("sourceCount")]
            [Validation(Required=false)]
            public int? SourceCount { get; set; }

            /// <summary>
            /// <para>The status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CREATING</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The reason for the status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Resource processing is complete</para>
            /// </summary>
            [NameInMap("statusReason")]
            [Validation(Required=false)]
            public string StatusReason { get; set; }

            /// <summary>
            /// <para>The security reason code for the virtual MCP publish failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PublishFailed</para>
            /// </summary>
            [NameInMap("statusReasonCode")]
            [Validation(Required=false)]
            public string StatusReasonCode { get; set; }

            /// <summary>
            /// <para>The Swagger configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;type&quot;:&quot;object&quot;}</para>
            /// </summary>
            [NameInMap("swaggerConfig")]
            [Validation(Required=false)]
            public string SwaggerConfig { get; set; }

            /// <summary>
            /// <para>The number of selected tools.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("toolCount")]
            [Validation(Required=false)]
            public int? ToolCount { get; set; }

            /// <summary>
            /// <para>The type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>file</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The time when the MCP was last updated, in ISO 8601 UTC format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-08-23T01:00:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

            /// <summary>
            /// <para>Indicates whether the MCP is still subject to the usage constraints of the official template.</para>
            /// </summary>
            [NameInMap("usageActive")]
            [Validation(Required=false)]
            public bool? UsageActive { get; set; }

            /// <summary>
            /// <para>The target sources and tool selection. This field is returned only when includeVirtualConfig is set to true.</para>
            /// </summary>
            [NameInMap("virtualConfig")]
            [Validation(Required=false)]
            public ListMcpsResponseBodyItemsVirtualConfig VirtualConfig { get; set; }
            public class ListMcpsResponseBodyItemsVirtualConfig : TeaModel {
                /// <summary>
                /// <para>The source MCPs selected for the virtual MCP. This field is required for virtual MCPs. Specify 1 to 10 different source MCPs.</para>
                /// </summary>
                [NameInMap("sources")]
                [Validation(Required=false)]
                public List<ListMcpsResponseBodyItemsVirtualConfigSources> Sources { get; set; }
                public class ListMcpsResponseBodyItemsVirtualConfigSources : TeaModel {
                    /// <summary>
                    /// <para>The source MCP ID in the current workspace. This field is required for virtual MCPs.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp-server-source-1</para>
                    /// </summary>
                    [NameInMap("mcpServerId")]
                    [Validation(Required=false)]
                    public string McpServerId { get; set; }

                    /// <summary>
                    /// <para>The manually selected tools. This field is required for virtual MCPs. Specify at least one tool per source and up to 100 tools across all sources.</para>
                    /// </summary>
                    [NameInMap("tools")]
                    [Validation(Required=false)]
                    public List<ListMcpsResponseBodyItemsVirtualConfigSourcesTools> Tools { get; set; }
                    public class ListMcpsResponseBodyItemsVirtualConfigSourcesTools : TeaModel {
                        /// <summary>
                        /// <para>The definition digest obtained from the ListMcpTools operation or validation results of the source MCP. This field is required for virtual MCPs. The client must pass this value back as is without calculating it. It is used only to manually update the validation baseline and does not freeze the runtime schema.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</para>
                        /// </summary>
                        [NameInMap("expectedDigest")]
                        [Validation(Required=false)]
                        public string ExpectedDigest { get; set; }

                        /// <summary>
                        /// <para>The name of the source tool. This field is required for virtual MCPs.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>get-current-time</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                }

            }

        }

        /// <summary>
        /// <para>The maximum number of entries to return per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Request processed successfully</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>next-page-token</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-47A8-90AB-CDEF12345678</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
