// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class NodeGroupConfig : TeaModel {
        /// <summary>
        /// <para>The additional security groups. These security groups are configured specifically for the node group in addition to the security groups configured for the cluster. Valid values of N: 0 to 2.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sg-hp3abbae8lb6lmb1****&quot;]</para>
        /// </summary>
        [NameInMap("AdditionalSecurityGroupIds")]
        [Validation(Required=false)]
        public List<string> AdditionalSecurityGroupIds { get; set; }

        /// <summary>
        /// <para>The elastic scaling rules.</para>
        /// </summary>
        [NameInMap("AutoScalingPolicy")]
        [Validation(Required=false)]
        public AutoScalingPolicy AutoScalingPolicy { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow automatic creation of pay-as-you-go instances to meet the demand when nodeResizeStrategy is set to COST_OPTIMIZED and sufficient spot instances cannot be created due to price, inventory, or other reasons.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("CompensateWithOnDemand")]
        [Validation(Required=false)]
        public bool? CompensateWithOnDemand { get; set; }

        /// <summary>
        /// <para>The custom components.</para>
        /// </summary>
        [NameInMap("ComponentTags")]
        [Validation(Required=false)]
        public List<string> ComponentTags { get; set; }

        /// <summary>
        /// <para>The cost optimization mode configuration.</para>
        /// </summary>
        [NameInMap("CostOptimizedConfig")]
        [Validation(Required=false)]
        public CostOptimizedConfig CostOptimizedConfig { get; set; }

        /// <summary>
        /// <para>The data cloud disks. Currently, only one disk type is supported for data cloud disks. Valid values of N: 1.</para>
        /// </summary>
        [NameInMap("DataDisks")]
        [Validation(Required=false)]
        public List<DataDisk> DataDisks { get; set; }

        /// <summary>
        /// <para>The deployment set strategy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NONE: does not use a deployment set.</description></item>
        /// <item><description>CLUSTER: uses a cluster-level deployment set.</description></item>
        /// <item><description>NODE_GROUP: uses a node group-level deployment set.</description></item>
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
        /// <para>Specifies whether to enable graceful shutdown for the components deployed on the node group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables graceful shutdown.</description></item>
        /// <item><description>false: disables graceful shutdown.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("GracefulShutdown")]
        [Validation(Required=false)]
        public bool? GracefulShutdown { get; set; }

        /// <summary>
        /// <para>The node instance types. Valid values of N: 1 to 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;ecs.g6.xlarge&quot;]</para>
        /// </summary>
        [NameInMap("InstanceTypes")]
        [Validation(Required=false)]
        public List<string> InstanceTypes { get; set; }

        /// <summary>
        /// <para>The number of nodes. Valid values: 1 to 1000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("NodeCount")]
        [Validation(Required=false)]
        public int? NodeCount { get; set; }

        /// <summary>
        /// <para>The node group name. The name can be up to 128 characters in length and must be unique within the cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>core-1</para>
        /// </summary>
        [NameInMap("NodeGroupName")]
        [Validation(Required=false)]
        public string NodeGroupName { get; set; }

        /// <summary>
        /// <para>The node group type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MASTER: management node group.</description></item>
        /// <item><description>CORE: storage node group.</description></item>
        /// <item><description>TASK: compute node group.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CORE</para>
        /// </summary>
        [NameInMap("NodeGroupType")]
        [Validation(Required=false)]
        public string NodeGroupType { get; set; }

        /// <summary>
        /// <para>The node scale-out strategy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>COST_OPTIMIZED: cost optimization strategy.</description></item>
        /// <item><description>PRIORITY: priority strategy.</description></item>
        /// </list>
        /// <para>Default value: PRIORITY.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PRIORITY</para>
        /// </summary>
        [NameInMap("NodeResizeStrategy")]
        [Validation(Required=false)]
        public string NodeResizeStrategy { get; set; }

        /// <summary>
        /// <para>The billing method of the node group. If you do not specify this parameter, the default value is the same as the billing method of the cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PayAsYouGo: pay-as-you-go.</description></item>
        /// <item><description>Subscription: subscription.</description></item>
        /// </list>
        /// <para>Default value: PayAsYouGo.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PayAsYouGo</para>
        /// </summary>
        [NameInMap("PaymentType")]
        [Validation(Required=false)]
        public string PaymentType { get; set; }

        /// <summary>
        /// <para>The resource pool strategy used when creating instances. This parameter takes effect only when creating pay-as-you-go instances.</para>
        /// </summary>
        [NameInMap("PrivatePoolOptions")]
        [Validation(Required=false)]
        public PrivatePoolOptions PrivatePoolOptions { get; set; }

        /// <summary>
        /// <para>The bid prices for spot instances. This parameter takes effect only when SpotStrategy is set to SpotWithPriceLimit. Valid values of N: 0 to 100.</para>
        /// </summary>
        [NameInMap("SpotBidPrices")]
        [Validation(Required=false)]
        public List<SpotBidPrice> SpotBidPrices { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable spot instance replenishment. After this feature is enabled, when a system message indicating that a spot instance will be reclaimed is received, the scaling group attempts to create a new instance to replace the spot instance to be reclaimed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: enables spot instance replenishment.</description></item>
        /// <item><description>false: disables spot instance replenishment.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SpotInstanceRemedy")]
        [Validation(Required=false)]
        public bool? SpotInstanceRemedy { get; set; }

        /// <summary>
        /// <para>The spot instance strategy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>NoSpot: regular pay-as-you-go instance.</description></item>
        /// <item><description>SpotWithPriceLimit: spot instance with a maximum bid price.</description></item>
        /// <item><description>SpotAsPriceGo: spot instance with an automatic bid price up to the pay-as-you-go price.</description></item>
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
        /// <para>The subscription configuration of the node group. If you do not specify this parameter, the default value is the same as the subscription configuration of the cluster.</para>
        /// </summary>
        [NameInMap("SubscriptionConfig")]
        [Validation(Required=false)]
        public SubscriptionConfig SubscriptionConfig { get; set; }

        /// <summary>
        /// <para>The system cloud disk.</para>
        /// </summary>
        [NameInMap("SystemDisk")]
        [Validation(Required=false)]
        public SystemDisk SystemDisk { get; set; }

        /// <summary>
        /// <para>The vSwitch IDs. Valid values of N: 1 to 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vsw-hp35g7ya5ymw68mmg****&quot;]</para>
        /// </summary>
        [NameInMap("VSwitchIds")]
        [Validation(Required=false)]
        public List<string> VSwitchIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to assign public IP addresses. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: assigns public IP addresses.</description></item>
        /// <item><description>false: does not assign public IP addresses.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("WithPublicIp")]
        [Validation(Required=false)]
        public bool? WithPublicIp { get; set; }

    }

}
