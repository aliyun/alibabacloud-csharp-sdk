// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateWorkspaceRequest : TeaModel {
        /// <summary>
        /// <para>The request body for creating a workspace.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateWorkspaceRequestBody Body { get; set; }
        public class CreateWorkspaceRequestBody : TeaModel {
            /// <summary>
            /// <para>If specified, the workspace will directly bind to this existing AgentSpace (instead of creating a new one), and its associated CMS workspace is determined by the server-side lookup result, so CmsWorkspace validation is not required in this case. When the workspace is deleted, only the binding is removed and this AgentSpace is not deleted. Must match the current account and region, and the associated CMS workspace must be resolvable via server-side lookup; otherwise, InvalidParameter is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-agent-space</para>
            /// </summary>
            [NameInMap("agentSpace")]
            [Validation(Required=false)]
            public string AgentSpace { get; set; }

            /// <summary>
            /// <para>If specified, the workspace will bind to this existing CMS workspace and the platform will not create a new one; when the workspace is deleted, only the binding is removed and this CMS workspace is not deleted. Must match the current account and region; otherwise, InvalidParameter is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-cms-workspace</para>
            /// </summary>
            [NameInMap("cmsWorkspace")]
            [Validation(Required=false)]
            public string CmsWorkspace { get; set; }

            /// <summary>
            /// <para>The name of the workspace.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production-agents</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The network configuration of the workspace.</para>
            /// </summary>
            [NameInMap("networkConfiguration")]
            [Validation(Required=false)]
            public CreateWorkspaceRequestBodyNetworkConfiguration NetworkConfiguration { get; set; }
            public class CreateWorkspaceRequestBodyNetworkConfiguration : TeaModel {
                /// <summary>
                /// <para>Whether to enable private network ingress. A VPC must be bound when enabled. Disabled by default when not specified.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("privateIngressEnabled")]
                [Validation(Required=false)]
                public bool? PrivateIngressEnabled { get; set; }

                /// <summary>
                /// <para>Enabled by default when not specified. Controls only the platform public network egress for the latest version of managed and custom agents; does not control pinned historical versions, model/MCP proxy egress, or the public network egress of the user&quot;s own VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("publicEgressEnabled")]
                [Validation(Required=false)]
                public bool? PublicEgressEnabled { get; set; }

                /// <summary>
                /// <para>Enabled by default when not specified. When disabled, all Agent Endpoint public network entries in the workspace are closed, and the original public network entries are restored when re-enabled; INNER_DIRECT and user VPC entries are not affected, and collaboration and Element Web entries are not within the scope of control. When set to false, the workspace VPC must be enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("publicIngressEnabled")]
                [Validation(Required=false)]
                public bool? PublicIngressEnabled { get; set; }

                /// <summary>
                /// <para>The user VPC network configuration.</para>
                /// </summary>
                [NameInMap("vpc")]
                [Validation(Required=false)]
                public CreateWorkspaceRequestBodyNetworkConfigurationVpc Vpc { get; set; }
                public class CreateWorkspaceRequestBodyNetworkConfigurationVpc : TeaModel {
                    /// <summary>
                    /// <para>Whether to enable the VPC network.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The list of vSwitch IDs. At least one vSwitch is required when VPC network is enabled, and all vSwitches must belong to the VPC specified by VpcId.</para>
                    /// </summary>
                    [NameInMap("vSwitchIds")]
                    [Validation(Required=false)]
                    public List<string> VSwitchIds { get; set; }

                    /// <summary>
                    /// <para>The user VPC ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>vpc-bp1234567890</para>
                    /// </summary>
                    [NameInMap("vpcId")]
                    [Validation(Required=false)]
                    public string VpcId { get; set; }

                }

            }

            /// <summary>
            /// <para>An optional JSON string for the Workspace Skill security scan policy. When omitted, the existing legacy behavior is maintained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enabled&quot;:false,&quot;minBlockRiskLevel&quot;:&quot;medium&quot;,&quot;maxSkipRatio&quot;:0.8}</para>
            /// </summary>
            [NameInMap("scanPolicy")]
            [Validation(Required=false)]
            public string ScanPolicy { get; set; }

            /// <summary>
            /// <para>The workspace storage type. PLATFORM indicates platform-managed storage, and PRIVATE indicates user private OSS storage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PRIVATE</para>
            /// </summary>
            [NameInMap("storageType")]
            [Validation(Required=false)]
            public string StorageType { get; set; }

        }

        /// <summary>
        /// <para>The client idempotency token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>workspace-create-20260805-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The region ID where the workspace is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource group to which the workspace belongs. If omitted, the default resource group of the account is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm1234567890</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

    }

}
