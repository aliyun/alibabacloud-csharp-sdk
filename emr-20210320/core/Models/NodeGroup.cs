// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class NodeGroup : TeaModel {
        /// <summary>
        /// <para>The security group IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sg-hp3abbae8lb6lmb1****&quot;]</para>
        /// </summary>
        [NameInMap("AdditionalSecurityGroupIds")]
        [Validation(Required=false)]
        public List<string> AdditionalSecurityGroupIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically create pay-as-you-go instances to meet the required number of ECS instances when the nodeResizeStrategy parameter is set to COST_OPTIMIZED and sufficient spot instances cannot be created due to price or inventory constraints.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("CompensateWithOnDemand")]
        [Validation(Required=false)]
        public bool? CompensateWithOnDemand { get; set; }

        /// <summary>
        /// <para>The configuration of the cost optimization mode.</para>
        /// </summary>
        [NameInMap("CostOptimizedConfig")]
        [Validation(Required=false)]
        public CostOptimizedConfig CostOptimizedConfig { get; set; }

        /// <summary>
        /// <para>The data cloud disks.</para>
        /// </summary>
        [NameInMap("DataDisks")]
        [Validation(Required=false)]
        public List<DataDisk> DataDisks { get; set; }

        /// <summary>
        /// <para>The deployment set strategy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NONE: Does not use a deployment set.</description></item>
        /// <item><description>CLUSTER: Uses a cluster-level deployment set.</description></item>
        /// <item><description>NODE_GROUP: Uses a node group-level deployment set.</description></item>
        /// </list>
        /// <para>Default value: NONE.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NONE</para>
        /// </summary>
        [NameInMap("DeploymentSetStrategy")]
        [Validation(Required=false)]
        public string DeploymentSetStrategy { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable graceful shutdown for components deployed on the node group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables graceful shutdown.</description></item>
        /// <item><description>false: Disables graceful shutdown.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("GracefulShutdown")]
        [Validation(Required=false)]
        public bool? GracefulShutdown { get; set; }

        /// <summary>
        /// <para>The collection of instance types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;ecs.g6.4xlarge&quot;]</para>
        /// </summary>
        [NameInMap("InstanceTypes")]
        [Validation(Required=false)]
        public List<string> InstanceTypes { get; set; }

        /// <summary>
        /// <para>The ID of the node group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ng-869471354ecd****</para>
        /// </summary>
        [NameInMap("NodeGroupId")]
        [Validation(Required=false)]
        public string NodeGroupId { get; set; }

        /// <summary>
        /// <para>The name of the node group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>core-1</para>
        /// </summary>
        [NameInMap("NodeGroupName")]
        [Validation(Required=false)]
        public string NodeGroupName { get; set; }

        /// <summary>
        /// <para>The state of the node group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RESIZING</para>
        /// </summary>
        [NameInMap("NodeGroupState")]
        [Validation(Required=false)]
        public string NodeGroupState { get; set; }

        /// <summary>
        /// <para>The type of the node group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MASTER: Master node.</description></item>
        /// <item><description>CORE: Core node.</description></item>
        /// <item><description>TASK: Task node.</description></item>
        /// <item><description>GATEWAY: Gateway node. This value is not supported for DATALAKE, OLAP, and DATASERVING.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MASTER</para>
        /// </summary>
        [NameInMap("NodeGroupType")]
        [Validation(Required=false)]
        public string NodeGroupType { get; set; }

        /// <summary>
        /// <para>The node scale-out strategy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>COST_OPTIMIZED: Cost optimization strategy.</description></item>
        /// <item><description>PRIORITY: Priority strategy.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PRIORITY</para>
        /// </summary>
        [NameInMap("NodeResizeStrategy")]
        [Validation(Required=false)]
        public string NodeResizeStrategy { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Subscription: Subscription.</description></item>
        /// <item><description>PayAsYouGo: Pay-as-you-go.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Subscription</para>
        /// </summary>
        [NameInMap("PaymentType")]
        [Validation(Required=false)]
        public string PaymentType { get; set; }

        /// <summary>
        /// <para>The private pool settings for the node group.</para>
        /// </summary>
        [NameInMap("PrivatePoolOptions")]
        [Validation(Required=false)]
        public PrivatePoolOptions PrivatePoolOptions { get; set; }

        /// <summary>
        /// <para>The number of running nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("RunningNodeCount")]
        [Validation(Required=false)]
        public int? RunningNodeCount { get; set; }

        /// <summary>
        /// <para>The bid prices for spot instances. This parameter takes effect only when the SpotStrategy parameter is set to SpotWithPriceLimit. The number of array elements N ranges from 0 to 100.</para>
        /// </summary>
        [NameInMap("SpotBidPrices")]
        [Validation(Required=false)]
        public List<SpotBidPrice> SpotBidPrices { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable spot instance replenishment. If this feature is enabled, the scaling group attempts to create new instances to replace spot instances that are about to be reclaimed when a system message about the reclamation is received. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enables spot instance replenishment.</description></item>
        /// <item><description>false: Disables spot instance replenishment.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SpotInstanceRemedy")]
        [Validation(Required=false)]
        public bool? SpotInstanceRemedy { get; set; }

        /// <summary>
        /// <para>The usage policy for spot instances. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NoSpot: Does not use spot instances.</description></item>
        /// <item><description>SpotWithPriceLimit: Uses spot instances with a custom maximum price.</description></item>
        /// <item><description>SpotAsPriceGo: Uses spot instances with an automatically adjusted maximum price that does not exceed the price of pay-as-you-go instances.</description></item>
        /// </list>
        /// <para>Default value: NoSpot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NoSpot</para>
        /// </summary>
        [NameInMap("SpotStrategy")]
        [Validation(Required=false)]
        public string SpotStrategy { get; set; }

        /// <summary>
        /// <para>The reason for the state change.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Manual restart</para>
        /// </summary>
        [NameInMap("StateChangeReason")]
        [Validation(Required=false)]
        public NodeGroupStateChangeReason StateChangeReason { get; set; }

        /// <summary>
        /// <para>The state of the node group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CREATED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The system cloud disk.</para>
        /// </summary>
        [NameInMap("SystemDisk")]
        [Validation(Required=false)]
        public SystemDisk SystemDisk { get; set; }

        /// <summary>
        /// <para>The collection of vSwitch IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vsw-hp35g7ya5ymw68mmg****&quot;]</para>
        /// </summary>
        [NameInMap("VSwitchIds")]
        [Validation(Required=false)]
        public List<string> VSwitchIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to assign a public IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("WithPublicIp")]
        [Validation(Required=false)]
        public bool? WithPublicIp { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
