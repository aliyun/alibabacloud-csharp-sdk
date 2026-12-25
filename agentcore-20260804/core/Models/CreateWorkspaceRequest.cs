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
            /// <para>If this parameter is specified, the workspace is directly bound to the specified AgentSpace, and a new one is not created. The CMS workspace to which the AgentSpace belongs is subject to the server-side reverse lookup result, and CmsWorkspace does not need to be verified in this case. When the workspace is deleted, it is only unbound, and the AgentSpace is not deleted. The specified AgentSpace must match the current account and region, and the associated CMS workspace must be obtained through reverse lookup. Otherwise, InvalidParameter is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>my-agent-space</para>
            /// </summary>
            [NameInMap("agentSpace")]
            [Validation(Required=false)]
            public string AgentSpace { get; set; }

            /// <summary>
            /// <para>If this parameter is specified, the workspace is bound to the specified CMS workspace, and the platform does not create a new one. When the workspace is deleted, it is only unbound, and the CMS workspace is not deleted. The specified CMS workspace must match the current account and region. Otherwise, InvalidParameter is returned.</para>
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
                /// <para>Specifies whether to enable private ingress access. If you enable this feature, you must associate a VPC. If this parameter is not specified, the feature is disabled by default.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("privateIngressEnabled")]
                [Validation(Required=false)]
                public bool? PrivateIngressEnabled { get; set; }

                /// <summary>
                /// <para>Specifies whether to allow public egress access from the platform. If this parameter is not specified, the feature is enabled by default. This parameter only controls whether the latest versions of managed and custom agents use the public egress of the platform. It does not control fixed historical versions, model or MCP proxy egress, or the public egress of the user VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("publicEgressEnabled")]
                [Validation(Required=false)]
                public bool? PublicEgressEnabled { get; set; }

                /// <summary>
                /// <para>Specifies whether to allow public ingress access. If this parameter is not specified, the feature is enabled by default. If you disable this feature, the public ingress endpoints of all agent endpoints in the workspace are closed. If you re-enable this feature, the original public ingress endpoints are restored. INNER_DIRECT and user VPC ingress endpoints are not affected. Collaboration and Element Web ingress endpoints are not controlled by this parameter. If this parameter is set to false, the workspace VPC must be enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("publicIngressEnabled")]
                [Validation(Required=false)]
                public bool? PublicIngressEnabled { get; set; }

                /// <summary>
                /// <para>The network configuration of the user VPC.</para>
                /// </summary>
                [NameInMap("vpc")]
                [Validation(Required=false)]
                public CreateWorkspaceRequestBodyNetworkConfigurationVpc Vpc { get; set; }
                public class CreateWorkspaceRequestBodyNetworkConfigurationVpc : TeaModel {
                    /// <summary>
                    /// <para>The ID of the security group bound to the egress direction of the user VPC. If this parameter is not specified, the platform creates an exclusive standard egress security group for the workspace in the VPC. If this parameter is specified, the system verifies that the security group exists and matches the tenant, region, and VPC of the workspace. Otherwise, InvalidParameter is returned. The ingress and egress directions are independent of each other, and you can specify the same security group ID for both directions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-bp1234567890</para>
                    /// </summary>
                    [NameInMap("egressSecurityGroupId")]
                    [Validation(Required=false)]
                    public string EgressSecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to enable the VPC network.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The ID of the security group bound to the ingress direction of the user VPC. If this parameter is not specified, the platform creates an exclusive standard ingress security group for the workspace, which is bound to the dedicated endpoint of the workspace when VPC ingress is enabled. If this parameter is specified, the system verifies that the security group exists and matches the tenant, region, and VPC of the workspace. Otherwise, InvalidParameter is returned. If the workspace is bound to a VPC but ingress is not enabled, you can save the ingress security group selection first, and the endpoint is allocated when ingress is enabled. The ingress and egress directions are independent of each other, and you can specify the same security group ID for both directions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-bp1234567890</para>
                    /// </summary>
                    [NameInMap("ingressSecurityGroupId")]
                    [Validation(Required=false)]
                    public string IngressSecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>The list of vSwitch IDs. When the VPC network is enabled, the list must contain at least one vSwitch, and all vSwitches must belong to the VPC specified by VpcId.</para>
                    /// </summary>
                    [NameInMap("vSwitchIds")]
                    [Validation(Required=false)]
                    public List<string> VSwitchIds { get; set; }

                    /// <summary>
                    /// <para>The ID of the user VPC.</para>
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
            /// <para>The optional JSON string for the workspace skill security scan policy. If this parameter is not specified, the existing compatibility behavior is maintained.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enabled&quot;:false,&quot;minBlockRiskLevel&quot;:&quot;medium&quot;,&quot;maxSkipRatio&quot;:0.8}</para>
            /// </summary>
            [NameInMap("scanPolicy")]
            [Validation(Required=false)]
            public string ScanPolicy { get; set; }

            /// <summary>
            /// <para>The storage type of the workspace. PLATFORM indicates platform-managed storage, and PRIVATE indicates private OSS storage owned by the user.</para>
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
        /// <para>The region ID of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Specifies the resource group to which the workspace belongs when you create the workspace. If this parameter is not specified, the default resource group of the account is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm1234567890</para>
        /// </summary>
        [NameInMap("resourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

    }

}
