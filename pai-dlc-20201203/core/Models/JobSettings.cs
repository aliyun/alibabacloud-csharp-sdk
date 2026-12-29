// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class JobSettings : TeaModel {
        /// <summary>
        /// <para>The additional advanced parameter settings.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;vm.max_map_count&quot;:&quot;262144&quot;}</para>
        /// </summary>
        [NameInMap("AdvancedSettings")]
        [Validation(Required=false)]
        public Dictionary<string, object> AdvancedSettings { get; set; }

        /// <summary>
        /// <para>Specifies whether to mount all RDMA network interface controllers (NICs).</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AllocateAllRDMADevices")]
        [Validation(Required=false)]
        public bool? AllocateAllRDMADevices { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow the job to be scheduled to nodes that are marked as unschedulable or included in the workspace blacklist. When enabled, node status checks are skipped and the corresponding bypass configurations are applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AllowUnschedulableNodes")]
        [Validation(Required=false)]
        public bool? AllowUnschedulableNodes { get; set; }

        /// <summary>
        /// <para>The ID of the business user associated with the job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>16****</para>
        /// </summary>
        [NameInMap("BusinessUserId")]
        [Validation(Required=false)]
        public string BusinessUserId { get; set; }

        /// <summary>
        /// <para>The caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SilkFlow</para>
        /// </summary>
        [NameInMap("Caller")]
        [Validation(Required=false)]
        public string Caller { get; set; }

        /// <summary>
        /// <para>The cross-account VPC configuration. Currently, only one VPC is allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///   {
        ///     &quot;VpcId&quot;: &quot;vpc-xxx&quot;,
        ///     &quot;SwitchId&quot;: &quot;vsw-xxx&quot;,
        ///     &quot;SecurityGroupId&quot;: &quot;sg-xxx&quot;,
        ///     &quot;RoleChain&quot;: &quot;[{&quot;roleType&quot;:&quot;service&quot;,&quot;roleArn&quot;:&quot;acs:ram::Bailian resource account UID:role/bailiantodlcrole&quot;,&quot;assumeRoleFor&quot;:&quot;Bailian resource account UID&quot;},{&quot;roleType&quot;:&quot;user&quot;,&quot;roleArn&quot;:&quot;acs:ram::Bailian service account UID:role/roletoassumecustomerrole&quot;},{&quot;roleType&quot;:&quot;service&quot;,&quot;roleArn&quot;:&quot;acs:ram::End user UID:role/user-role&quot;,&quot;assumeRoleFor&quot;:&quot;End user UID&quot;}]&quot;,
        ///     &quot;ExtendedCIDRs&quot;: [
        ///       &quot;192.168.0.0/24&quot;,
        ///       &quot;192.168.1.0/24&quot;
        ///     ]
        ///   }
        /// ]</para>
        /// </summary>
        [NameInMap("CrossAccountVpcs")]
        [Validation(Required=false)]
        public List<UserVpc> CrossAccountVpcs { get; set; }

        /// <summary>
        /// <para>The DataJuicer job configuration.</para>
        /// </summary>
        [NameInMap("DataJuicerConfig")]
        [Validation(Required=false)]
        public DataJuicerConfig DataJuicerConfig { get; set; }

        /// <summary>
        /// <para>Specifies whether to skip the ECS inventory check. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DisableEcsStockCheck")]
        [Validation(Required=false)]
        public bool? DisableEcsStockCheck { get; set; }

        /// <summary>
        /// <para>The NVIDIA driver configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>535.54.03</para>
        /// </summary>
        [NameInMap("Driver")]
        [Validation(Required=false)]
        public string Driver { get; set; }

        /// <summary>
        /// <para>The maximum number of restarts for an elastic spot job.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("ElasticSpotJobMaxRestartTimes")]
        [Validation(Required=false)]
        public int? ElasticSpotJobMaxRestartTimes { get; set; }

        /// <summary>
        /// <para>The CPU affinity settings. This setting takes effect only when general-purpose computing subscription resources are used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableCPUAffinity")]
        [Validation(Required=false)]
        public bool? EnableCPUAffinity { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the DSW development mode for the job. When enabled, a sidecar container is injected into the pod.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableDSWDev")]
        [Validation(Required=false)]
        public bool? EnableDSWDev { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable fault tolerance monitoring for the job. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableErrorMonitoringInAIMaster")]
        [Validation(Required=false)]
        public bool? EnableErrorMonitoringInAIMaster { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow job nodes to communicate with each other over SSH. The image must have SSHD built in. This parameter takes effect only for PyTorch jobs that use self-managed computing resources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableIntraJobSSH")]
        [Validation(Required=false)]
        public bool? EnableIntraJobSSH { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow OSS append writes. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableOssAppend")]
        [Validation(Required=false)]
        public bool? EnableOssAppend { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow the job to use RDMA. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableRDMA")]
        [Validation(Required=false)]
        public bool? EnableRDMA { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the computing power health check for the job. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableSanityCheck")]
        [Validation(Required=false)]
        public bool? EnableSanityCheck { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow the job to use tide resources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true</description></item>
        /// <item><description>false</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableTideResource")]
        [Validation(Required=false)]
        public bool? EnableTideResource { get; set; }

        /// <summary>
        /// <para>The configuration parameters for fault tolerance monitoring after it is enabled, such as specifying whether to enable log hang-based detection.</para>
        /// 
        /// <b>Example:</b>
        /// <para>--enable-log-hang-detection true</para>
        /// </summary>
        [NameInMap("ErrorMonitoringArgs")]
        [Validation(Required=false)]
        public string ErrorMonitoringArgs { get; set; }

        /// <summary>
        /// <para>The retention duration after the job is completed, in minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("JobReservedMinutes")]
        [Validation(Required=false)]
        public int? JobReservedMinutes { get; set; }

        /// <summary>
        /// <para>The retention policy after the job is completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Always</para>
        /// </summary>
        [NameInMap("JobReservedPolicy")]
        [Validation(Required=false)]
        public string JobReservedPolicy { get; set; }

        /// <summary>
        /// <para>The output model configuration. This parameter takes effect only in joint training scenarios.</para>
        /// </summary>
        [NameInMap("ModelConfig")]
        [Validation(Required=false)]
        public ModelConfig ModelConfig { get; set; }

        /// <summary>
        /// <para>The oversold resource usage mode for the job (not accepted, accepted, or only accepted).</para>
        /// 
        /// <b>Example:</b>
        /// <para>AcceptQuotaOverSold</para>
        /// </summary>
        [NameInMap("OversoldType")]
        [Validation(Required=false)]
        public string OversoldType { get; set; }

        /// <summary>
        /// <para>The performance collection configuration for training jobs, which is used to control whether to enable PerfTracker and configure the collection step range and other collection parameters. Only PyTorchJob-type jobs are supported.</para>
        /// </summary>
        [NameInMap("PerfTracker")]
        [Validation(Required=false)]
        public JobSettingsPerfTracker PerfTracker { get; set; }
        public class JobSettingsPerfTracker : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable PerfTracker performance collection. A value of true indicates that the collection is enabled, and a value of false indicates that the collection is disabled. Default value: false. If the collection is enabled but no collection policy is configured, you can manually trigger the collection during job execution.</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The training step at which performance collection ends, excluding this step. The value must be greater than the actual start step of the collection. This parameter is not required in continuous collection mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>13</para>
            /// </summary>
            [NameInMap("EndStep")]
            [Validation(Required=false)]
            public long? EndStep { get; set; }

            /// <summary>
            /// <para>The additional startup parameters for PerfTracker. Separate multiple parameters with spaces. You can use this parameter to specify the rank for collection, continuous collection mode, and more. You cannot use this parameter to repeatedly specify the start and end steps for collection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>--rank=0</para>
            /// </summary>
            [NameInMap("Params")]
            [Validation(Required=false)]
            public string Params { get; set; }

            /// <summary>
            /// <para>The training step at which performance collection starts, including this step. The value must be an integer greater than or equal to 1. If this parameter is set to 1, the collection actually starts from step 2.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8</para>
            /// </summary>
            [NameInMap("StartStep")]
            [Validation(Required=false)]
            public long? StartStep { get; set; }

        }

        /// <summary>
        /// <para>The pipeline ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pid-12****</para>
        /// </summary>
        [NameInMap("PipelineId")]
        [Validation(Required=false)]
        public string PipelineId { get; set; }

        /// <summary>
        /// <para>The configuration parameters for the computing power health check.</para>
        /// 
        /// <b>Example:</b>
        /// <para>--sanity-check-timing=AfterJobFaultTolerant --sanity-check-timeout-ops=MarkJobFail</para>
        /// </summary>
        [NameInMap("SanityCheckArgs")]
        [Validation(Required=false)]
        public string SanityCheckArgs { get; set; }

        /// <summary>
        /// <para>The shell used to execute job commands, which can be /bin/sh or /bin/bash.</para>
        /// 
        /// <b>Example:</b>
        /// <para>/bin/bash</para>
        /// </summary>
        [NameInMap("Shell")]
        [Validation(Required=false)]
        public string Shell { get; set; }

        /// <summary>
        /// <para>The custom tags.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;app&quot;:&quot;training&quot;}</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public Dictionary<string, string> Tags { get; set; }

        /// <summary>
        /// <para>The grace period to wait for the pod to exit when the job is terminated, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("TerminationGracePeriodSeconds")]
        [Validation(Required=false)]
        public long? TerminationGracePeriodSeconds { get; set; }

    }

}
