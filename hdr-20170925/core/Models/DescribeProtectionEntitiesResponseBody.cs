// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeProtectionEntitiesResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code or status code corresponding to the event. For ALARM events, this is the HDR business error code. For other event types, this field may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hdr.replicaGroup.ReplicaGroupInInvalidStatus</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned message. The value is successful if the call succeeds, or an error description if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The current page number for paging in the paged query. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The paging Settings for the number of entries per page in the paged query. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The protection instances.</para>
        /// </summary>
        [NameInMap("ProtectionEntities")]
        [Validation(Required=false)]
        public DescribeProtectionEntitiesResponseBodyProtectionEntities ProtectionEntities { get; set; }
        public class DescribeProtectionEntitiesResponseBodyProtectionEntities : TeaModel {
            /// <summary>
            /// <para>The list of protection instances.</para>
            /// </summary>
            [NameInMap("ProtectionEntity")]
            [Validation(Required=false)]
            public List<DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntity> ProtectionEntity { get; set; }
            public class DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntity : TeaModel {
                /// <summary>
                /// <para>The actual RPO, in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>900</para>
                /// </summary>
                [NameInMap("ActualRpo")]
                [Validation(Required=false)]
                public int? ActualRpo { get; set; }

                /// <summary>
                /// <para>The list of operations that can be executed on the protection instance. This list is determined by the protection instance status and the drill status. The values are the enumeration names of ProtectionInstanceAction. Common values include enableReplication (start replication), disableReplication (stop replication), testFailover (drill switch), testCleanup (drill cleanup), forcedFailover (forced fault switch), commitFailover (commit fault switch), failback (fault switchback), commitFailback (commit fault switchback), changeRecoveryPoint (change recovery point), reversedEnableReplication (start reverse replication), restart (restart), and unregister (unregister). An empty array is returned if no operations can be executed.</para>
                /// </summary>
                [NameInMap("AllowActions")]
                [Validation(Required=false)]
                public List<string> AllowActions { get; set; }

                /// <summary>
                /// <para>The extended information for continuous replication disaster recovery (hdr_cdp). This field is empty for cloud disk asynchronous replication (hdr_ebs).</para>
                /// </summary>
                [NameInMap("CdrExtendDTO")]
                [Validation(Required=false)]
                public DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityCdrExtendDTO CdrExtendDTO { get; set; }
                public class DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityCdrExtendDTO : TeaModel {
                    /// <summary>
                    /// <para>The protection instance ID used to filter the results. If this parameter is specified and no results are found, the ProtectionInstanceNotExist error code is returned.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pi-0007l1j3pd3vpljjlpv3</para>
                    /// </summary>
                    [NameInMap("ProtectionInstanceId")]
                    [Validation(Required=false)]
                    public string ProtectionInstanceId { get; set; }

                    /// <summary>
                    /// <para>The number of vCPUs of the ECS instance at the disaster recovery site.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("RecoveryCpu")]
                    [Validation(Required=false)]
                    public int? RecoveryCpu { get; set; }

                    /// <summary>
                    /// <para>The cloud disk category of the ECS instance at the disaster recovery site. Valid values: cloud, cloud_efficiency, cloud_ssd, cloud_pperf, cloud_sperf, cloud_essd, local_ssd_pro, local_hdd_pro, ephemeral, and ephemeral_ssd.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cloud_essd</para>
                    /// </summary>
                    [NameInMap("RecoveryDiskCategory")]
                    [Validation(Required=false)]
                    public string RecoveryDiskCategory { get; set; }

                    /// <summary>
                    /// <para>The elastic IP address (EIP) instance ID attached to the ECS instance at the disaster recovery site. This field is empty if no EIP is specified.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>eip-0007l1j3pd3vpljjlpv3</para>
                    /// </summary>
                    [NameInMap("RecoveryEipAddressId")]
                    [Validation(Required=false)]
                    public string RecoveryEipAddressId { get; set; }

                    /// <summary>
                    /// <para>The name of the ECS instance at the disaster recovery site.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>iZ0007l1j3pd3vpljjZ</para>
                    /// </summary>
                    [NameInMap("RecoveryInstanceName")]
                    [Validation(Required=false)]
                    public string RecoveryInstanceName { get; set; }

                    /// <summary>
                    /// <para>The instance type of the ECS instance at the disaster recovery site.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ecs.c6.large</para>
                    /// </summary>
                    [NameInMap("RecoveryInstanceType")]
                    [Validation(Required=false)]
                    public string RecoveryInstanceType { get; set; }

                    /// <summary>
                    /// <para>The memory size of the ECS instance at the disaster recovery site, in MB.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2048</para>
                    /// </summary>
                    [NameInMap("RecoveryMemory")]
                    [Validation(Required=false)]
                    public long? RecoveryMemory { get; set; }

                    /// <summary>
                    /// <para>The ID of the recovery point.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rp-0007l1j3pd3vpljjlpv3</para>
                    /// </summary>
                    [NameInMap("RecoveryPointId")]
                    [Validation(Required=false)]
                    public string RecoveryPointId { get; set; }

                    /// <summary>
                    /// <para>The time of the recovery point. The value is a UNIX timestamp in seconds (UTC).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1680016800</para>
                    /// </summary>
                    [NameInMap("RecoveryPointTime")]
                    [Validation(Required=false)]
                    public long? RecoveryPointTime { get; set; }

                    /// <summary>
                    /// <para>The content of the script to execute after recovery. This field is empty if the script type is NONE.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>#!/bin/sh
                    /// echo hello</para>
                    /// </summary>
                    [NameInMap("RecoveryPostScriptContent")]
                    [Validation(Required=false)]
                    public string RecoveryPostScriptContent { get; set; }

                    /// <summary>
                    /// <para>The type of script to execute after the ECS instance at the disaster recovery site is recovered. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>NONE: No script is executed.</description></item>
                    /// <item><description>BAT: Windows batch script.</description></item>
                    /// <item><description>POWERSHELL: PowerShell script.</description></item>
                    /// <item><description>SHELL: Shell script.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SHELL</para>
                    /// </summary>
                    [NameInMap("RecoveryPostScriptType")]
                    [Validation(Required=false)]
                    public string RecoveryPostScriptType { get; set; }

                    /// <summary>
                    /// <para>The ID of the storage set at the disaster recovery site.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ss-0007l1j3pd3vpljjlpv3</para>
                    /// </summary>
                    [NameInMap("RecoveryStorageSetId")]
                    [Validation(Required=false)]
                    public string RecoveryStorageSetId { get; set; }

                    /// <summary>
                    /// <para>The number of partitions in the storage set at the disaster recovery site.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("RecoveryStorageSetPartitionNumber")]
                    [Validation(Required=false)]
                    public int? RecoveryStorageSetPartitionNumber { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to reuse the original ECS instance at the production site for replication. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: Reuses the original instance.</description></item>
                    /// <item><description>false: Creates a new disaster recovery instance.</description></item>
                    /// </list>
                    /// </summary>
                    [NameInMap("ReplicationUseOriginalInstance")]
                    [Validation(Required=false)]
                    public bool? ReplicationUseOriginalInstance { get; set; }

                }

                /// <summary>
                /// <para>Indicates whether release protection is enabled for the production instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Release protection is enabled. The protection instance cannot be removed from the protection group.</description></item>
                /// <item><description>false: Release protection is disabled.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("DeletionProtection")]
                [Validation(Required=false)]
                public bool? DeletionProtection { get; set; }

                /// <summary>
                /// <para>The current replication direction. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>FORWARD: Forward replication from the production site to the disaster recovery site.</description></item>
                /// <item><description>REVERSED: Reverse replication from the disaster recovery site to the production site.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>FORWARD</para>
                /// </summary>
                [NameInMap("Direction")]
                [Validation(Required=false)]
                public string Direction { get; set; }

                /// <summary>
                /// <para>The number of protected cloud disks.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("DiskCount")]
                [Validation(Required=false)]
                public int? DiskCount { get; set; }

                /// <summary>
                /// <para>The total capacity of the protected cloud disks, in GB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("DiskSize")]
                [Validation(Required=false)]
                public int? DiskSize { get; set; }

                /// <summary>
                /// <para>The billing type of the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PostPaid</para>
                /// </summary>
                [NameInMap("DrChargeType")]
                [Validation(Required=false)]
                public string DrChargeType { get; set; }

                /// <summary>
                /// <para>The ECS instance ID at the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("DrInstanceId")]
                [Validation(Required=false)]
                public string DrInstanceId { get; set; }

                /// <summary>
                /// <para>The name of the ECS instance at the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("DrInstanceName")]
                [Validation(Required=false)]
                public string DrInstanceName { get; set; }

                /// <summary>
                /// <para>The drill ECS instance ID at the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("DrillInstanceId")]
                [Validation(Required=false)]
                public string DrillInstanceId { get; set; }

                /// <summary>
                /// <para>The name of the drill ECS instance at the disaster recovery site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("DrillInstanceName")]
                [Validation(Required=false)]
                public string DrillInstanceName { get; set; }

                /// <summary>
                /// <para>The drill ECS instance status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>testFailovering: Drill switch in progress.</description></item>
                /// <item><description>testFailovered: Drill switch completed.</description></item>
                /// <item><description>testFailoverError: Drill switch failed.</description></item>
                /// <item><description>testCleanuping: Drill cleanup in progress.</description></item>
                /// <item><description>testCleanupError: Drill cleanup failed.
                /// This field is empty if no drill has been performed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>testFailovered</para>
                /// </summary>
                [NameInMap("DrillStatus")]
                [Validation(Required=false)]
                public string DrillStatus { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use ProtectionInstanceId instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pi-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("EntityId")]
                [Validation(Required=false)]
                public string EntityId { get; set; }

                /// <summary>
                /// <para>The error code. This field is returned when the protection instance is in an abnormal state and is used to locate faults in the replication task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hdr.replicaGroup.ReplicaGroupInInvalidStatus</para>
                /// </summary>
                [NameInMap("Errno")]
                [Validation(Required=false)]
                public string Errno { get; set; }

                /// <summary>
                /// <para>The list of events for the protection instance, which records recent alerts and configuration change events for the instance. An empty array is returned if no events exist.</para>
                /// </summary>
                [NameInMap("Events")]
                [Validation(Required=false)]
                public List<DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityEvents> Events { get; set; }
                public class DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityEvents : TeaModel {
                    /// <summary>
                    /// <para>The error code or status code corresponding to the event. For ALARM events, this is the HDR business error code. For other event types, this field may be empty.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hdr.replicaGroup.ReplicaGroupInInvalidStatus</para>
                    /// </summary>
                    [NameInMap("Code")]
                    [Validation(Required=false)]
                    public string Code { get; set; }

                    /// <summary>
                    /// <para>The event type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>ALARM: Alert event.</description></item>
                    /// <item><description>SET_IMAGE_ID: Set recovery image.</description></item>
                    /// <item><description>SET_INSTANCE_TYPE: Set recovery instance type.</description></item>
                    /// <item><description>RECEIVE_META_DATA: Receive instance metadata.</description></item>
                    /// <item><description>SET_USER_AKSK: Set access credentials.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ALARM</para>
                    /// </summary>
                    [NameInMap("EventType")]
                    [Validation(Required=false)]
                    public string EventType { get; set; }

                    /// <summary>
                    /// <para>The event level. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>CRITICAL: Critical.</description></item>
                    /// <item><description>WARNING: Warning.</description></item>
                    /// <item><description>INFO: Information.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CRITICAL</para>
                    /// </summary>
                    [NameInMap("Level")]
                    [Validation(Required=false)]
                    public string Level { get; set; }

                    /// <summary>
                    /// <para>The event detail parameters in JSON string format. The content varies depending on the event type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{}</para>
                    /// </summary>
                    [NameInMap("Param")]
                    [Validation(Required=false)]
                    public string Param { get; set; }

                    /// <summary>
                    /// <para>The ID of the resource associated with the event. The target resource varies depending on the event type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>pi-0007l1j3pd3vpljjlpv3</para>
                    /// </summary>
                    [NameInMap("RelationId")]
                    [Validation(Required=false)]
                    public string RelationId { get; set; }

                }

                /// <summary>
                /// <para>The expected recovery point objective (RPO), in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>900</para>
                /// </summary>
                [NameInMap("ExpectRpo")]
                [Validation(Required=false)]
                public int? ExpectRpo { get; set; }

                /// <summary>
                /// <para>The recovery policy. This field is returned only for continuous replication disaster recovery (hdr_cdp) and is empty for cloud disk asynchronous replication (hdr_ebs).</para>
                /// </summary>
                [NameInMap("FailoverStrategy")]
                [Validation(Required=false)]
                public DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityFailoverStrategy FailoverStrategy { get; set; }
                public class DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityFailoverStrategy : TeaModel {
                    /// <summary>
                    /// <para>The custom user data of the ECS instance at the disaster recovery site, which must be Base64-encoded. This field is returned only for continuous replication disaster recovery (hdr_cdp).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ZWNobyBoZWxsbyBlY3Mh</para>
                    /// </summary>
                    [NameInMap("UserData")]
                    [Validation(Required=false)]
                    public string UserData { get; set; }

                }

                /// <summary>
                /// <para>The size of replicated data, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>900000</para>
                /// </summary>
                [NameInMap("FullSyncCurrentSize")]
                [Validation(Required=false)]
                public long? FullSyncCurrentSize { get; set; }

                /// <summary>
                /// <para>The progress of full replication, as an integer percentage ranging from 0 to 100. This field is returned only when the instance is in the full replication state.</para>
                /// 
                /// <b>Example:</b>
                /// <para>90</para>
                /// </summary>
                [NameInMap("FullSyncProgress")]
                [Validation(Required=false)]
                public int? FullSyncProgress { get; set; }

                /// <summary>
                /// <para>The start time of full replication. The value is a UNIX timestamp in seconds (UTC). This field is returned only when the instance is in the full replication state.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1680016800</para>
                /// </summary>
                [NameInMap("FullSyncStartTime")]
                [Validation(Required=false)]
                public long? FullSyncStartTime { get; set; }

                /// <summary>
                /// <para>The total size of full replication, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10244444</para>
                /// </summary>
                [NameInMap("FullSyncTotalSize")]
                [Validation(Required=false)]
                public long? FullSyncTotalSize { get; set; }

                /// <summary>
                /// <para>The protection group ID used to filter the results.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pg-0006k0i2oc2uokiikou2</para>
                /// </summary>
                [NameInMap("GroupId")]
                [Validation(Required=false)]
                public string GroupId { get; set; }

                /// <summary>
                /// <para>The billing type of the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PostPaid</para>
                /// </summary>
                [NameInMap("ProductChargeType")]
                [Validation(Required=false)]
                public string ProductChargeType { get; set; }

                /// <summary>
                /// <para>The ECS instance ID at the production site, which is the protected instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("ProductInstanceId")]
                [Validation(Required=false)]
                public string ProductInstanceId { get; set; }

                /// <summary>
                /// <para>The name of the ECS instance at the production site.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("ProductInstanceName")]
                [Validation(Required=false)]
                public string ProductInstanceName { get; set; }

                /// <summary>
                /// <para>The protection instance ID used to filter the results. If this parameter is specified and no results are found, the ProtectionInstanceNotExist error code is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>pi-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("ProtectionInstanceId")]
                [Validation(Required=false)]
                public string ProtectionInstanceId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use DrInstanceId instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("RecoveredInstanceId")]
                [Validation(Required=false)]
                public string RecoveredInstanceId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use DrInstanceName instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("RecoveredInstanceName")]
                [Validation(Required=false)]
                public string RecoveredInstanceName { get; set; }

                /// <summary>
                /// <para>The replication health status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>healthy: Normal.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>healthy</para>
                /// </summary>
                [NameInMap("ReplicationHealth")]
                [Validation(Required=false)]
                public string ReplicationHealth { get; set; }

                /// <summary>
                /// <para>The replication instance ID at the disaster recovery site. This field is returned only for continuous replication disaster recovery (hdr_cdp).</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("ReplicationInstanceId")]
                [Validation(Required=false)]
                public string ReplicationInstanceId { get; set; }

                /// <summary>
                /// <para>The name of the replication instance at the disaster recovery site. This field is returned only for continuous replication disaster recovery (hdr_cdp).</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("ReplicationInstanceName")]
                [Validation(Required=false)]
                public string ReplicationInstanceName { get; set; }

                /// <summary>
                /// <para>The replication policy. This field is returned only for continuous replication disaster recovery (hdr_cdp) and is empty for cloud disk asynchronous replication (hdr_ebs).</para>
                /// </summary>
                [NameInMap("ReplicationStrategy")]
                [Validation(Required=false)]
                public DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityReplicationStrategy ReplicationStrategy { get; set; }
                public class DescribeProtectionEntitiesResponseBodyProtectionEntitiesProtectionEntityReplicationStrategy : TeaModel {
                    /// <summary>
                    /// <para>The application consistency policy. This field is returned only for continuous replication disaster recovery (hdr_cdp).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>app</para>
                    /// </summary>
                    [NameInMap("AppConsistencyPolicy")]
                    [Validation(Required=false)]
                    public string AppConsistencyPolicy { get; set; }

                    /// <summary>
                    /// <para>The consistency type. This field is returned only for continuous replication disaster recovery (hdr_cdp).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>crash</para>
                    /// </summary>
                    [NameInMap("ConsistentType")]
                    [Validation(Required=false)]
                    public string ConsistentType { get; set; }

                    /// <summary>
                    /// <para>The crash consistency policy. This field is returned only for continuous replication disaster recovery (hdr_cdp).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>crash</para>
                    /// </summary>
                    [NameInMap("CrashConsistencyPolicy")]
                    [Validation(Required=false)]
                    public string CrashConsistencyPolicy { get; set; }

                }

                /// <summary>
                /// <para>The ID of the site pair.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("SitePairId")]
                [Validation(Required=false)]
                public string SitePairId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use ProductInstanceId instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("SourceInstanceId")]
                [Validation(Required=false)]
                public string SourceInstanceId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use ProductInstanceName instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("SourceInstanceName")]
                [Validation(Required=false)]
                public string SourceInstanceName { get; set; }

                /// <summary>
                /// <para>The time when protection was enabled. The value is a UNIX timestamp in seconds (UTC).</para>
                /// 
                /// <b>Example:</b>
                /// <para>1680016800</para>
                /// </summary>
                [NameInMap("StartProtectTimestamp")]
                [Validation(Required=false)]
                public string StartProtectTimestamp { get; set; }

                /// <summary>
                /// <para>The protection instance status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>preparing: Preparing.</description></item>
                /// <item><description>agentInstalling: Installing the agent.</description></item>
                /// <item><description>agentInstalled: Agent installed.</description></item>
                /// <item><description>agentInstallError: Agent installation failed.</description></item>
                /// <item><description>registering: Registering.</description></item>
                /// <item><description>registered: Registered.</description></item>
                /// <item><description>registerError: Registration failed.</description></item>
                /// <item><description>initialized: Initialized.</description></item>
                /// <item><description>enableReplicating: Starting replication.</description></item>
                /// <item><description>enableReplicatingError: Failed to start replication.</description></item>
                /// <item><description>initialFullSync: Performing full replication.</description></item>
                /// <item><description>replicating: Performing incremental replication.</description></item>
                /// <item><description>replicatingError: Replication fault.</description></item>
                /// <item><description>disableReplicating: Stopping replication.</description></item>
                /// <item><description>disableReplicatingError: Failed to stop replication.</description></item>
                /// <item><description>failovering: Fault switch in progress.</description></item>
                /// <item><description>failovered: Fault switch completed.</description></item>
                /// <item><description>failoverError: Fault switch failed.</description></item>
                /// <item><description>committing: Committing.</description></item>
                /// <item><description>committed: Committed.</description></item>
                /// <item><description>commitError: Commit failed.</description></item>
                /// <item><description>failbackCommitting: Committing fault switchback.</description></item>
                /// <item><description>failbackCommitError: Fault switchback commit failed.</description></item>
                /// <item><description>reversedRegistering: Performing reverse registration.</description></item>
                /// <item><description>reversedRegistered: Reverse registration completed.</description></item>
                /// <item><description>reversedRegisterError: Reverse registration failed.</description></item>
                /// <item><description>reversedInitialized: Reverse initialization completed.</description></item>
                /// <item><description>reversedEnableReplicating: Starting reverse replication.</description></item>
                /// <item><description>reversedEnableReplicatingError: Failed to start reverse replication.</description></item>
                /// <item><description>reversedInitialFullSync: Performing reverse full replication.</description></item>
                /// <item><description>reversedReplicating: Performing reverse incremental replication.</description></item>
                /// <item><description>reversedReplicatingError: Reverse replication fault.</description></item>
                /// <item><description>reversedDisableReplicating: Stopping reverse replication.</description></item>
                /// <item><description>reversedDisableReplicatingError: Failed to stop reverse replication.</description></item>
                /// <item><description>failbacking: Performing fault switchback.</description></item>
                /// <item><description>failbacked: Fault switchback completed.</description></item>
                /// <item><description>failbackError: Fault switchback failed.</description></item>
                /// <item><description>unregistering: Unregistering.</description></item>
                /// <item><description>unregisterError: Unregistration failed.</description></item>
                /// <item><description>repairReplicating: Repairing replication.</description></item>
                /// <item><description>repairReplicatingError: Replication repair failed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>replicating</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The recovery instance ID at the disaster recovery site. This field is returned only for continuous replication disaster recovery (hdr_cdp) and is empty for cloud disk asynchronous replication (hdr_ebs).</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("TargetInstanceId")]
                [Validation(Required=false)]
                public string TargetInstanceId { get; set; }

                /// <summary>
                /// <para>The name of the recovery instance at the disaster recovery site. This field is returned only for continuous replication disaster recovery (hdr_cdp).</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("TargetInstanceName")]
                [Validation(Required=false)]
                public string TargetInstanceName { get; set; }

                /// <summary>
                /// <para>The ID of the task that is currently being executed on the protection instance. This field is empty if no task is being executed.</para>
                /// 
                /// <b>Example:</b>
                /// <para>t-000kyewg2qg82ywwy28g</para>
                /// </summary>
                [NameInMap("TaskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use DrillInstanceId instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>i-0007l1j3pd3vpljjlpv3</para>
                /// </summary>
                [NameInMap("TestRecoveredInstanceId")]
                [Validation(Required=false)]
                public string TestRecoveredInstanceId { get; set; }

                /// <summary>
                /// <para><b>[Deprecated]</b> Use DrillInstanceName instead.</para>
                /// 
                /// <b>Example:</b>
                /// <para>iZ0007l1j3pd3vpljjZ</para>
                /// </summary>
                [NameInMap("TestRecoveredInstanceName")]
                [Validation(Required=false)]
                public string TestRecoveredInstanceName { get; set; }

                /// <summary>
                /// <para>The instance protection type. This field is not used in the current version and the returned value has no business meaning.</para>
                /// 
                /// <b>Example:</b>
                /// <para>type</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID. This ID is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. If the value is false, the gateway maps the response to an API error based on the Code and Message fields.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of records that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>21</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
