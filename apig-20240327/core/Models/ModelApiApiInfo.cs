// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ModelApiApiInfo : TeaModel {
        /// <summary>
        /// <para>The collection of agent protocols for the model API.</para>
        /// </summary>
        [NameInMap("agentProtocols")]
        [Validation(Required=false)]
        public List<string> AgentProtocols { get; set; }

        /// <summary>
        /// <para>The API base path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/v1</para>
        /// </summary>
        [NameInMap("basePath")]
        [Validation(Required=false)]
        public string BasePath { get; set; }

        /// <summary>
        /// <para>The read-only association identifier for creation requests. Returned only within approximately 24 hours after the first persistence upon successful authentication and when uniquely associated with the same instance. Omitted for historical, expired, or ambiguous cases. Do not use this to determine whether publishing or authorization succeeded, and it does not replace idempotent creation records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b1907ca4-952c-4c5f-8d1f-0aa6ae339c96</para>
        /// </summary>
        [NameInMap("creationClientToken")]
        [Validation(Required=false)]
        public string CreationClientToken { get; set; }

        /// <summary>
        /// <para>The read-only and optional deletion status of the new model API. Deleting indicates that the deletion request is accepted but not yet completed. DeleteFailed indicates that the background deletion failed, and you can retry the DeleteModelApi operation with the original clientToken. This field is not returned for normal publishing and historical offlining. The absence of this field does not indicate that the deletion is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Deleting</para>
        /// </summary>
        [NameInMap("deleteStatus")]
        [Validation(Required=false)]
        public string DeleteStatus { get; set; }

        /// <summary>
        /// <para>The publication status of the API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;example-scope&quot;:{&quot;deployedCnt&quot;:1,&quot;cnt&quot;:1}}</para>
        /// </summary>
        [NameInMap("deployCntMap")]
        [Validation(Required=false)]
        public Dictionary<string, ModelApiApiInfoDeployCntMapValue> DeployCntMap { get; set; }

        /// <summary>
        /// <para>The read-only reason for publishing or deletion failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The model configuration is unavailable</para>
        /// </summary>
        [NameInMap("deployErrorMessage")]
        [Validation(Required=false)]
        public string DeployErrorMessage { get; set; }

        /// <summary>
        /// <para>The API description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Model API for business integration</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The selected domain IDs.</para>
        /// </summary>
        [NameInMap("domainIds")]
        [Validation(Required=false)]
        public List<string> DomainIds { get; set; }

        /// <summary>
        /// <para>The read-only domain name details and default domain name flag.</para>
        /// </summary>
        [NameInMap("domainInfos")]
        [Validation(Required=false)]
        public List<ModelApiDomainInfo> DomainInfos { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable authentication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enableAuth")]
        [Validation(Required=false)]
        public bool? EnableAuth { get; set; }

        /// <summary>
        /// <para>The read-only default environment ID of the bound instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>env-d00000000000000000000</para>
        /// </summary>
        [NameInMap("environmentId")]
        [Validation(Required=false)]
        public string EnvironmentId { get; set; }

        /// <summary>
        /// <para>The ID of the gateway instance to which the API belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-d00000000000000000000</para>
        /// </summary>
        [NameInMap("gatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The read-only information of the bound instance.</para>
        /// </summary>
        [NameInMap("gatewayInfo")]
        [Validation(Required=false)]
        public GatewayInfo GatewayInfo { get; set; }

        /// <summary>
        /// <para>The model API ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>api-xxx</para>
        /// </summary>
        [NameInMap("httpApiId")]
        [Validation(Required=false)]
        public string HttpApiId { get; set; }

        /// <summary>
        /// <para>The HTTP ingress API information.</para>
        /// </summary>
        [NameInMap("ingressInfo")]
        [Validation(Required=false)]
        public ModelApiApiInfoIngressInfo IngressInfo { get; set; }
        public class ModelApiApiInfoIngressInfo : TeaModel {
            /// <summary>
            /// <para>The environment context.</para>
            /// </summary>
            [NameInMap("environmentInfo")]
            [Validation(Required=false)]
            public ModelApiApiInfoIngressInfoEnvironmentInfo EnvironmentInfo { get; set; }
            public class ModelApiApiInfoIngressInfoEnvironmentInfo : TeaModel {
                /// <summary>
                /// <para>The environment ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>env-d00000000000000000000</para>
                /// </summary>
                [NameInMap("environmentId")]
                [Validation(Required=false)]
                public string EnvironmentId { get; set; }

            }

            /// <summary>
            /// <para>The ingress class to listen on.</para>
            /// 
            /// <b>Example:</b>
            /// <para>apig</para>
            /// </summary>
            [NameInMap("ingressClass")]
            [Validation(Required=false)]
            public string IngressClass { get; set; }

            /// <summary>
            /// <para>The Kubernetes cluster information.</para>
            /// </summary>
            [NameInMap("k8sClusterInfo")]
            [Validation(Required=false)]
            public ModelApiApiInfoIngressInfoK8sClusterInfo K8sClusterInfo { get; set; }
            public class ModelApiApiInfoIngressInfoK8sClusterInfo : TeaModel {
                /// <summary>
                /// <para>The cluster ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c00000000000000000000000000000001</para>
                /// </summary>
                [NameInMap("clusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to update the IP address in the ingress status.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("overrideIngressIp")]
            [Validation(Required=false)]
            public bool? OverrideIngressIp { get; set; }

            /// <summary>
            /// <para>The source ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>src-d00000000000000000000</para>
            /// </summary>
            [NameInMap("sourceId")]
            [Validation(Required=false)]
            public string SourceId { get; set; }

            /// <summary>
            /// <para>The namespace to watch.</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("watchNamespace")]
            [Validation(Required=false)]
            public string WatchNamespace { get; set; }

        }

        /// <summary>
        /// <para>The public selection information of the model API.</para>
        /// </summary>
        [NameInMap("modelApiInfo")]
        [Validation(Required=false)]
        public ModelApiApiInfoModelApiInfo ModelApiInfo { get; set; }
        public class ModelApiApiInfoModelApiInfo : TeaModel {
            /// <summary>
            /// <para>The save state of the direct supply fallback. A value of false indicates that it is disabled. This only reflects the saved configuration and does not indicate successful publication or activation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("directSupplyFallbackEnabled")]
            [Validation(Required=false)]
            public bool? DirectSupplyFallbackEnabled { get; set; }

            /// <summary>
            /// <para>The model exposure mode. Only SELECTED is supported in the first phase.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECTED</para>
            /// </summary>
            [NameInMap("exposureMode")]
            [Validation(Required=false)]
            public string ExposureMode { get; set; }

            /// <summary>
            /// <para>The model selection configuration.</para>
            /// </summary>
            [NameInMap("modelSelection")]
            [Validation(Required=false)]
            public ModelSelection ModelSelection { get; set; }

            /// <summary>
            /// <para>The read-only collection of public models in the current configuration. The edit source of modelSelection is retained, and the successful online collection is still subject to publishedEndpoints.</para>
            /// </summary>
            [NameInMap("resolvedModelSelection")]
            [Validation(Required=false)]
            public ModelApiApiInfoModelApiInfoResolvedModelSelection ResolvedModelSelection { get; set; }
            public class ModelApiApiInfoModelApiInfoResolvedModelSelection : TeaModel {
                /// <summary>
                /// <para>Specifies whether the group expansion collection of the current configuration is completely read. The value is true and the array is empty for a completely empty group. The value is false for missing, illegal groups, or read failures. This does not represent the online publication or consumer permission status.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("complete")]
                [Validation(Required=false)]
                public bool? Complete { get; set; }

                /// <summary>
                /// <para>The model identities publicly selected in the current configuration, stably sorted and deduplicated. Logical models retain their own IDs and do not include fallback-only targets or underlying execution cards of logical models. This is an empty array when complete is false, which cannot be interpreted as zero models.</para>
                /// </summary>
                [NameInMap("modelCardIds")]
                [Validation(Required=false)]
                public List<string> ModelCardIds { get; set; }

            }

            /// <summary>
            /// <para>The routing mode. Only Direct is supported in the first phase.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Direct</para>
            /// </summary>
            [NameInMap("routingMode")]
            [Validation(Required=false)]
            public string RoutingMode { get; set; }

        }

        /// <summary>
        /// <para>The read-only runtime diagnostics information of the model card, derived from the original markers of the deployment configuration. This is used only for the readability and diagnosability of abnormal drafts.</para>
        /// </summary>
        [NameInMap("modelCardRuntimeDiagnostics")]
        [Validation(Required=false)]
        public List<ModelApiApiInfoModelCardRuntimeDiagnostics> ModelCardRuntimeDiagnostics { get; set; }
        public class ModelApiApiInfoModelCardRuntimeDiagnostics : TeaModel {
            /// <summary>
            /// <para>The index of the corresponding deployment configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("deployConfigIndex")]
            [Validation(Required=false)]
            public int? DeployConfigIndex { get; set; }

            /// <summary>
            /// <para>The gateway instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-d00000000000000000000</para>
            /// </summary>
            [NameInMap("gatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

            /// <summary>
            /// <para>Specifies whether the marker of the deployment configuration is an invalid configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("invalidConfiguration")]
            [Validation(Required=false)]
            public bool? InvalidConfiguration { get; set; }

            /// <summary>
            /// <para>The list of invalidity reasons.</para>
            /// </summary>
            [NameInMap("reasons")]
            [Validation(Required=false)]
            public List<string> Reasons { get; set; }

        }

        /// <summary>
        /// <para>The model category of the model API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Text</para>
        /// </summary>
        [NameInMap("modelCategory")]
        [Validation(Required=false)]
        public string ModelCategory { get; set; }

        /// <summary>
        /// <para>The API name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The inline configurations for AI request logs and AI security protection.</para>
        /// </summary>
        [NameInMap("policyConfigs")]
        [Validation(Required=false)]
        public List<ModelApiPolicyConfig> PolicyConfigs { get; set; }

        /// <summary>
        /// <para>The list of API protocols.</para>
        /// </summary>
        [NameInMap("protocols")]
        [Validation(Required=false)]
        public List<string> Protocols { get; set; }

        /// <summary>
        /// <para>The read-only collection of successfully published path-specific executable models. This collection is empty when the snapshot is missing and does not represent consumer permissions.</para>
        /// </summary>
        [NameInMap("publishedEndpoints")]
        [Validation(Required=false)]
        public List<ModelApiApiInfoPublishedEndpoints> PublishedEndpoints { get; set; }
        public class ModelApiApiInfoPublishedEndpoints : TeaModel {
            /// <summary>
            /// <para>The name of the successfully published built-in endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>model-responses</para>
            /// </summary>
            [NameInMap("endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The collection of executable ModelCard IDs successfully published for the path.</para>
            /// </summary>
            [NameInMap("modelCardIds")]
            [Validation(Required=false)]
            public List<string> ModelCardIds { get; set; }

        }

        /// <summary>
        /// <para>The read-only execution rules of the most recent successful publishing. Fallback order is not inferred when historical evidence is missing.</para>
        /// </summary>
        [NameInMap("publishedExecution")]
        [Validation(Required=false)]
        public ModelApiApiInfoPublishedExecution PublishedExecution { get; set; }
        public class ModelApiApiInfoPublishedExecution : TeaModel {
            /// <summary>
            /// <para>The published endpoints.</para>
            /// </summary>
            [NameInMap("endpoints")]
            [Validation(Required=false)]
            public List<ModelApiApiInfoPublishedExecutionEndpoints> Endpoints { get; set; }
            public class ModelApiApiInfoPublishedExecutionEndpoints : TeaModel {
                /// <summary>
                /// <para>The endpoint type. Valid values: standard and passthrough.</para>
                /// 
                /// <b>Example:</b>
                /// <para>standard</para>
                /// </summary>
                [NameInMap("deliveryMode")]
                [Validation(Required=false)]
                public string DeliveryMode { get; set; }

                /// <summary>
                /// <para>The name of the built-in endpoint.</para>
                /// 
                /// <b>Example:</b>
                /// <para>create-chat-completion</para>
                /// </summary>
                [NameInMap("endpoint")]
                [Validation(Required=false)]
                public string Endpoint { get; set; }

                /// <summary>
                /// <para>The entry models and exclusions under the endpoint.</para>
                /// </summary>
                [NameInMap("entries")]
                [Validation(Required=false)]
                public List<ModelApiApiInfoPublishedExecutionEndpointsEntries> Entries { get; set; }
                public class ModelApiApiInfoPublishedExecutionEndpointsEntries : TeaModel {
                    /// <summary>
                    /// <para>The platform tail status. Valid values: Disabled, Unsupported, Appended, or Deduplicated.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Appended</para>
                    /// </summary>
                    [NameInMap("directSupply")]
                    [Validation(Required=false)]
                    public string DirectSupply { get; set; }

                    /// <summary>
                    /// <para>The public platform tier selected in the last successful publication.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>aigw/pro</para>
                    /// </summary>
                    [NameInMap("directSupplyModel")]
                    [Validation(Required=false)]
                    public string DirectSupplyModel { get; set; }

                    /// <summary>
                    /// <para>The fallback targets ordered by attempt sequence. The platform tail is deduplicated based on existing execution rules.</para>
                    /// </summary>
                    [NameInMap("fallbacks")]
                    [Validation(Required=false)]
                    public List<ModelApiApiInfoPublishedExecutionEndpointsEntriesFallbacks> Fallbacks { get; set; }
                    public class ModelApiApiInfoPublishedExecutionEndpointsEntriesFallbacks : TeaModel {
                        /// <summary>
                        /// <para>The target path, which is set to /v1/chat/completions only when converting new Messages.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/v1/chat/completions</para>
                        /// </summary>
                        [NameInMap("convertTo")]
                        [Validation(Required=false)]
                        public string ConvertTo { get; set; }

                        /// <summary>
                        /// <para>The display name of the target.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>qwen-plus</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The invocation mode of the last successful publication. Valid values: native, convert. Omitted for legacy targets.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>convert</para>
                        /// </summary>
                        [NameInMap("protocolMode")]
                        [Validation(Required=false)]
                        public string ProtocolMode { get; set; }

                        /// <summary>
                        /// <para>The source of the fallback target. Valid values: Explicit, Logical, or Platform.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>Explicit</para>
                        /// </summary>
                        [NameInMap("source")]
                        [Validation(Required=false)]
                        public string Source { get; set; }

                    }

                    /// <summary>
                    /// <para>The ID of the selected entry model. Do not use this to infer consumer permissions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>msc-d00000000000000000000</para>
                    /// </summary>
                    [NameInMap("modelCardId")]
                    [Validation(Required=false)]
                    public string ModelCardId { get; set; }

                    /// <summary>
                    /// <para>The display name of the entry model.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>my-model</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The entry policy. Valid values: Direct, Mapping, Weighted, or Auto.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Direct</para>
                    /// </summary>
                    [NameInMap("policy")]
                    [Validation(Required=false)]
                    public string Policy { get; set; }

                    /// <summary>
                    /// <para>The primary targets or policy candidates, which do not represent the actual hit result of a specific request.</para>
                    /// </summary>
                    [NameInMap("primaryTargets")]
                    [Validation(Required=false)]
                    public List<ModelApiApiInfoPublishedExecutionEndpointsEntriesPrimaryTargets> PrimaryTargets { get; set; }
                    public class ModelApiApiInfoPublishedExecutionEndpointsEntriesPrimaryTargets : TeaModel {
                        /// <summary>
                        /// <para>The target path, which is set to /v1/chat/completions only when converting new Messages.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>/v1/chat/completions</para>
                        /// </summary>
                        [NameInMap("convertTo")]
                        [Validation(Required=false)]
                        public string ConvertTo { get; set; }

                        /// <summary>
                        /// <para>The display name of the target.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>qwen-plus</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The invocation mode of the last successful publication. Valid values: native, convert. Omitted for legacy targets.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>convert</para>
                        /// </summary>
                        [NameInMap("protocolMode")]
                        [Validation(Required=false)]
                        public string ProtocolMode { get; set; }

                        /// <summary>
                        /// <para>The Auto slot.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>standard</para>
                        /// </summary>
                        [NameInMap("slot")]
                        [Validation(Required=false)]
                        public string Slot { get; set; }

                        /// <summary>
                        /// <para>The weight of the positive weight target.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>80</para>
                        /// </summary>
                        [NameInMap("weight")]
                        [Validation(Required=false)]
                        public int? Weight { get; set; }

                    }

                    /// <summary>
                    /// <para>The reasons for being inactive or unconfigured.</para>
                    /// </summary>
                    [NameInMap("reasons")]
                    [Validation(Required=false)]
                    public List<ModelApiApiInfoPublishedExecutionEndpointsEntriesReasons> Reasons { get; set; }
                    public class ModelApiApiInfoPublishedExecutionEndpointsEntriesReasons : TeaModel {
                        /// <summary>
                        /// <para>The reason code. Valid values: NotConfigured, BackupFiltered, PrimaryUnavailable, or PolicyUnsupported.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>BackupFiltered</para>
                        /// </summary>
                        [NameInMap("code")]
                        [Validation(Required=false)]
                        public string Code { get; set; }

                        /// <summary>
                        /// <para>The display name of the filtered fallback.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>qwen-plus</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>The availability status of the most recent successful publishing result. Valid values: Available, NeverPublished, Offline, and Unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Available</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public string State { get; set; }

        }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-xxx</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The publishing status on the bound instance. In the new version, Undeploying indicates that deletion is in progress, and UndeployFailed indicates that deletion failed. Refer to deleteStatus to determine whether the operation is a deletion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Deployed</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The API type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LLM</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The API versioning information.</para>
        /// </summary>
        [NameInMap("versionInfo")]
        [Validation(Required=false)]
        public HttpApiVersionInfo VersionInfo { get; set; }

    }

}
