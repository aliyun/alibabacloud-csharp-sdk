// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Rds20140815.Models
{
    public class DescribeDBInstanceAttributeResponseBody : TeaModel {
        [NameInMap("Items")]
        [Validation(Required=false)]
        public DescribeDBInstanceAttributeResponseBodyItems Items { get; set; }
        public class DescribeDBInstanceAttributeResponseBodyItems : TeaModel {
            [NameInMap("DBInstanceAttribute")]
            [Validation(Required=false)]
            public List<DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttribute> DBInstanceAttribute { get; set; }
            public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttribute : TeaModel {
                [NameInMap("AccountMaxQuantity")]
                [Validation(Required=false)]
                public int? AccountMaxQuantity { get; set; }

                [NameInMap("AdvancedFeatures")]
                [Validation(Required=false)]
                public string AdvancedFeatures { get; set; }

                [NameInMap("AutoUpgradeMinorVersion")]
                [Validation(Required=false)]
                public string AutoUpgradeMinorVersion { get; set; }

                [NameInMap("AvailabilityValue")]
                [Validation(Required=false)]
                public string AvailabilityValue { get; set; }

                [NameInMap("BabelfishConfig")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeBabelfishConfig BabelfishConfig { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeBabelfishConfig : TeaModel {
                    [NameInMap("BabelfishEnabled")]
                    [Validation(Required=false)]
                    public string BabelfishEnabled { get; set; }

                    [NameInMap("MigrationMode")]
                    [Validation(Required=false)]
                    public string MigrationMode { get; set; }

                }

                [NameInMap("BlueGreenDeploymentName")]
                [Validation(Required=false)]
                public string BlueGreenDeploymentName { get; set; }

                [NameInMap("BlueInstanceName")]
                [Validation(Required=false)]
                public string BlueInstanceName { get; set; }

                [NameInMap("BpeEnabled")]
                [Validation(Required=false)]
                public string BpeEnabled { get; set; }

                [NameInMap("BurstingEnabled")]
                [Validation(Required=false)]
                public bool? BurstingEnabled { get; set; }

                [NameInMap("CanTempUpgrade")]
                [Validation(Required=false)]
                public bool? CanTempUpgrade { get; set; }

                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                [NameInMap("ColdDataEnabled")]
                [Validation(Required=false)]
                public bool? ColdDataEnabled { get; set; }

                [NameInMap("ColdDataType")]
                [Validation(Required=false)]
                public string ColdDataType { get; set; }

                [NameInMap("Collation")]
                [Validation(Required=false)]
                public string Collation { get; set; }

                [NameInMap("CompressionMode")]
                [Validation(Required=false)]
                public string CompressionMode { get; set; }

                [NameInMap("CompressionRatio")]
                [Validation(Required=false)]
                public string CompressionRatio { get; set; }

                [NameInMap("ComputeBurstEnabled")]
                [Validation(Required=false)]
                public bool? ComputeBurstEnabled { get; set; }

                [NameInMap("ConnectionMode")]
                [Validation(Required=false)]
                public string ConnectionMode { get; set; }

                [NameInMap("ConnectionString")]
                [Validation(Required=false)]
                public string ConnectionString { get; set; }

                [NameInMap("ConsoleVersion")]
                [Validation(Required=false)]
                public string ConsoleVersion { get; set; }

                [NameInMap("CreationTime")]
                [Validation(Required=false)]
                public string CreationTime { get; set; }

                [NameInMap("CurrentKernelVersion")]
                [Validation(Required=false)]
                public string CurrentKernelVersion { get; set; }

                [NameInMap("DBClusterNodes")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeDBClusterNodes DBClusterNodes { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeDBClusterNodes : TeaModel {
                    [NameInMap("DBClusterNode")]
                    [Validation(Required=false)]
                    public List<DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeDBClusterNodesDBClusterNode> DBClusterNode { get; set; }
                    public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeDBClusterNodesDBClusterNode : TeaModel {
                        [NameInMap("ClassCode")]
                        [Validation(Required=false)]
                        public string ClassCode { get; set; }

                        [NameInMap("ClassType")]
                        [Validation(Required=false)]
                        public string ClassType { get; set; }

                        [NameInMap("Cpu")]
                        [Validation(Required=false)]
                        public string Cpu { get; set; }

                        [NameInMap("DisasterRecoveryNode")]
                        [Validation(Required=false)]
                        public bool? DisasterRecoveryNode { get; set; }

                        [NameInMap("Memory")]
                        [Validation(Required=false)]
                        public string Memory { get; set; }

                        [NameInMap("NodeId")]
                        [Validation(Required=false)]
                        public string NodeId { get; set; }

                        [NameInMap("NodeRegionId")]
                        [Validation(Required=false)]
                        public string NodeRegionId { get; set; }

                        [NameInMap("NodeRole")]
                        [Validation(Required=false)]
                        public string NodeRole { get; set; }

                        [NameInMap("NodeZoneId")]
                        [Validation(Required=false)]
                        public string NodeZoneId { get; set; }

                        [NameInMap("Status")]
                        [Validation(Required=false)]
                        public string Status { get; set; }

                    }

                }

                [NameInMap("DBInstanceCPU")]
                [Validation(Required=false)]
                public string DBInstanceCPU { get; set; }

                [NameInMap("DBInstanceClass")]
                [Validation(Required=false)]
                public string DBInstanceClass { get; set; }

                [NameInMap("DBInstanceClassType")]
                [Validation(Required=false)]
                public string DBInstanceClassType { get; set; }

                [NameInMap("DBInstanceDescription")]
                [Validation(Required=false)]
                public string DBInstanceDescription { get; set; }

                [NameInMap("DBInstanceDiskUsed")]
                [Validation(Required=false)]
                public string DBInstanceDiskUsed { get; set; }

                [NameInMap("DBInstanceId")]
                [Validation(Required=false)]
                public string DBInstanceId { get; set; }

                [NameInMap("DBInstanceMemory")]
                [Validation(Required=false)]
                public long? DBInstanceMemory { get; set; }

                [NameInMap("DBInstanceNetType")]
                [Validation(Required=false)]
                public string DBInstanceNetType { get; set; }

                [NameInMap("DBInstanceStatus")]
                [Validation(Required=false)]
                public string DBInstanceStatus { get; set; }

                [NameInMap("DBInstanceStorage")]
                [Validation(Required=false)]
                public int? DBInstanceStorage { get; set; }

                [NameInMap("DBInstanceStorageType")]
                [Validation(Required=false)]
                public string DBInstanceStorageType { get; set; }

                [NameInMap("DBInstanceType")]
                [Validation(Required=false)]
                public string DBInstanceType { get; set; }

                [NameInMap("DBMaxQuantity")]
                [Validation(Required=false)]
                public int? DBMaxQuantity { get; set; }

                [NameInMap("DedicatedHostGroupId")]
                [Validation(Required=false)]
                public string DedicatedHostGroupId { get; set; }

                [NameInMap("DeletionProtection")]
                [Validation(Required=false)]
                public bool? DeletionProtection { get; set; }

                [NameInMap("DisasterRecoveryInfo")]
                [Validation(Required=false)]
                public string DisasterRecoveryInfo { get; set; }

                [NameInMap("DisasterRecoveryInstances")]
                [Validation(Required=false)]
                public string DisasterRecoveryInstances { get; set; }

                [NameInMap("DrReplicaInfo")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeDrReplicaInfo DrReplicaInfo { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeDrReplicaInfo : TeaModel {
                    [NameInMap("InsName")]
                    [Validation(Required=false)]
                    public string InsName { get; set; }

                    [NameInMap("Region")]
                    [Validation(Required=false)]
                    public string Region { get; set; }

                    [NameInMap("UnitCode")]
                    [Validation(Required=false)]
                    public string UnitCode { get; set; }

                }

                [NameInMap("Engine")]
                [Validation(Required=false)]
                public string Engine { get; set; }

                [NameInMap("EngineVersion")]
                [Validation(Required=false)]
                public string EngineVersion { get; set; }

                [NameInMap("ExpireTime")]
                [Validation(Required=false)]
                public string ExpireTime { get; set; }

                [NameInMap("Extra")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeExtra Extra { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeExtra : TeaModel {
                    [NameInMap("AccountSecurityPolicy")]
                    [Validation(Required=false)]
                    public string AccountSecurityPolicy { get; set; }

                    [NameInMap("DBInstanceIds")]
                    [Validation(Required=false)]
                    public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeExtraDBInstanceIds DBInstanceIds { get; set; }
                    public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeExtraDBInstanceIds : TeaModel {
                        [NameInMap("DBInstanceId")]
                        [Validation(Required=false)]
                        public List<string> DBInstanceId { get; set; }

                    }

                    [NameInMap("RecoveryModel")]
                    [Validation(Required=false)]
                    public string RecoveryModel { get; set; }

                }

                [NameInMap("GeneralGroupName")]
                [Validation(Required=false)]
                public string GeneralGroupName { get; set; }

                [NameInMap("GreenInstanceName")]
                [Validation(Required=false)]
                public string GreenInstanceName { get; set; }

                [NameInMap("GuardDBInstanceId")]
                [Validation(Required=false)]
                public string GuardDBInstanceId { get; set; }

                [NameInMap("IPType")]
                [Validation(Required=false)]
                public string IPType { get; set; }

                [NameInMap("IncrementSourceDBInstanceId")]
                [Validation(Required=false)]
                public string IncrementSourceDBInstanceId { get; set; }

                [NameInMap("InstanceNetworkType")]
                [Validation(Required=false)]
                public string InstanceNetworkType { get; set; }

                [NameInMap("InstructionSetArch")]
                [Validation(Required=false)]
                public string InstructionSetArch { get; set; }

                [NameInMap("IoAccelerationEnabled")]
                [Validation(Required=false)]
                public string IoAccelerationEnabled { get; set; }

                [NameInMap("IsAnalyticIns")]
                [Validation(Required=false)]
                public bool? IsAnalyticIns { get; set; }

                [NameInMap("IsAnalyticReadOnlyIns")]
                [Validation(Required=false)]
                public bool? IsAnalyticReadOnlyIns { get; set; }

                [NameInMap("LatestKernelVersion")]
                [Validation(Required=false)]
                public string LatestKernelVersion { get; set; }

                [NameInMap("LockMode")]
                [Validation(Required=false)]
                public string LockMode { get; set; }

                [NameInMap("LockReason")]
                [Validation(Required=false)]
                public string LockReason { get; set; }

                [NameInMap("MaintainTime")]
                [Validation(Required=false)]
                public string MaintainTime { get; set; }

                [NameInMap("MasterInstanceId")]
                [Validation(Required=false)]
                public string MasterInstanceId { get; set; }

                [NameInMap("MasterZone")]
                [Validation(Required=false)]
                public string MasterZone { get; set; }

                [NameInMap("MaxConnections")]
                [Validation(Required=false)]
                public int? MaxConnections { get; set; }

                [NameInMap("MaxIOMBPS")]
                [Validation(Required=false)]
                public int? MaxIOMBPS { get; set; }

                [NameInMap("MaxIOPS")]
                [Validation(Required=false)]
                public int? MaxIOPS { get; set; }

                [NameInMap("MultipleTempUpgrade")]
                [Validation(Required=false)]
                public bool? MultipleTempUpgrade { get; set; }

                [NameInMap("NodePerformance")]
                [Validation(Required=false)]
                public string NodePerformance { get; set; }

                [NameInMap("OptimizedWritesInfo")]
                [Validation(Required=false)]
                public string OptimizedWritesInfo { get; set; }

                [NameInMap("PGBouncerEnabled")]
                [Validation(Required=false)]
                public string PGBouncerEnabled { get; set; }

                [NameInMap("PayType")]
                [Validation(Required=false)]
                public string PayType { get; set; }

                [NameInMap("Port")]
                [Validation(Required=false)]
                public string Port { get; set; }

                [NameInMap("ProxyType")]
                [Validation(Required=false)]
                public int? ProxyType { get; set; }

                [NameInMap("ReadOnlyDBInstanceIds")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeReadOnlyDBInstanceIds ReadOnlyDBInstanceIds { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeReadOnlyDBInstanceIds : TeaModel {
                    [NameInMap("ReadOnlyDBInstanceId")]
                    [Validation(Required=false)]
                    public List<DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeReadOnlyDBInstanceIdsReadOnlyDBInstanceId> ReadOnlyDBInstanceId { get; set; }
                    public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeReadOnlyDBInstanceIdsReadOnlyDBInstanceId : TeaModel {
                        [NameInMap("DBInstanceId")]
                        [Validation(Required=false)]
                        public string DBInstanceId { get; set; }

                    }

                }

                [NameInMap("ReadOnlyStatus")]
                [Validation(Required=false)]
                public string ReadOnlyStatus { get; set; }

                [NameInMap("ReadonlyInstanceSQLDelayedTime")]
                [Validation(Required=false)]
                public string ReadonlyInstanceSQLDelayedTime { get; set; }

                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                [NameInMap("ResourceGroupId")]
                [Validation(Required=false)]
                public string ResourceGroupId { get; set; }

                [NameInMap("SecurityIPList")]
                [Validation(Required=false)]
                public string SecurityIPList { get; set; }

                [NameInMap("SecurityIPMode")]
                [Validation(Required=false)]
                public string SecurityIPMode { get; set; }

                [NameInMap("ServerlessConfig")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeServerlessConfig ServerlessConfig { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeServerlessConfig : TeaModel {
                    [NameInMap("AutoPause")]
                    [Validation(Required=false)]
                    public bool? AutoPause { get; set; }

                    [NameInMap("ScaleMax")]
                    [Validation(Required=false)]
                    public double? ScaleMax { get; set; }

                    [NameInMap("ScaleMin")]
                    [Validation(Required=false)]
                    public double? ScaleMin { get; set; }

                    [NameInMap("SwitchForce")]
                    [Validation(Required=false)]
                    public bool? SwitchForce { get; set; }

                }

                [NameInMap("SlaveZones")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeSlaveZones SlaveZones { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeSlaveZones : TeaModel {
                    [NameInMap("SlaveZone")]
                    [Validation(Required=false)]
                    public List<DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeSlaveZonesSlaveZone> SlaveZone { get; set; }
                    public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeSlaveZonesSlaveZone : TeaModel {
                        [NameInMap("ZoneId")]
                        [Validation(Required=false)]
                        public string ZoneId { get; set; }

                    }

                }

                [NameInMap("SuperPermissionMode")]
                [Validation(Required=false)]
                public string SuperPermissionMode { get; set; }

                [NameInMap("SupportCompression")]
                [Validation(Required=false)]
                public bool? SupportCompression { get; set; }

                [NameInMap("TempDBInstanceId")]
                [Validation(Required=false)]
                public string TempDBInstanceId { get; set; }

                [NameInMap("TempUpgradeTimeEnd")]
                [Validation(Required=false)]
                public string TempUpgradeTimeEnd { get; set; }

                [NameInMap("TempUpgradeTimeStart")]
                [Validation(Required=false)]
                public string TempUpgradeTimeStart { get; set; }

                [NameInMap("TimeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

                [NameInMap("Tips")]
                [Validation(Required=false)]
                public string Tips { get; set; }

                [NameInMap("TipsLevel")]
                [Validation(Required=false)]
                public int? TipsLevel { get; set; }

                [NameInMap("VSwitchId")]
                [Validation(Required=false)]
                public string VSwitchId { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>ON</para>
                /// </summary>
                [NameInMap("VectorSupportStatus")]
                [Validation(Required=false)]
                public string VectorSupportStatus { get; set; }

                [NameInMap("VpcCloudInstanceId")]
                [Validation(Required=false)]
                public string VpcCloudInstanceId { get; set; }

                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                [NameInMap("WarmStandbyInfo")]
                [Validation(Required=false)]
                public DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeWarmStandbyInfo WarmStandbyInfo { get; set; }
                public class DescribeDBInstanceAttributeResponseBodyItemsDBInstanceAttributeWarmStandbyInfo : TeaModel {
                    [NameInMap("InsName")]
                    [Validation(Required=false)]
                    public string InsName { get; set; }

                    [NameInMap("Region")]
                    [Validation(Required=false)]
                    public string Region { get; set; }

                    [NameInMap("UnitCode")]
                    [Validation(Required=false)]
                    public string UnitCode { get; set; }

                }

                [NameInMap("ZoneId")]
                [Validation(Required=false)]
                public string ZoneId { get; set; }

                [NameInMap("kindCode")]
                [Validation(Required=false)]
                public string KindCode { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1AD222E9-E606-4A42-BF6D-8A4442913CEF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
