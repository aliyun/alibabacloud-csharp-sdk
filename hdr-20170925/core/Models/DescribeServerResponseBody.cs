// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeServerResponseBody : TeaModel {
        /// <summary>
        /// <para>The client agent port.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9080</para>
        /// </summary>
        [NameInMap("AgentPort")]
        [Validation(Required=false)]
        public int? AgentPort { get; set; }

        /// <summary>
        /// <para>The client version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3.7.3</para>
        /// </summary>
        [NameInMap("AgentVersion")]
        [Validation(Required=false)]
        public string AgentVersion { get; set; }

        /// <summary>
        /// <para>The alias.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bsdewmpci_rz</para>
        /// </summary>
        [NameInMap("Alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The connection status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>connected</para>
        /// </summary>
        [NameInMap("ConnectionStatus")]
        [Validation(Required=false)]
        public string ConnectionStatus { get; set; }

        /// <summary>
        /// <para>Indicates whether the instance is in a consistent state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Consistent")]
        [Validation(Required=false)]
        public bool? Consistent { get; set; }

        /// <summary>
        /// <para>The number of CPU cores.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("Cpu")]
        [Validation(Required=false)]
        public int? Cpu { get; set; }

        /// <summary>
        /// <para>The recovery point policy.</para>
        /// </summary>
        [NameInMap("CrashConsistentPointPolicy")]
        [Validation(Required=false)]
        public string CrashConsistentPointPolicy { get; set; }

        /// <summary>
        /// <para>The disk list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;id&quot;:&quot;0&quot;,&quot;boot&quot;:true,&quot;size&quot;:500363689984}]</para>
        /// </summary>
        [NameInMap("Disks")]
        [Validation(Required=false)]
        public string Disks { get; set; }

        /// <summary>
        /// <para>The error cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cdr.console.plugin.failed_to_connect</para>
        /// </summary>
        [NameInMap("Errno")]
        [Validation(Required=false)]
        public string Errno { get; set; }

        /// <summary>
        /// <para>The completed size of full replication, in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3285276688384</para>
        /// </summary>
        [NameInMap("FullSyncCurrentSize")]
        [Validation(Required=false)]
        public long? FullSyncCurrentSize { get; set; }

        /// <summary>
        /// <para>The progress percentage of full replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>17</para>
        /// </summary>
        [NameInMap("FullSyncProgress")]
        [Validation(Required=false)]
        public int? FullSyncProgress { get; set; }

        /// <summary>
        /// <para>The start time of full replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("FullSyncStartTime")]
        [Validation(Required=false)]
        public long? FullSyncStartTime { get; set; }

        /// <summary>
        /// <para>The total size of full replication, in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>365072220160</para>
        /// </summary>
        [NameInMap("FullSyncTotalSize")]
        [Validation(Required=false)]
        public long? FullSyncTotalSize { get; set; }

        /// <summary>
        /// <para>The hostname.</para>
        /// 
        /// <b>Example:</b>
        /// <para>iZ2ze0jazgwtuxettbk1ywZ</para>
        /// </summary>
        [NameInMap("Hostname")]
        [Validation(Required=false)]
        public string Hostname { get; set; }

        /// <summary>
        /// <para>The start time of incremental replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("IncrementalSyncStartTime")]
        [Validation(Required=false)]
        public long? IncrementalSyncStartTime { get; set; }

        /// <summary>
        /// <para>The IP address of the protected server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30.42.105.6</para>
        /// </summary>
        [NameInMap("IpAddress")]
        [Validation(Required=false)]
        public string IpAddress { get; set; }

        /// <summary>
        /// <para>The time when the latest recovery point was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1661419052</para>
        /// </summary>
        [NameInMap("LatestRecoveryPointTime")]
        [Validation(Required=false)]
        public string LatestRecoveryPointTime { get; set; }

        /// <summary>
        /// <para>The memory size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8589934591</para>
        /// </summary>
        [NameInMap("Memory")]
        [Validation(Required=false)]
        public long? Memory { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The supported operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;{&quot;Resynchronize&quot;:true,&quot;TestFailover&quot;:true,&quot;TestCleanup&quot;:true,&quot;ChangeRecoveryPoint&quot;:true,&quot;UnregisterServer&quot;:true,&quot;ReversedEnableReplication&quot;:true,&quot;ReversedDisableReplication&quot;:true,&quot;DisableReplication&quot;:true,&quot;CommitFailover&quot;:true,&quot;RestartServer&quot;:true,&quot;UpgradeServer&quot;:true,&quot;ForcedFailover&quot;:true,&quot;RepairReplication&quot;:true,&quot;EnableReplication&quot;:true,&quot;TriggerReversedRegister&quot;:true,&quot;SetupAgent&quot;:true,&quot;TriggerRegister&quot;:true,&quot;CollectSupportBundle&quot;:true,&quot;Failback&quot;:true}&quot;</para>
        /// </summary>
        [NameInMap("Operations")]
        [Validation(Required=false)]
        public string Operations { get; set; }

        /// <summary>
        /// <para>The source instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp19axn91irnsi9204xg</para>
        /// </summary>
        [NameInMap("OriginalInstanceId")]
        [Validation(Required=false)]
        public string OriginalInstanceId { get; set; }

        /// <summary>
        /// <para>The operating system details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CentOS;7.9.2009</para>
        /// </summary>
        [NameInMap("OsDetail")]
        [Validation(Required=false)]
        public string OsDetail { get; set; }

        /// <summary>
        /// <para>The operating system type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>linux</para>
        /// </summary>
        [NameInMap("OsType")]
        [Validation(Required=false)]
        public string OsType { get; set; }

        /// <summary>
        /// <para>The ID of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>si-0001jntih0phb0i2w1ya</para>
        /// </summary>
        [NameInMap("PrimarySiteId")]
        [Validation(Required=false)]
        public string PrimarySiteId { get; set; }

        /// <summary>
        /// <para>The ID of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp19axn91irnsi9204xg</para>
        /// </summary>
        [NameInMap("RecoveredInstanceId")]
        [Validation(Required=false)]
        public string RecoveredInstanceId { get; set; }

        /// <summary>
        /// <para>The IP address of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.2.2</para>
        /// </summary>
        [NameInMap("RecoveredIpAddress")]
        [Validation(Required=false)]
        public string RecoveredIpAddress { get; set; }

        /// <summary>
        /// <para>The number of CPU cores of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("RecoveryCpu")]
        [Validation(Required=false)]
        public int? RecoveryCpu { get; set; }

        /// <summary>
        /// <para>The performance level of the ESSD used by the drill or failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PL1</para>
        /// </summary>
        [NameInMap("RecoveryEssdPerformanceLevel")]
        [Validation(Required=false)]
        public string RecoveryEssdPerformanceLevel { get; set; }

        /// <summary>
        /// <para>The name of the instance used for failover.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HDR_Recovery-sr-000bzkmmlwghq3soqry2</para>
        /// </summary>
        [NameInMap("RecoveryInstanceName")]
        [Validation(Required=false)]
        public string RecoveryInstanceName { get; set; }

        /// <summary>
        /// <para>The instance type used for failover.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.c5.2xlarge</para>
        /// </summary>
        [NameInMap("RecoveryInstanceType")]
        [Validation(Required=false)]
        public string RecoveryInstanceType { get; set; }

        /// <summary>
        /// <para>The manually configured IP address of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.2.2</para>
        /// </summary>
        [NameInMap("RecoveryIpAddress")]
        [Validation(Required=false)]
        public string RecoveryIpAddress { get; set; }

        /// <summary>
        /// <para>The memory size of the instance used for failover.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4294967296</para>
        /// </summary>
        [NameInMap("RecoveryMemory")]
        [Validation(Required=false)]
        public long? RecoveryMemory { get; set; }

        /// <summary>
        /// <para>The vSwitch ID of the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-uf61v3bg6r790ir22jqv4</para>
        /// </summary>
        [NameInMap("RecoveryNetwork")]
        [Validation(Required=false)]
        public string RecoveryNetwork { get; set; }

        /// <summary>
        /// <para>The content of the script executed after the failover instance is started.</para>
        /// 
        /// <b>Example:</b>
        /// <para>echo &quot;127.0.0.1 kubernetes.docker.internal&quot; &gt;&gt; /etc/hosts</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptContent")]
        [Validation(Required=false)]
        public string RecoveryPostScriptContent { get; set; }

        /// <summary>
        /// <para>The type of the script executed after the drill instance is started. Valid value: SHELL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SHELL</para>
        /// </summary>
        [NameInMap("RecoveryPostScriptType")]
        [Validation(Required=false)]
        public string RecoveryPostScriptType { get; set; }

        /// <summary>
        /// <para>Specifies whether the drill instance retains the IP address of the source server. The vSwitch where the drill is performed must contain the corresponding CIDR block.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryReserveIp")]
        [Validation(Required=false)]
        public bool? RecoveryReserveIp { get; set; }

        /// <summary>
        /// <para>Specifies whether DHCP is used to automatically assign an IP address during recovery.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseDhcp")]
        [Validation(Required=false)]
        public bool? RecoveryUseDhcp { get; set; }

        /// <summary>
        /// <para>Specifies whether ESSDs are used as the cloud disk type for the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseEssd")]
        [Validation(Required=false)]
        public bool? RecoveryUseEssd { get; set; }

        /// <summary>
        /// <para>Specifies whether standard SSDs are used as the cloud disk type for the failover instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RecoveryUseSsd")]
        [Validation(Required=false)]
        public bool? RecoveryUseSsd { get; set; }

        /// <summary>
        /// <para>The infrastructure ID of the destination site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>is-000bzkmmlwgibbduuoff</para>
        /// </summary>
        [NameInMap("ReplicationInfrastructureId")]
        [Validation(Required=false)]
        public string ReplicationInfrastructureId { get; set; }

        /// <summary>
        /// <para>The infrastructure type used for replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun</para>
        /// </summary>
        [NameInMap("ReplicationInfrastructureType")]
        [Validation(Required=false)]
        public string ReplicationInfrastructureType { get; set; }

        /// <summary>
        /// <para>The vSwitch ID of the replication network.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1g0s2u3b2kbn46kiy53</para>
        /// </summary>
        [NameInMap("ReplicationNetwork")]
        [Validation(Required=false)]
        public string ReplicationNetwork { get; set; }

        /// <summary>
        /// <para>Specifies whether DHCP is used for replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReplicationUseDhcp")]
        [Validation(Required=false)]
        public bool? ReplicationUseDhcp { get; set; }

        /// <summary>
        /// <para>Specifies whether ESSDs are used for the shadow instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReplicationUseEssd")]
        [Validation(Required=false)]
        public bool? ReplicationUseEssd { get; set; }

        /// <summary>
        /// <para>Specifies whether the source server is used for reverse replication.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReplicationUseOriginalInstance")]
        [Validation(Required=false)]
        public bool? ReplicationUseOriginalInstance { get; set; }

        /// <summary>
        /// <para>Specifies whether standard SSDs are used for the shadow instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReplicationUseSsd")]
        [Validation(Required=false)]
        public bool? ReplicationUseSsd { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BBCC4082-98DF-5804-96C6-0E74C37C5867</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The recovery point objective, in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>45</para>
        /// </summary>
        [NameInMap("Rpo")]
        [Validation(Required=false)]
        public int? Rpo { get; set; }

        /// <summary>
        /// <para>The ID of the secondary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>si-000imvpcegvbh6i5kd2u</para>
        /// </summary>
        [NameInMap("SecondarySiteId")]
        [Validation(Required=false)]
        public string SecondarySiteId { get; set; }

        /// <summary>
        /// <para>The ID of the protected server.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sr-0005qxusucbiip0g6t93</para>
        /// </summary>
        [NameInMap("ServerId")]
        [Validation(Required=false)]
        public string ServerId { get; set; }

        /// <summary>
        /// <para>The gateway version of the primary site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3.7.3</para>
        /// </summary>
        [NameInMap("SourceGatewayVersion")]
        [Validation(Required=false)]
        public string SourceGatewayVersion { get; set; }

        /// <summary>
        /// <para>The instance status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>replicating</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The gateway version of the destination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp13zgzv13am2n2z92lb</para>
        /// </summary>
        [NameInMap("TargetGatewayVersion")]
        [Validation(Required=false)]
        public string TargetGatewayVersion { get; set; }

        /// <summary>
        /// <para>The task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t-0004ka624vrza82g46ne</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The status of disaster recovery drills.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testFailovered</para>
        /// </summary>
        [NameInMap("TestFailoverStatus")]
        [Validation(Required=false)]
        public string TestFailoverStatus { get; set; }

        /// <summary>
        /// <para>The ID of the instance used for disaster recovery drills.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp13zgzv13am2n2z92lb</para>
        /// </summary>
        [NameInMap("TestRecoveredInstanceId")]
        [Validation(Required=false)]
        public string TestRecoveredInstanceId { get; set; }

        /// <summary>
        /// <para>The name of the instance used for disaster recovery drills.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HDR_Recovery-sr-000c2rz7q8tak59pt6sw</para>
        /// </summary>
        [NameInMap("TestRecoveredInstanceName")]
        [Validation(Required=false)]
        public string TestRecoveredInstanceName { get; set; }

        /// <summary>
        /// <para>The IP address of the instance used for disaster recovery drills.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.2.2</para>
        /// </summary>
        [NameInMap("TestRecoveredIpAddress")]
        [Validation(Required=false)]
        public string TestRecoveredIpAddress { get; set; }

    }

}
