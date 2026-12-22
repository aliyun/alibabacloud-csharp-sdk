// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class GetClusterCloneMetaResponseBody : TeaModel {
        /// <summary>
        /// <para>The cluster clone metadata.</para>
        /// </summary>
        [NameInMap("ClusterCloneMeta")]
        [Validation(Required=false)]
        public GetClusterCloneMetaResponseBodyClusterCloneMeta ClusterCloneMeta { get; set; }
        public class GetClusterCloneMetaResponseBodyClusterCloneMeta : TeaModel {
            /// <summary>
            /// <para>The modified application configuration items.</para>
            /// </summary>
            [NameInMap("ApplicationConfigs")]
            [Validation(Required=false)]
            public List<ApplicationConfig> ApplicationConfigs { get; set; }

            /// <summary>
            /// <para>The cluster applications.</para>
            /// </summary>
            [NameInMap("Applications")]
            [Validation(Required=false)]
            public List<Application> Applications { get; set; }

            /// <summary>
            /// <para>The array of bootstrap scripts. The number of array elements N ranges from 1 to 10.</para>
            /// </summary>
            [NameInMap("BootstrapScripts")]
            [Validation(Required=false)]
            public List<Script> BootstrapScripts { get; set; }

            /// <summary>
            /// <para>The cluster ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-b933c5aac7f7****</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The name of the cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emrtest</para>
            /// </summary>
            [NameInMap("ClusterName")]
            [Validation(Required=false)]
            public string ClusterName { get; set; }

            /// <summary>
            /// <para>The state of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>STARTING: The cluster is starting.</description></item>
            /// <item><description>START_FAILED: The cluster failed to start.</description></item>
            /// <item><description>BOOTSTRAPPING: Bootstrap actions are being initialized.</description></item>
            /// <item><description>RUNNING: The cluster is running.</description></item>
            /// <item><description>TERMINATING: The cluster is terminating.</description></item>
            /// <item><description>TERMINATED: The cluster is terminated.</description></item>
            /// <item><description>TERMINATED_WITH_ERRORS: The cluster is terminated due to an exception.</description></item>
            /// <item><description>TERMINATE_FAILED: The cluster failed to terminate.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("ClusterState")]
            [Validation(Required=false)]
            public string ClusterState { get; set; }

            /// <summary>
            /// <para>The type of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DATALAKE: new data lake</description></item>
            /// <item><description>OLAP: data analytics</description></item>
            /// <item><description>DATAFLOW: real-time data stream</description></item>
            /// <item><description>DATASERVING: data service</description></item>
            /// <item><description>CUSTOM: custom mixed-deployment cluster</description></item>
            /// <item><description>HADOOP: legacy data lake</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>DATALAKE</para>
            /// </summary>
            [NameInMap("ClusterType")]
            [Validation(Required=false)]
            public string ClusterType { get; set; }

            /// <summary>
            /// <para>The time zone for elastic scaling.</para>
            /// </summary>
            [NameInMap("CollationTimeZone")]
            [Validation(Required=false)]
            public CollationTimeZone CollationTimeZone { get; set; }

            /// <summary>
            /// <para>Specifies whether deletion protection is enabled for the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Deletion protection is enabled.</description></item>
            /// <item><description>false: Deletion protection is disabled.</description></item>
            /// </list>
            /// <para>Default value: false.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("DeletionProtection")]
            [Validation(Required=false)]
            public bool? DeletionProtection { get; set; }

            /// <summary>
            /// <para>The deployment mode of applications in the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NORMAL: non-high-availability deployment</description></item>
            /// <item><description>HA: high-availability deployment</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>HA</para>
            /// </summary>
            [NameInMap("DeployMode")]
            [Validation(Required=false)]
            public string DeployMode { get; set; }

            /// <summary>
            /// <para>The EMR service role.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AliyunEMRDefaultRole</para>
            /// </summary>
            [NameInMap("EmrDefaultRole")]
            [Validation(Required=false)]
            public string EmrDefaultRole { get; set; }

            /// <summary>
            /// <para>Specifies whether a HADOOP cluster supports passing application configurations when creating a cluster by cloning. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>False: not supported</description></item>
            /// <item><description>True: supported</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>True</para>
            /// </summary>
            [NameInMap("ExistCloneConfig")]
            [Validation(Required=false)]
            public bool? ExistCloneConfig { get; set; }

            /// <summary>
            /// <para>The node attributes.</para>
            /// </summary>
            [NameInMap("NodeAttributes")]
            [Validation(Required=false)]
            public NodeAttributes NodeAttributes { get; set; }

            /// <summary>
            /// <para>The array of node group configurations. The number of array elements N ranges from 1 to 100.</para>
            /// </summary>
            [NameInMap("NodeGroups")]
            [Validation(Required=false)]
            public List<NodeGroup> NodeGroups { get; set; }

            /// <summary>
            /// <para>The billing method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>PayAsYouGo: pay-as-you-go</description></item>
            /// <item><description>Subscription: subscription</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PayAsYouGo</para>
            /// </summary>
            [NameInMap("PaymentType")]
            [Validation(Required=false)]
            public string PaymentType { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The EMR release version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EMR-5.6.0</para>
            /// </summary>
            [NameInMap("ReleaseVersion")]
            [Validation(Required=false)]
            public string ReleaseVersion { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfmzabjyop****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The elastic scaling policies for each node group in the cluster.</para>
            /// </summary>
            [NameInMap("ScalingPolicies")]
            [Validation(Required=false)]
            public List<GetClusterCloneMetaResponseBodyClusterCloneMetaScalingPolicies> ScalingPolicies { get; set; }
            public class GetClusterCloneMetaResponseBodyClusterCloneMetaScalingPolicies : TeaModel {
                /// <summary>
                /// <para>The cluster ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>c-b933c5aac8fe****</para>
                /// </summary>
                [NameInMap("ClusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The maximum and minimum constraints on the number of nodes in the node group.</para>
                /// </summary>
                [NameInMap("Constraints")]
                [Validation(Required=false)]
                public GetClusterCloneMetaResponseBodyClusterCloneMetaScalingPoliciesConstraints Constraints { get; set; }
                public class GetClusterCloneMetaResponseBodyClusterCloneMetaScalingPoliciesConstraints : TeaModel {
                    /// <summary>
                    /// <para>The maximum number of nodes in the node group. Default value: 2000.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>200</para>
                    /// </summary>
                    [NameInMap("MaxCapacity")]
                    [Validation(Required=false)]
                    public int? MaxCapacity { get; set; }

                    /// <summary>
                    /// <para>The maximum on-demand capacity.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>200</para>
                    /// </summary>
                    [NameInMap("MaxOnDemandCapacity")]
                    [Validation(Required=false)]
                    public int? MaxOnDemandCapacity { get; set; }

                    /// <summary>
                    /// <para>The minimum number of nodes in the node group. Default value: 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>50</para>
                    /// </summary>
                    [NameInMap("MinCapacity")]
                    [Validation(Required=false)]
                    public int? MinCapacity { get; set; }

                }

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
                /// <para>emr-etltask</para>
                /// </summary>
                [NameInMap("NodeGroupName")]
                [Validation(Required=false)]
                public string NodeGroupName { get; set; }

                /// <summary>
                /// <para>The ID of the scaling policy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>asp-asduwe23znl***</para>
                /// </summary>
                [NameInMap("ScalingPolicyId")]
                [Validation(Required=false)]
                public string ScalingPolicyId { get; set; }

                /// <summary>
                /// <para>The type of the elastic policy.</para>
                /// 
                /// <b>Example:</b>
                /// <para>AUTO</para>
                /// </summary>
                [NameInMap("ScalingPolicyType")]
                [Validation(Required=false)]
                public string ScalingPolicyType { get; set; }

                /// <summary>
                /// <para>The list of elastic scaling rules.</para>
                /// </summary>
                [NameInMap("ScalingRules")]
                [Validation(Required=false)]
                public List<GetClusterCloneMetaResponseBodyClusterCloneMetaScalingPoliciesScalingRules> ScalingRules { get; set; }
                public class GetClusterCloneMetaResponseBodyClusterCloneMetaScalingPoliciesScalingRules : TeaModel {
                    /// <summary>
                    /// <para>The type of the scaling activity. This parameter is required. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>SCALE_OUT: scale-out</description></item>
                    /// <item><description>SCALE_IN: scale-in</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SCALE_OUT</para>
                    /// </summary>
                    [NameInMap("ActivityType")]
                    [Validation(Required=false)]
                    public string ActivityType { get; set; }

                    /// <summary>
                    /// <para>The adjustment value. This parameter is required and must be a positive integer that represents the number of instances to be added or removed.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("AdjustmentValue")]
                    [Validation(Required=false)]
                    public int? AdjustmentValue { get; set; }

                    /// <summary>
                    /// <para>The description of metric-based scaling.</para>
                    /// </summary>
                    [NameInMap("MetricsTrigger")]
                    [Validation(Required=false)]
                    public MetricsTrigger MetricsTrigger { get; set; }

                    /// <summary>
                    /// <para>The name of the elastic scaling rule.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>scaling-out-memory</para>
                    /// </summary>
                    [NameInMap("RuleName")]
                    [Validation(Required=false)]
                    public string RuleName { get; set; }

                    /// <summary>
                    /// <para>The description of time-based scaling.</para>
                    /// </summary>
                    [NameInMap("TimeTrigger")]
                    [Validation(Required=false)]
                    public TimeTrigger TimeTrigger { get; set; }

                    /// <summary>
                    /// <para>The type of the scaling rule. This parameter is required. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>TIME_TRIGGER: time-based scaling</description></item>
                    /// <item><description>METRICS_TRIGGER: metric-based scaling</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TIME_TRIGGER</para>
                    /// </summary>
                    [NameInMap("TriggerType")]
                    [Validation(Required=false)]
                    public string TriggerType { get; set; }

                }

            }

            /// <summary>
            /// <para>The Kerberos safe mode of the cluster. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NORMAL: normal pattern, Kerberos is not enabled.</description></item>
            /// <item><description>KERBEROS: Kerberos pattern is enabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NORMAL</para>
            /// </summary>
            [NameInMap("SecurityMode")]
            [Validation(Required=false)]
            public string SecurityMode { get; set; }

            /// <summary>
            /// <para>The subscription configuration.</para>
            /// </summary>
            [NameInMap("SubscriptionConfig")]
            [Validation(Required=false)]
            public SubscriptionConfig SubscriptionConfig { get; set; }

            /// <summary>
            /// <para>The list of cluster tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<Tag> Tags { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DD6B1B2A-5837-5237-ABE4-FF0C8944****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
