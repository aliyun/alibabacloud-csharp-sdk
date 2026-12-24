// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.CS20151215.Models
{
    public class DescribeClusterNodePoolsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of node pool instances.</para>
        /// </summary>
        [NameInMap("nodepools")]
        [Validation(Required=false)]
        public List<DescribeClusterNodePoolsResponseBodyNodepools> Nodepools { get; set; }
        public class DescribeClusterNodePoolsResponseBodyNodepools : TeaModel {
            /// <summary>
            /// <para>The intelligent hosting configuration.</para>
            /// </summary>
            [NameInMap("auto_mode")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsAutoMode AutoMode { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsAutoMode : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable intelligent hosting.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enable")]
                [Validation(Required=false)]
                public bool? Enable { get; set; }

            }

            /// <summary>
            /// <para>The auto scaling configuration.</para>
            /// </summary>
            [NameInMap("auto_scaling")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsAutoScaling AutoScaling { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsAutoScaling : TeaModel {
                /// <summary>
                /// <para>The peak bandwidth of the EIP.
                /// Valid values: 1 to 100. Unit: Mbit/s.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("eip_bandwidth")]
                [Validation(Required=false)]
                public long? EipBandwidth { get; set; }

                /// <summary>
                /// <para>The billing method of the elastic IP address (EIP). Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>PayByBandwidth</c>: pay-by-bandwidth.</description></item>
                /// <item><description><c>PayByTraffic</c>: pay-by-data-transfer.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PayByBandwidth</para>
                /// </summary>
                [NameInMap("eip_internet_charge_type")]
                [Validation(Required=false)]
                public string EipInternetChargeType { get; set; }

                /// <summary>
                /// <para>Indicates whether auto scaling is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: enables auto scaling for the node pool. When the capacity planning of the cluster cannot meet the scheduling requirements of application pods, ACK automatically scales node resources based on the configured minimum and maximum number of instances. For clusters of Kubernetes 1.24 and later, instant elasticity for nodes is enabled by default. For clusters earlier than Kubernetes 1.24, node auto scaling is enabled by default. For more information, see <a href="https://help.aliyun.com/document_detail/2746785.html">Node scaling</a>.</description></item>
                /// <item><description><c>false</c>: disables auto scaling. ACK adjusts the number of nodes in the node pool based on the configured expected number of nodes, and always maintains the number of nodes at the expected value.
                /// If this parameter is set to false, other configuration parameters in <c>auto_scaling</c> do not take effect.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enable")]
                [Validation(Required=false)]
                public bool? Enable { get; set; }

                /// <summary>
                /// <para>Indicates whether an EIP is bound. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: An EIP is bound.</description></item>
                /// <item><description><c>false</c>: No EIP is bound.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("is_bond_eip")]
                [Validation(Required=false)]
                public bool? IsBondEip { get; set; }

                /// <summary>
                /// <para>The maximum number of scalable instances in the node pool, excluding existing instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("max_instances")]
                [Validation(Required=false)]
                public long? MaxInstances { get; set; }

                /// <summary>
                /// <para>The minimum number of scalable instances in the node pool, excluding existing instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("min_instances")]
                [Validation(Required=false)]
                public long? MinInstances { get; set; }

                /// <summary>
                /// <para>The priority policy for scale-out within the node pool. Valid values: byInstanceType (scales out based on the order of instance types passed to the node pool, where a higher position in the list indicates a higher priority), byInstanceTypeFamily (scales out based on the order of instance families passed to the node pool, where a higher position in the list indicates a higher priority), and none (does not prioritize, and the auto scaling component selects instances on demand). An empty value or none indicates that no priority is applied, and the auto scaling component selects instances on demand.</para>
                /// 
                /// <b>Example:</b>
                /// <para>byInstanceType</para>
                /// </summary>
                [NameInMap("priority_policy")]
                [Validation(Required=false)]
                public string PriorityPolicy { get; set; }

                /// <summary>
                /// <para>The node pool-level scale-down configuration. This configuration takes effect only when scaling_config_enabled is set to true. Unspecified sub-fields inherit the global configuration of the auto scaling component.</para>
                /// </summary>
                [NameInMap("scaling_config")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsAutoScalingScalingConfig ScalingConfig { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsAutoScalingScalingConfig : TeaModel {
                    /// <summary>
                    /// <para>The low utilization threshold for GPU nodes. Valid values: 0 to 1. If not specified, the global --scale-down-gpu-utilization-threshold value is inherited.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.3</para>
                    /// </summary>
                    [NameInMap("gpu_utilization_threshold")]
                    [Validation(Required=false)]
                    public string GpuUtilizationThreshold { get; set; }

                    /// <summary>
                    /// <para>Indicates whether scale-down is allowed for the node pool. If not specified, the global --scale-down-enabled value is inherited.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("scale_down_enabled")]
                    [Validation(Required=false)]
                    public bool? ScaleDownEnabled { get; set; }

                    /// <summary>
                    /// <para>The duration of low utilization after which a node can be scaled down. Use the Go duration syntax, such as 10m or 1h. If not specified, the global --scale-down-unneeded-time value is inherited.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10m</para>
                    /// </summary>
                    [NameInMap("unneeded_duration")]
                    [Validation(Required=false)]
                    public string UnneededDuration { get; set; }

                    /// <summary>
                    /// <para>The low utilization threshold for standard nodes. Valid values: 0 to 1. If not specified, the global --scale-down-utilization-threshold value is inherited.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.5</para>
                    /// </summary>
                    [NameInMap("utilization_threshold")]
                    [Validation(Required=false)]
                    public string UtilizationThreshold { get; set; }

                }

                /// <summary>
                /// <para>Indicates whether node pool-level scaling configuration is enabled. This parameter only applies to scaling_config.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("scaling_config_enabled")]
                [Validation(Required=false)]
                public bool? ScalingConfigEnabled { get; set; }

                /// <summary>
                /// <para>The auto scaling type, which is classified by the type of auto scaling instances. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>cpu</c>: standard instance.</description></item>
                /// <item><description><c>gpu</c>: GPU-accelerated instance.</description></item>
                /// <item><description><c>gpushare</c>: shared GPU instance.</description></item>
                /// <item><description><c>spot</c>: spot instance.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>cpu</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The information about the Lingjun node group.</para>
            /// </summary>
            [NameInMap("eflo_node_group")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsEfloNodeGroup EfloNodeGroup { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsEfloNodeGroup : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable automatic attachment to the Lingjun node pool. This parameter does not take effect.</para>
                /// </summary>
                [NameInMap("auto_attach_enabled")]
                [Validation(Required=false)]
                public bool? AutoAttachEnabled { get; set; }

                /// <summary>
                /// <para>The ID of the Lingjun cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i113790071760688002461</para>
                /// </summary>
                [NameInMap("cluster_id")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The ID of the Lingjun group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i128147721760688002463</para>
                /// </summary>
                [NameInMap("group_id")]
                [Validation(Required=false)]
                public string GroupId { get; set; }

                /// <summary>
                /// <para>The worker RAM role used by the Lingjun node pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>KubernetesWorkerRole-c000a00a00aa000a00a00a00a000a0000-Role</para>
                /// </summary>
                [NameInMap("worker_ram_role_name")]
                [Validation(Required=false)]
                public string WorkerRamRoleName { get; set; }

            }

            /// <summary>
            /// <para><b>[Deprecated]</b>
            /// The network configuration for edge node pools. This value is only meaningful for edge node pools.</para>
            /// </summary>
            [NameInMap("interconnect_config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsInterconnectConfig InterconnectConfig { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsInterconnectConfig : TeaModel {
                /// <summary>
                /// <para><b>[Deprecated]</b>
                /// The network bandwidth of the edge-enhanced node pool. Unit: Mbit/s.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("bandwidth")]
                [Validation(Required=false)]
                public long? Bandwidth { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b></para>
                /// <para>The Cloud Connect Network (CCN) instance ID attached to the edge-enhanced node pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ccn-qm5i0i0q9yi*******</para>
                /// </summary>
                [NameInMap("ccn_id")]
                [Validation(Required=false)]
                public string CcnId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b>
                /// The region of the Cloud Connect Network (CCN) instance bound to the edge-enhanced node pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-shanghai</para>
                /// </summary>
                [NameInMap("ccn_region_id")]
                [Validation(Required=false)]
                public string CcnRegionId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b></para>
                /// <para>The Cloud Enterprise Network (CEN) instance ID attached to the edge-enhanced node pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cen-ey9k9nfhz0f*******</para>
                /// </summary>
                [NameInMap("cen_id")]
                [Validation(Required=false)]
                public string CenId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b>
                /// The subscription duration of the edge-enhanced node pool. Unit: months.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("improved_period")]
                [Validation(Required=false)]
                public string ImprovedPeriod { get; set; }

            }

            /// <summary>
            /// <para>The network type of the edge node pool. This parameter takes effect only for node pools whose <c>type</c> is <c>edge</c>. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>basic</c>: Public network. Nodes in cloud node pool interact with cloud nodes over the public network. Applications in cloud node pool cannot directly access the internal network of the cloud VPC.</description></item>
            /// <item><description><c>private</c>: Private network. Nodes in cloud node pool connect the cloud and on-premises networks through Express Connect circuits, VPNs, or CEN. This provides higher cloud-edge communication quality and more effective security.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>basic</para>
            /// </summary>
            [NameInMap("interconnect_mode")]
            [Validation(Required=false)]
            public string InterconnectMode { get; set; }

            /// <summary>
            /// <para>The cluster-related configuration.</para>
            /// </summary>
            [NameInMap("kubernetes_config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsKubernetesConfig KubernetesConfig { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsKubernetesConfig : TeaModel {
                /// <summary>
                /// <para>Specifies whether to install CloudMonitor on ECS nodes. After CloudMonitor is installed, you can view the monitoring information of the created ECS instances in the CloudMonitor console. We recommend enabling this feature. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: CloudMonitor is installed on ECS nodes.</description></item>
                /// <item><description><c>false</c>: CloudMonitor is not installed on ECS nodes.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("cms_enabled")]
                [Validation(Required=false)]
                public bool? CmsEnabled { get; set; }

                /// <summary>
                /// <para>The CPU management policy of the node. The following two policies are supported when the cluster version is 1.12.6 or later:</para>
                /// <list type="bullet">
                /// <item><description><c>static</c>: Enhances CPU affinity and exclusivity for pods with specific resource characteristics on the node.</description></item>
                /// <item><description><c>none</c>: Uses the existing default CPU affinity scheme.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>none</para>
                /// </summary>
                [NameInMap("cpu_policy")]
                [Validation(Required=false)]
                public string CpuPolicy { get; set; }

                /// <summary>
                /// <para>The tag of the node.</para>
                /// </summary>
                [NameInMap("labels")]
                [Validation(Required=false)]
                public List<Tag> Labels { get; set; }

                /// <summary>
                /// <para>The custom node name.
                /// The node name consists of three parts: prefix + node IP address substring + suffix:</para>
                /// <list type="bullet">
                /// <item><description>The prefix and suffix can each consist of one or more parts separated by periods (.). Each part can contain lowercase letters, digits, and hyphens (-). The node name must start and end with a lowercase letter or a digit.</description></item>
                /// <item><description>The IP address substring length refers to the number of digits truncated from the end of the node IP address. Valid values: 5 to 12.
                /// For example, if the node IP address is 192.168.0.55, the specified prefix is aliyun.com, the IP address substring length is 5, and the suffix is test, the node name is aliyun.com00055test.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>aliyun.com192.XX.YY.55test</para>
                /// </summary>
                [NameInMap("node_name_mode")]
                [Validation(Required=false)]
                public string NodeNameMode { get; set; }

                /// <summary>
                /// <para>The pre-custom data of the node pool, which is the script that runs before node initialization. For more information, see <a href="https://help.aliyun.com/document_detail/49121.html">Generate instance user data</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IyEvYmluL3NoCmVjaG8gIkhlbGxvIEFD</para>
                /// </summary>
                [NameInMap("pre_user_data")]
                [Validation(Required=false)]
                public string PreUserData { get; set; }

                /// <summary>
                /// <para>The name of the container runtime. ACK supports the following three container runtimes:</para>
                /// <list type="bullet">
                /// <item><description>containerd: Recommended. Supports all cluster versions.</description></item>
                /// <item><description>Sandboxed-Container.runv: Secure sandboxed container. Provides higher isolation and supports clusters of version 1.31 and earlier.</description></item>
                /// <item><description>docker: No longer maintained. Supports clusters of version 1.22 and earlier.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>containerd</para>
                /// </summary>
                [NameInMap("runtime")]
                [Validation(Required=false)]
                public string Runtime { get; set; }

                /// <summary>
                /// <para>The container runtime version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.6.38</para>
                /// </summary>
                [NameInMap("runtime_version")]
                [Validation(Required=false)]
                public string RuntimeVersion { get; set; }

                /// <summary>
                /// <para>The taint information of the node. Taints and tolerations work together to prevent pods from being scheduled onto inappropriate nodes. For more information, see <a href="https://kubernetes.io/zh/docs/concepts/scheduling-eviction/taint-and-toleration/">Taints and Tolerations</a>.</para>
                /// </summary>
                [NameInMap("taints")]
                [Validation(Required=false)]
                public List<Taint> Taints { get; set; }

                /// <summary>
                /// <para>Specifies whether the scaled-out nodes are unschedulable.</para>
                /// <list type="bullet">
                /// <item><description>true: Unschedulable.</description></item>
                /// <item><description>false: Schedulable.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("unschedulable")]
                [Validation(Required=false)]
                public bool? Unschedulable { get; set; }

                /// <summary>
                /// <para>The custom data of the node pool, which is the script that runs after node initialization. For more information, see <a href="https://help.aliyun.com/document_detail/49121.html">Generate instance user data</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IyEvYmluL3NoCmVjaG8gIkhlbGxvIEFD****</para>
                /// </summary>
                [NameInMap("user_data")]
                [Validation(Required=false)]
                public string UserData { get; set; }

            }

            /// <summary>
            /// <para>The managed node pool configuration. This configuration takes effect only in professional managed clusters.</para>
            /// </summary>
            [NameInMap("management")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsManagement Management { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsManagement : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable ECS fault detection for node auto-repair.</para>
                /// </summary>
                [NameInMap("auto_fault_diagnosis")]
                [Validation(Required=false)]
                public bool? AutoFaultDiagnosis { get; set; }

                /// <summary>
                /// <para>Indicates whether auto repair is enabled. This parameter takes effect only when <c>enable</c> is set to true. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: Auto repair is enabled.</description></item>
                /// <item><description><c>false</c>: Auto repair is disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("auto_repair")]
                [Validation(Required=false)]
                public bool? AutoRepair { get; set; }

                /// <summary>
                /// <para>The auto repair policy for nodes.</para>
                /// </summary>
                [NameInMap("auto_repair_policy")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsManagementAutoRepairPolicy AutoRepairPolicy { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsManagementAutoRepairPolicy : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether manual approval is required for node repair.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("approval_required")]
                    [Validation(Required=false)]
                    public bool? ApprovalRequired { get; set; }

                    /// <summary>
                    /// <para>The ID of the auto-repair policy.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>r-xxxxxxxxx</para>
                    /// </summary>
                    [NameInMap("auto_repair_policy_id")]
                    [Validation(Required=false)]
                    public string AutoRepairPolicyId { get; set; }

                    /// <summary>
                    /// <para>The maximum number or percentage of nodes that can be repaired simultaneously when a large number of abnormal nodes exist in the node pool.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("max_parallel_repairing_nodes")]
                    [Validation(Required=false)]
                    public string MaxParallelRepairingNodes { get; set; }

                    /// <summary>
                    /// <para>The circuit breaker threshold for auto-repair. When the number or percentage of faulty nodes exceeds this threshold, the auto-repair process enters the circuit breaker state and stops initiating new repair actions.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10%</para>
                    /// </summary>
                    [NameInMap("max_unhealthy_nodes_threshold")]
                    [Validation(Required=false)]
                    public string MaxUnhealthyNodesThreshold { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to allow node restarts. This parameter takes effect only when <c>auto_repair</c> is set to <c>true</c>.</para>
                    /// <list type="bullet">
                    /// <item><description><c>true</c>: Node restarts are allowed.</description></item>
                    /// <item><description><c>false</c>: Node restarts are not allowed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("restart_node")]
                    [Validation(Required=false)]
                    public bool? RestartNode { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether to automatically upgrade nodes. This parameter takes effect only when <c>enable</c> is set to <c>true</c>.</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: Automatic upgrade is enabled.</description></item>
                /// <item><description><c>false</c>: Automatic upgrade is disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("auto_upgrade")]
                [Validation(Required=false)]
                public bool? AutoUpgrade { get; set; }

                /// <summary>
                /// <para>The automatic upgrade policy.</para>
                /// </summary>
                [NameInMap("auto_upgrade_policy")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsManagementAutoUpgradePolicy AutoUpgradePolicy { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsManagementAutoUpgradePolicy : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to allow automatic kubelet upgrades. This parameter takes effect only when <c>auto_upgrade</c> is set to <c>true</c>. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><c>true</c>: Automatic kubelet upgrades are allowed.</description></item>
                    /// <item><description><c>false</c>: Automatic kubelet upgrades are not allowed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("auto_upgrade_kubelet")]
                    [Validation(Required=false)]
                    public bool? AutoUpgradeKubelet { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether to automatically repair CVEs. This parameter takes effect only when <c>enable</c> is set to <c>true</c>.</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: Automatic CVE repair is allowed.</description></item>
                /// <item><description><c>false</c>: Automatic CVE repair is not allowed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("auto_vul_fix")]
                [Validation(Required=false)]
                public bool? AutoVulFix { get; set; }

                /// <summary>
                /// <para>The automatic CVE repair policy.</para>
                /// </summary>
                [NameInMap("auto_vul_fix_policy")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsManagementAutoVulFixPolicy AutoVulFixPolicy { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsManagementAutoVulFixPolicy : TeaModel {
                    /// <summary>
                    /// <para>The packages to be excluded during vulnerability repair.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>kernel</para>
                    /// </summary>
                    [NameInMap("exclude_packages")]
                    [Validation(Required=false)]
                    public string ExcludePackages { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to allow node restarts. This parameter takes effect only when <c>auto_vul_fix</c> is set to <c>true</c>. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><c>true</c>: Node restarts are allowed.</description></item>
                    /// <item><description><c>false</c>: Node restarts are not allowed.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("restart_node")]
                    [Validation(Required=false)]
                    public bool? RestartNode { get; set; }

                    /// <summary>
                    /// <para>The vulnerability levels that are allowed for automatic repair, separated by commas.</para>
                    /// <list type="bullet">
                    /// <item><description><c>asap</c>: High.</description></item>
                    /// <item><description><c>later</c>: Medium.</description></item>
                    /// <item><description><c>nntf</c>: Low.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>asap,nntf</para>
                    /// </summary>
                    [NameInMap("vul_level")]
                    [Validation(Required=false)]
                    public string VulLevel { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether to enable the node rotation capability. This capability is supported only by smart managed node pools and is enabled by default. It is not supported by regular node pools.</para>
                /// </summary>
                [NameInMap("drift_enabled")]
                [Validation(Required=false)]
                public bool? DriftEnabled { get; set; }

                /// <summary>
                /// <para>Indicates whether the managed node pool is enabled. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: The managed node pool is enabled.</description></item>
                /// <item><description><c>false</c>: The managed node pool is disabled. Other related configurations take effect only when this parameter is set to true.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enable")]
                [Validation(Required=false)]
                public bool? Enable { get; set; }

                /// <summary>
                /// <para>The automatic upgrade configuration. This parameter takes effect only when <c>enable</c> is set to <c>true</c>.</para>
                /// </summary>
                [NameInMap("upgrade_config")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsManagementUpgradeConfig UpgradeConfig { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsManagementUpgradeConfig : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable automatic upgrades. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><c>true</c>: Automatic upgrades are enabled.</description></item>
                    /// <item><description><c>false</c>: Automatic upgrades are disabled.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("auto_upgrade")]
                    [Validation(Required=false)]
                    public bool? AutoUpgrade { get; set; }

                    /// <summary>
                    /// <para>The maximum number of unavailable nodes. Valid values: [1,1000].</para>
                    /// <para>Default value: 1.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("max_unavailable")]
                    [Validation(Required=false)]
                    public long? MaxUnavailable { get; set; }

                    /// <summary>
                    /// <para>The number of extra nodes. This parameter and <c>surge_percentage</c> are mutually exclusive.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5</para>
                    /// </summary>
                    [NameInMap("surge")]
                    [Validation(Required=false)]
                    public long? Surge { get; set; }

                    /// <summary>
                    /// <para>The percentage of extra nodes. This parameter and <c>surge</c> are mutually exclusive.</para>
                    /// <para>Number of extra nodes = Percentage of extra nodes × Total number of nodes. For example, if the percentage of extra nodes is set to 50% and the total number of nodes is 6, the number of extra nodes generated is 50% × 6 = 3.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("surge_percentage")]
                    [Validation(Required=false)]
                    public long? SurgePercentage { get; set; }

                }

            }

            /// <summary>
            /// <para>The maximum number of nodes allowed in the edge node pool. This parameter must be greater than or equal to 0. A value of 0 indicates no additional limit, meaning the node pool is only limited by the overall node capacity of the cluster. For edge node pools, this value is usually greater than 0. For ESS node pools and default edge node pools, this value is 0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("max_nodes")]
            [Validation(Required=false)]
            public long? MaxNodes { get; set; }

            /// <summary>
            /// <para>The list of node components.</para>
            /// </summary>
            [NameInMap("node_components")]
            [Validation(Required=false)]
            public List<DescribeClusterNodePoolsResponseBodyNodepoolsNodeComponents> NodeComponents { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsNodeComponents : TeaModel {
                /// <summary>
                /// <para>The configuration of the node component.</para>
                /// </summary>
                [NameInMap("config")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsNodeComponentsConfig Config { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsNodeComponentsConfig : TeaModel {
                    /// <summary>
                    /// <para>The custom configuration of the node component.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;cpuManagerPolicy&quot;:&quot;static&quot;}</para>
                    /// </summary>
                    [NameInMap("custom_config")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> CustomConfig { get; set; }

                    /// <summary>
                    /// <para>The environment variables of the node component.</para>
                    /// </summary>
                    [NameInMap("envs")]
                    [Validation(Required=false)]
                    public List<DescribeClusterNodePoolsResponseBodyNodepoolsNodeComponentsConfigEnvs> Envs { get; set; }
                    public class DescribeClusterNodePoolsResponseBodyNodepoolsNodeComponentsConfigEnvs : TeaModel {
                        /// <summary>
                        /// <para>The name of the environment variable.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>LOG_LEVEL</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The value of the environment variable.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>info</para>
                        /// </summary>
                        [NameInMap("value")]
                        [Validation(Required=false)]
                        public string Value { get; set; }

                    }

                }

                /// <summary>
                /// <para>The version number of the custom configuration for the node component.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("config_revision")]
                [Validation(Required=false)]
                public string ConfigRevision { get; set; }

                /// <summary>
                /// <para>The name of the node component.</para>
                /// 
                /// <b>Example:</b>
                /// <para>kubelet</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The version of the node component.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.33.3-aliyun.1</para>
                /// </summary>
                [NameInMap("version")]
                [Validation(Required=false)]
                public string Version { get; set; }

            }

            /// <summary>
            /// <para>The node configuration.</para>
            /// </summary>
            [NameInMap("node_config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsNodeConfig NodeConfig { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsNodeConfig : TeaModel {
                /// <summary>
                /// <para>The Kubelet parameter settings.</para>
                /// </summary>
                [NameInMap("kubelet_configuration")]
                [Validation(Required=false)]
                public KubeletConfig KubeletConfiguration { get; set; }

                /// <summary>
                /// <para>The node operating system configuration.</para>
                /// </summary>
                [NameInMap("node_os_config")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsNodeConfigNodeOsConfig NodeOsConfig { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsNodeConfigNodeOsConfig : TeaModel {
                    /// <summary>
                    /// <para>The Hugepage configuration.</para>
                    /// </summary>
                    [NameInMap("hugepage")]
                    [Validation(Required=false)]
                    public Hugepage Hugepage { get; set; }

                    /// <summary>
                    /// <para>The sysctl kernel parameter settings.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;kernel.threads-max&quot;:&quot;504581&quot;}</para>
                    /// </summary>
                    [NameInMap("sysctl")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> Sysctl { get; set; }

                }

            }

            /// <summary>
            /// <para>The node pool information.</para>
            /// </summary>
            [NameInMap("nodepool_info")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsNodepoolInfo NodepoolInfo { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsNodepoolInfo : TeaModel {
                /// <summary>
                /// <para>The time when the node pool was created.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-04-15T16:33:29.362888807+08:00</para>
                /// </summary>
                [NameInMap("created")]
                [Validation(Required=false)]
                public string Created { get; set; }

                /// <summary>
                /// <para>Indicates whether the node pool is the default node pool. Typically, a cluster has only one default node pool. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: The node pool is the default node pool.</description></item>
                /// <item><description><c>false</c>: The node pool is not the default node pool.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("is_default")]
                [Validation(Required=false)]
                public bool? IsDefault { get; set; }

                /// <summary>
                /// <para>The node pool name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>default-nodepool</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The ID of the node pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>np615c0e0966124216a0412e10afe0****</para>
                /// </summary>
                [NameInMap("nodepool_id")]
                [Validation(Required=false)]
                public string NodepoolId { get; set; }

                /// <summary>
                /// <para>The region ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-beijing</para>
                /// </summary>
                [NameInMap("region_id")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The ID of the resource group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>rg-acfmyvw3wjm****</para>
                /// </summary>
                [NameInMap("resource_group_id")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                /// <summary>
                /// <para>The node pool type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>ess</c>: standard node pool, which includes managed and elastic scaling features.</description></item>
                /// <item><description><c>edge</c>: edge node pool.</description></item>
                /// <item><description><c>lingjun</c>: Lingjun node pool.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ess</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The time when the node pool was updated.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-04-15T16:33:32.823+08:00</para>
                /// </summary>
                [NameInMap("updated")]
                [Validation(Required=false)]
                public string Updated { get; set; }

            }

            /// <summary>
            /// <para>The scaling group configuration of the node pool.</para>
            /// </summary>
            [NameInMap("scaling_group")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroup ScalingGroup { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroup : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable auto-renewal for nodes. This parameter takes effect only when <c>instance_charge_type</c> is set to <c>PrePaid</c>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: Auto-renewal is enabled.</description></item>
                /// <item><description><c>false</c>: Auto-renewal is disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("auto_renew")]
                [Validation(Required=false)]
                public bool? AutoRenew { get; set; }

                /// <summary>
                /// <para>The renewal duration for a single auto-renewal. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>When PeriodUnit is set to Week: 1, 2, and 3.</description></item>
                /// <item><description>When PeriodUnit is set to Month: 1, 2, 3, 6, 12, 24, 36, 48, and 60.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("auto_renew_period")]
                [Validation(Required=false)]
                public long? AutoRenewPeriod { get; set; }

                /// <term><b>Obsolete</b></term>
                /// 
                /// <summary>
                /// <para><b>[Deprecated]</b> Use the security_hardening_os parameter instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("cis_enabled")]
                [Validation(Required=false)]
                [Obsolete]
                public bool? CisEnabled { get; set; }

                /// <summary>
                /// <para>Specifies whether to automatically create pay-as-you-go instances to meet the required number of ECS instances if sufficient spot instances cannot be created due to price, inventory, or other reasons when multi_az_policy is set to COST_OPTIMIZED. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Allow the automatic creation of pay-as-you-go instances to meet the required number of ECS instances.</description></item>
                /// <item><description>false: Do not allow the automatic creation of pay-as-you-go instances to meet the required number of ECS instances.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("compensate_with_on_demand")]
                [Validation(Required=false)]
                public bool? CompensateWithOnDemand { get; set; }

                /// <summary>
                /// <para>The CPU-related configuration options.</para>
                /// </summary>
                [NameInMap("cpu_options")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupCpuOptions CpuOptions { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupCpuOptions : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable nested virtualization. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>disabled: Disables nested virtualization.</description></item>
                    /// <item><description>enabled: Enables nested virtualization.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>enabled</para>
                    /// </summary>
                    [NameInMap("nested_virtualization")]
                    [Validation(Required=false)]
                    public string NestedVirtualization { get; set; }

                }

                /// <summary>
                /// <para>The combination of configurations such as the type and size of the data cloud disks for the node.</para>
                /// </summary>
                [NameInMap("data_disks")]
                [Validation(Required=false)]
                public List<DataDisk> DataDisks { get; set; }

                /// <summary>
                /// <para>The ID of the deployment set.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ds-bp1d19mmbsv3jf6xxxxx</para>
                /// </summary>
                [NameInMap("deploymentset_id")]
                [Validation(Required=false)]
                public string DeploymentsetId { get; set; }

                /// <summary>
                /// <para>The expected number of nodes in the node pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("desired_size")]
                [Validation(Required=false)]
                public long? DesiredSize { get; set; }

                /// <summary>
                /// <para>The block device initialization configurations.</para>
                /// </summary>
                [NameInMap("disk_init")]
                [Validation(Required=false)]
                public List<DiskInit> DiskInit { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the high-density cloud disk mode. This feature is supported only when the node pool uses instance types. After this feature is enabled, the total number of system cloud disks and data cloud disks does not exceed the number of high-density cloud disks supported by the instance type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enable_high_density_mode")]
                [Validation(Required=false)]
                public bool? EnableHighDensityMode { get; set; }

                /// <summary>
                /// <para>The ID of the custom image. You can call the <c>DescribeKubernetesVersionMetadata</c> operation to query the images supported by the system.</para>
                /// 
                /// <b>Example:</b>
                /// <para>aliyun_3_x64_20G_alibase_20241218.vhd</para>
                /// </summary>
                [NameInMap("image_id")]
                [Validation(Required=false)]
                public string ImageId { get; set; }

                /// <summary>
                /// <para>The type of the operating system image.</para>
                /// <list type="bullet">
                /// <item><description><c>AliyunLinux</c>: Alinux2 image.</description></item>
                /// <item><description><c>AliyunLinuxSecurity</c>: Alinux2 UEFI image.</description></item>
                /// <item><description><c>AliyunLinux3</c>: Alinux3 image.</description></item>
                /// <item><description><c>AliyunLinux3Arm64</c>: Alinux3 ARM image.</description></item>
                /// <item><description><c>AliyunLinux3Security</c>: Alinux3 UEFI image.</description></item>
                /// <item><description><c>CentOS</c>: CentOS image.</description></item>
                /// <item><description><c>Windows</c>: Windows image.</description></item>
                /// <item><description><c>WindowsCore</c>: Windows Core image.</description></item>
                /// <item><description><c>ContainerOS</c>: Container-optimized image.</description></item>
                /// <item><description><c>AliyunLinux3ContainerOptimized</c>: Alinux3 container-optimized image.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>AliyunLinux3</para>
                /// </summary>
                [NameInMap("image_type")]
                [Validation(Required=false)]
                public string ImageType { get; set; }

                /// <summary>
                /// <para>The billing method of the nodes in the node pool. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>PrePaid</c>: Subscription.</description></item>
                /// <item><description><c>PostPaid</c>: Pay-as-you-go.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PostPaid</para>
                /// </summary>
                [NameInMap("instance_charge_type")]
                [Validation(Required=false)]
                public string InstanceChargeType { get; set; }

                /// <summary>
                /// <para>The instance property configurations.</para>
                /// </summary>
                [NameInMap("instance_patterns")]
                [Validation(Required=false)]
                public List<InstancePatterns> InstancePatterns { get; set; }

                /// <summary>
                /// <para>The list of instance types for nodes. You can select multiple instance types as backups. When a node is created, the system attempts to purchase the first instance type in the list and proceeds to the next until the creation succeeds. The final instance type purchased may vary depending on inventory.</para>
                /// </summary>
                [NameInMap("instance_types")]
                [Validation(Required=false)]
                public List<string> InstanceTypes { get; set; }

                /// <summary>
                /// <para>The billing method for the public IP address of the node. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PayByBandwidth: Pay-by-bandwidth.</description></item>
                /// <item><description>PayByTraffic: Pay-by-traffic.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PayByBandwidth</para>
                /// </summary>
                [NameInMap("internet_charge_type")]
                [Validation(Required=false)]
                public string InternetChargeType { get; set; }

                /// <summary>
                /// <para>The maximum outbound bandwidth for the public IP address of the node. Unit: Mbit/s. Valid values: 1 to 100.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("internet_max_bandwidth_out")]
                [Validation(Required=false)]
                public long? InternetMaxBandwidthOut { get; set; }

                /// <summary>
                /// <para>The name of the key pair. You must specify either this parameter or login_password.
                /// If the node pool is a managed node pool, only key_pair is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pro-nodepool</para>
                /// </summary>
                [NameInMap("key_pair")]
                [Validation(Required=false)]
                public string KeyPair { get; set; }

                /// <summary>
                /// <para>Specifies whether to log on to the created ECS instances as a non-root user. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Log on as a non-root user (ecs-user).</description></item>
                /// <item><description>false: Log on as the root user.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("login_as_non_root")]
                [Validation(Required=false)]
                public bool? LoginAsNonRoot { get; set; }

                /// <summary>
                /// <para>The SSH logon password. You must specify either this parameter or key_pair. The password must be 8 to 30 characters in length and must contain at least three of the following character types: uppercase letters, lowercase letters, digits, and special characters.
                /// For security reasons, the password is encrypted in the query result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>6Hs69!y!v1s******</para>
                /// </summary>
                [NameInMap("login_password")]
                [Validation(Required=false)]
                public string LoginPassword { get; set; }

                /// <summary>
                /// <para>The scaling policy for ECS instances in a multi-zone scaling group. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PRIORITY: Scale ECS instances based on the vSwitches (VSwitchIds.N) that you specify. If ECS instances cannot be created in the zone of the vSwitch with the highest priority, the system automatically uses the vSwitch with the next highest priority to create ECS instances.</description></item>
                /// <item><description>COST_OPTIMIZED: Create ECS instances based on the vCPU unit price in ascending order. If the scaling configuration specifies multiple instance types and uses the preemptible billing method, the system preferentially creates spot instances. You can use the CompensateWithOnDemand parameter to specify whether to automatically create pay-as-you-go instances if spot instances cannot be created due to insufficient inventory or other reasons.<remarks>
                /// <para>The COST_OPTIMIZED value takes effect only when the scaling configuration settings include multiple instance types or spot instances.</para>
                /// </remarks>
                /// </description></item>
                /// <item><description>BALANCE: Evenly allocate ECS instances across the zones specified in the scaling group. If the distribution becomes unbalanced due to insufficient inventory or other reasons, you can call the <a href="https://help.aliyun.com/document_detail/71516.html">RebalanceInstances</a> operation to balance the resources.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>COST_OPTIMIZED</para>
                /// </summary>
                [NameInMap("multi_az_policy")]
                [Validation(Required=false)]
                public string MultiAzPolicy { get; set; }

                /// <summary>
                /// <para>The minimum number of pay-as-you-go instances required in the scaling group. Valid values: [0, 1000]. If the number of pay-as-you-go instances is less than this value, the system preferentially creates pay-as-you-go instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("on_demand_base_capacity")]
                [Validation(Required=false)]
                public long? OnDemandBaseCapacity { get; set; }

                /// <summary>
                /// <para>The percentage of pay-as-you-go instances among the extra instances after the scaling group meets the minimum number of pay-as-you-go instances (on_demand_base_capacity). Valid values: [0, 100].</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("on_demand_percentage_above_base_capacity")]
                [Validation(Required=false)]
                public long? OnDemandPercentageAboveBaseCapacity { get; set; }

                /// <summary>
                /// <para>The subscription duration of the nodes. This parameter takes effect and is required only when <c>instance_charge_type</c> is set to <c>PrePaid</c>.</para>
                /// <list type="bullet">
                /// <item><description>When <c>period_unit</c> is set to <c>Week</c>, valid values of <c>period</c> are 1, 2, 3, and 4.</description></item>
                /// <item><description>When <c>period_unit</c> is set to <c>Month</c>, valid values of <c>period</c> are 1, 2, 3, 4, 5, 6, 7, 8, 9, 12, 24, 36, 48, and 60.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("period")]
                [Validation(Required=false)]
                public long? Period { get; set; }

                /// <summary>
                /// <para>The billing cycle of the nodes. This parameter is required when <c>instance_charge_type</c> is set to <c>PrePaid</c>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>Month</c>: Month is the billing cycle.</description></item>
                /// <item><description><c>Week</c>: Week is the billing cycle.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Month</para>
                /// </summary>
                [NameInMap("period_unit")]
                [Validation(Required=false)]
                public string PeriodUnit { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> The operating system distribution. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CentOS</description></item>
                /// <item><description>AliyunLinux</description></item>
                /// <item><description>Windows</description></item>
                /// <item><description>WindowsCore</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>AliyunLinux</para>
                /// </summary>
                [NameInMap("platform")]
                [Validation(Required=false)]
                public string Platform { get; set; }

                /// <summary>
                /// <para>The private pool options.</para>
                /// </summary>
                [NameInMap("private_pool_options")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupPrivatePoolOptions PrivatePoolOptions { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupPrivatePoolOptions : TeaModel {
                    /// <summary>
                    /// <para>The ID of the private pool, which is the ID of the elasticity assurance or capacity reservation.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>eap-bp67acfmxazb4****</para>
                    /// </summary>
                    [NameInMap("id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The private pool capacity matching criteria for instance startup in the private node pool. After an elasticity assurance or capacity reservation takes effect, private pool capacity is generated for you to select when you start instances. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>Open: Open mode. The system automatically matches the open private pool capacity. If no matching private pool capacity is available, the system uses public pool resources to start the instance. In this mode, you do not need to specify the PrivatePoolOptions.Id parameter.</description></item>
                    /// <item><description>Target: Target mode. The system uses the specified private pool capacity to start the instance. If the specified private pool capacity is unavailable, the instance fails to start. In this mode, you must specify the private pool ID, which means the PrivatePoolOptions.Id parameter is required.</description></item>
                    /// <item><description>None: None mode. The system does not use private pool capacity to start the instance.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Open</para>
                    /// </summary>
                    [NameInMap("match_criteria")]
                    [Validation(Required=false)]
                    public string MatchCriteria { get; set; }

                }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use ram_role_name instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>KubernetesWorkerRole-021dc54f-929b-437a-8ae0-34c24d3e****</para>
                /// </summary>
                [NameInMap("ram_policy")]
                [Validation(Required=false)]
                public string RamPolicy { get; set; }

                /// <summary>
                /// <para>The name of the RAM role for worker nodes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>KubernetesWorkerRole-4a4fa089-80c1-48a5-b3c6-9349311f****</para>
                /// </summary>
                [NameInMap("ram_role_name")]
                [Validation(Required=false)]
                public string RamRoleName { get; set; }

                /// <summary>
                /// <para>If ApsaraDB RDS instances are specified, the ECS instances in the cluster nodes are automatically added to the whitelist of the ApsaraDB RDS instances.</para>
                /// </summary>
                [NameInMap("rds_instances")]
                [Validation(Required=false)]
                public List<string> RdsInstances { get; set; }

                /// <summary>
                /// <para>The resource pool and resource pool policy used when creating instances.</para>
                /// </summary>
                [NameInMap("resource_pool_options")]
                [Validation(Required=false)]
                public DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupResourcePoolOptions ResourcePoolOptions { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupResourcePoolOptions : TeaModel {
                    /// <summary>
                    /// <para>The list of private pool IDs.</para>
                    /// </summary>
                    [NameInMap("private_pool_ids")]
                    [Validation(Required=false)]
                    public List<string> PrivatePoolIds { get; set; }

                    /// <summary>
                    /// <para>The resource pool strategy used when creating instances. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>PrivatePoolFirst: Prioritizes private pools.</description></item>
                    /// <item><description>PrivatePoolOnly: Uses only private pools.</description></item>
                    /// <item><description>None: Does not use a resource pool strategy.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PrivatePoolFirst</para>
                    /// </summary>
                    [NameInMap("strategy")]
                    [Validation(Required=false)]
                    public string Strategy { get; set; }

                }

                /// <summary>
                /// <para>The ID of the scaling group.</para>
                /// 
                /// <b>Example:</b>
                /// <para>asg-2ze8n5qw4atggut8****</para>
                /// </summary>
                [NameInMap("scaling_group_id")]
                [Validation(Required=false)]
                public string ScalingGroupId { get; set; }

                /// <summary>
                /// <para>The scaling pattern of the scaling group. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>release: Standard pattern. The scaling group scales instances by creating and releasing ECS instances based on the usage of the requested resources.</description></item>
                /// <item><description>recycle: Swift pattern. The scaling group scales instances by creating, stopping, and starting ECS instances to accelerate subsequent scaling operations. When an instance is stopped, you are not charged for compute resources, but you are still charged for storage resources, except for instances with local disks.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>release</para>
                /// </summary>
                [NameInMap("scaling_policy")]
                [Validation(Required=false)]
                public string ScalingPolicy { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> The security group ID of the node pool. If the node pool is associated with multiple security groups, this value is the first value in security_group_ids.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sg-2ze1iuk12m2sb4c4****</para>
                /// </summary>
                [NameInMap("security_group_id")]
                [Validation(Required=false)]
                public string SecurityGroupId { get; set; }

                /// <summary>
                /// <para>The list of security group IDs for the node pool.</para>
                /// </summary>
                [NameInMap("security_group_ids")]
                [Validation(Required=false)]
                public List<string> SecurityGroupIds { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable Alibaba Cloud OS security hardening. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enable Alibaba Cloud OS security hardening.</description></item>
                /// <item><description>false: Disable Alibaba Cloud OS security hardening.
                /// Default value: false.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("security_hardening_os")]
                [Validation(Required=false)]
                public bool? SecurityHardeningOs { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable MLPS 2.0 security hardening. You can enable this feature for nodes only when the system image is Alibaba Cloud Linux 2 or Alibaba Cloud Linux 3. Alibaba Cloud provides classified protection compliance baseline check standards and scanning programs for the Alibaba Cloud Linux 2 and Alibaba Cloud Linux 3 MLPS 2.0 Level 3 images.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("soc_enabled")]
                [Validation(Required=false)]
                public bool? SocEnabled { get; set; }

                /// <summary>
                /// <para>The number of available instance types. The scaling group evenly creates spot instances based on the most cost-effective instance types. Valid values: [1, 10].</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("spot_instance_pools")]
                [Validation(Required=false)]
                public long? SpotInstancePools { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable spot instance replenishment. After this feature is enabled, when the scaling group receives a system message that a spot instance will be reclaimed, the scaling group attempts to create a new instance to replace the spot instance to be reclaimed. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enable spot instance replenishment.</description></item>
                /// <item><description>false: Disable spot instance replenishment.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("spot_instance_remedy")]
                [Validation(Required=false)]
                public bool? SpotInstanceRemedy { get; set; }

                /// <summary>
                /// <para>The market price range configuration for spot instances.</para>
                /// </summary>
                [NameInMap("spot_price_limit")]
                [Validation(Required=false)]
                public List<DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupSpotPriceLimit> SpotPriceLimit { get; set; }
                public class DescribeClusterNodePoolsResponseBodyNodepoolsScalingGroupSpotPriceLimit : TeaModel {
                    /// <summary>
                    /// <para>The instance type of the spot instance.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ecs.c6.large</para>
                    /// </summary>
                    [NameInMap("instance_type")]
                    [Validation(Required=false)]
                    public string InstanceType { get; set; }

                    /// <summary>
                    /// <para>The market price range for a single instance.</para>
                    /// <para>&lt;props=&quot;china&quot;&gt;Unit: CNY/hour.</para>
                    /// <para>&lt;props=&quot;intl&quot;&gt;Unit: USD/hour.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0.39</para>
                    /// </summary>
                    [NameInMap("price_limit")]
                    [Validation(Required=false)]
                    public string PriceLimit { get; set; }

                }

                /// <summary>
                /// <para>The type of spot instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>NoSpot: Regular pay-as-you-go instance.</description></item>
                /// <item><description>SpotWithPriceLimit: Spot instance with a maximum price limit.</description></item>
                /// <item><description>SpotAsPriceGo: Spot instance with automatic bidding based on the current market price.</description></item>
                /// </list>
                /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/157759.html">Spot instances</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>NoSpot</para>
                /// </summary>
                [NameInMap("spot_strategy")]
                [Validation(Required=false)]
                public string SpotStrategy { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable performance burst for the system cloud disk of the node. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enable performance burst. After this feature is enabled, if your business experiences sudden spikes in data read and write requests, the cloud disk temporarily boosts its performance based on actual business needs until the business returns to a stable state.</description></item>
                /// <item><description>false: Disable performance burst.
                /// This parameter is supported only when system_disk_category is set to cloud_auto. For more information, see <a href="https://help.aliyun.com/document_detail/368372.html">ESSD AutoPL cloud disks</a>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("system_disk_bursting_enabled")]
                [Validation(Required=false)]
                public bool? SystemDiskBurstingEnabled { get; set; }

                /// <summary>
                /// <para>The multiple types of system cloud disks. If a high-priority disk type is unavailable, the system automatically attempts to use the next priority disk type to create the system cloud disk.</para>
                /// </summary>
                [NameInMap("system_disk_categories")]
                [Validation(Required=false)]
                public List<string> SystemDiskCategories { get; set; }

                /// <summary>
                /// <para>The type of the system cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>cloud_efficiency</c>: Ultra cloud disk.</description></item>
                /// <item><description><c>cloud_ssd</c>: Standard SSD.</description></item>
                /// <item><description><c>cloud_essd</c>: ESSD.</description></item>
                /// <item><description><c>cloud_auto</c>: ESSD AutoPL cloud disk.</description></item>
                /// <item><description><c>cloud_essd_entry</c>: ESSD Entry cloud disk.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>cloud_efficiency</para>
                /// </summary>
                [NameInMap("system_disk_category")]
                [Validation(Required=false)]
                public string SystemDiskCategory { get; set; }

                /// <summary>
                /// <para>The encryption algorithm used for the system cloud disk. Valid value: aes-256.</para>
                /// 
                /// <b>Example:</b>
                /// <para>aes-256</para>
                /// </summary>
                [NameInMap("system_disk_encrypt_algorithm")]
                [Validation(Required=false)]
                public string SystemDiskEncryptAlgorithm { get; set; }

                /// <summary>
                /// <para>Specifies whether to encrypt the system cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Encrypt the system cloud disk.</description></item>
                /// <item><description>false: Do not encrypt the system cloud disk.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("system_disk_encrypted")]
                [Validation(Required=false)]
                public bool? SystemDiskEncrypted { get; set; }

                /// <summary>
                /// <para>The ID of the KMS key used to encrypt the system cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0e478b7a-4262-4802-b8cb-00d3fb40****</para>
                /// </summary>
                [NameInMap("system_disk_kms_key_id")]
                [Validation(Required=false)]
                public string SystemDiskKmsKeyId { get; set; }

                /// <summary>
                /// <para>The performance level of the system cloud disk for the node. This parameter takes effect only for ESSDs. The performance level is related to the disk size. For more information, see <a href="https://help.aliyun.com/document_detail/122389.html">ESSD cloud disks</a>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PL0: Medium concurrent I/O performance and relatively stable read/write latency.</description></item>
                /// <item><description>PL1: Medium concurrent I/O performance and relatively stable read/write latency.</description></item>
                /// <item><description>PL2: High concurrent I/O performance and stable read/write latency.</description></item>
                /// <item><description>PL3: Ultra-high concurrent I/O performance and extremely stable read/write latency.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PL1</para>
                /// </summary>
                [NameInMap("system_disk_performance_level")]
                [Validation(Required=false)]
                public string SystemDiskPerformanceLevel { get; set; }

                /// <summary>
                /// <para>The provisioned read and write IOPS for the system cloud disk of the node. This parameter is configured when the disk type is cloud_auto.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000</para>
                /// </summary>
                [NameInMap("system_disk_provisioned_iops")]
                [Validation(Required=false)]
                public long? SystemDiskProvisionedIops { get; set; }

                /// <summary>
                /// <para>The size of the system cloud disk for the node. Unit: GiB. Valid values: [20, 2048].</para>
                /// 
                /// <b>Example:</b>
                /// <para>120</para>
                /// </summary>
                [NameInMap("system_disk_size")]
                [Validation(Required=false)]
                public long? SystemDiskSize { get; set; }

                /// <summary>
                /// <para>The snapshot policy for the system cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sp-0jl6xnmme8v7o935****</para>
                /// </summary>
                [NameInMap("system_disk_snapshot_policy_id")]
                [Validation(Required=false)]
                public string SystemDiskSnapshotPolicyId { get; set; }

                /// <summary>
                /// <para>The labels of the ECS instance.</para>
                /// </summary>
                [NameInMap("tags")]
                [Validation(Required=false)]
                public List<Tag> Tags { get; set; }

                /// <summary>
                /// <para>The list of vSwitch IDs.</para>
                /// </summary>
                [NameInMap("vswitch_ids")]
                [Validation(Required=false)]
                public List<string> VswitchIds { get; set; }

            }

            /// <summary>
            /// <para>The status of the node pool.</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsStatus Status { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsStatus : TeaModel {
                /// <summary>
                /// <para>The number of failed instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("failed_nodes")]
                [Validation(Required=false)]
                public long? FailedNodes { get; set; }

                /// <summary>
                /// <para>The number of healthy instances.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("healthy_nodes")]
                [Validation(Required=false)]
                public long? HealthyNodes { get; set; }

                /// <summary>
                /// <para>The number of nodes that are being created.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("initial_nodes")]
                [Validation(Required=false)]
                public long? InitialNodes { get; set; }

                /// <summary>
                /// <para>The number of offline nodes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("offline_nodes")]
                [Validation(Required=false)]
                public long? OfflineNodes { get; set; }

                /// <summary>
                /// <para>The number of nodes that are being removed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("removing_nodes")]
                [Validation(Required=false)]
                public long? RemovingNodes { get; set; }

                /// <summary>
                /// <para>The number of nodes that are in the serving state.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("serving_nodes")]
                [Validation(Required=false)]
                public long? ServingNodes { get; set; }

                /// <summary>
                /// <para>The state of the node pool. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>active</c>: Active.</description></item>
                /// <item><description><c>scaling</c>: Scaling.</description></item>
                /// <item><description><c>removing</c>: Removing nodes.</description></item>
                /// <item><description><c>deleting</c>: Deleting.</description></item>
                /// <item><description><c>updating</c>: Updating.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>active</para>
                /// </summary>
                [NameInMap("state")]
                [Validation(Required=false)]
                public string State { get; set; }

                /// <summary>
                /// <para>The total number of nodes in the node pool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("total_nodes")]
                [Validation(Required=false)]
                public long? TotalNodes { get; set; }

            }

            /// <summary>
            /// <para>The confidential computing configuration.</para>
            /// </summary>
            [NameInMap("tee_config")]
            [Validation(Required=false)]
            public DescribeClusterNodePoolsResponseBodyNodepoolsTeeConfig TeeConfig { get; set; }
            public class DescribeClusterNodePoolsResponseBodyNodepoolsTeeConfig : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable the confidential computing cluster. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><c>true</c>: Enabled.</description></item>
                /// <item><description><c>false</c>: Disabled.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("tee_enable")]
                [Validation(Required=false)]
                public bool? TeeEnable { get; set; }

            }

        }

    }

}
