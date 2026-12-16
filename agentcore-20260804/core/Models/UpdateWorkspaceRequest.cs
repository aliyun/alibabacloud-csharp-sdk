// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateWorkspaceRequest : TeaModel {
        /// <summary>
        /// <para>The region ID of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The request body for updating a workspace.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateWorkspaceRequestBody Body { get; set; }
        public class UpdateWorkspaceRequestBody : TeaModel {
            /// <summary>
            /// <para>The updated name of the workspace.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production-agents-v2</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The updated network configuration of the workspace.</para>
            /// </summary>
            [NameInMap("networkConfiguration")]
            [Validation(Required=false)]
            public UpdateWorkspaceRequestBodyNetworkConfiguration NetworkConfiguration { get; set; }
            public class UpdateWorkspaceRequestBodyNetworkConfiguration : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable private network ingress. A VPC must be bound when this feature is enabled. If not specified, the original value is retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("privateIngressEnabled")]
                [Validation(Required=false)]
                public bool? PrivateIngressEnabled { get; set; }

                /// <summary>
                /// <para>If not specified, the original value is retained. Disabling this feature asynchronously cascades to disable the public network switch for agents. Re-enabling it does not automatically restore the agent switch. This parameter only controls whether the latest versions of managed and custom agents use the public egress of the platform. It does not control fixed historical versions, model or MCP proxy egress, or the public egress of the user VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("publicEgressEnabled")]
                [Validation(Required=false)]
                public bool? PublicEgressEnabled { get; set; }

                /// <summary>
                /// <para>If not specified, the original value is retained. This parameter can be modified together with PublicEgressEnabled in the same request and takes effect asynchronously through a unified task. When disabled, the public network ingress for all agent endpoints in the workspace is closed. When re-enabled, the original public network ingress is restored. INNER_DIRECT and user VPC ingress are not affected. Collaboration and Element Web ingress are not controlled by this parameter. When set to false, the workspace VPC must be enabled. Validation is performed based on the merged network configuration of the existing configuration and the current request. If the existing VPC configuration remains enabled, you can submit only publicIngressEnabled=false without resubmitting the VPC configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("publicIngressEnabled")]
                [Validation(Required=false)]
                public bool? PublicIngressEnabled { get; set; }

                /// <summary>
                /// <para>The VPC network configuration of the user.</para>
                /// </summary>
                [NameInMap("vpc")]
                [Validation(Required=false)]
                public UpdateWorkspaceRequestBodyNetworkConfigurationVpc Vpc { get; set; }
                public class UpdateWorkspaceRequestBodyNetworkConfigurationVpc : TeaModel {
                    /// <summary>
                    /// <para>The updated egress security group ID. If not specified, the current egress security group is retained. If a target security group ID is specified, the egress security group is changed to the specified one. The system verifies that the security group exists and matches the tenant, region, and current VPC of the workspace. Otherwise, InvalidParameter is returned. This parameter only processes egress security group changes for the current VPC. There is no restore-to-default operation for the egress direction.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-bp1234567890</para>
                    /// </summary>
                    [NameInMap("egressSecurityGroupId")]
                    [Validation(Required=false)]
                    public string EgressSecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to enable VPC networking.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("enabled")]
                    [Validation(Required=false)]
                    public bool? Enabled { get; set; }

                    /// <summary>
                    /// <para>The updated ingress security group ID. If not specified, the current ingress security group is retained. If a target security group ID is specified, the ingress security group is changed to the specified one. The system verifies that the security group exists and matches the tenant, region, and current VPC of the workspace. Otherwise, InvalidParameter is returned. This parameter only processes ingress security group changes for the current VPC.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sg-bp1234567890</para>
                    /// </summary>
                    [NameInMap("ingressSecurityGroupId")]
                    [Validation(Required=false)]
                    public string IngressSecurityGroupId { get; set; }

                    /// <summary>
                    /// <para>The list of vSwitch IDs. When VPC networking is enabled, the list must contain at least one vSwitch, and all vSwitches must belong to the VPC specified by VpcId.</para>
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

        }

        /// <summary>
        /// <para>The client idempotency token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>workspace-update-20260805-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
