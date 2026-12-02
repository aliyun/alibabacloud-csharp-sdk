// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class DescribeNodeGroupsResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{     &quot;PolicyType&quot;: &quot;AccountLevelIdentityBasedPolicy&quot;,     &quot;AuthPrincipalOwnerId&quot;: &quot;xxx&quot;,     &quot;EncodedDiagnosticMessage&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalType&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalDisplayName&quot;: &quot;xxx&quot;,     &quot;NoPermissionType&quot;: &quot;ImplicitDeny&quot;,     &quot;AuthAction&quot;: &quot;sr:xxx&quot;   }</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeNodeGroupsResponseBodyData> Data { get; set; }
        public class DescribeNodeGroupsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The account status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>NORMAL: The account is in a normal state.</description></item>
            /// <item><description>OVERDUE: The account has an overdue payment.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>OVERDUE</para>
            /// </summary>
            [NameInMap("AccountStatus")]
            [Validation(Required=false)]
            public string AccountStatus { get; set; }

            /// <summary>
            /// <para>The architecture of the compute group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>onEci: Deployed based on Elastic Container Instance (ECI).</description></item>
            /// <item><description>onECS: Deployed based on Elastic Compute Service (ECS).</description></item>
            /// <item><description>onBareMetal: Deployed based on a bare metal resource pool.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>onEci</para>
            /// </summary>
            [NameInMap("Architecture")]
            [Validation(Required=false)]
            public string Architecture { get; set; }

            /// <summary>
            /// <para>The time when the compute group was created. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1742179008000</para>
            /// </summary>
            [NameInMap("BeginTime")]
            [Validation(Required=false)]
            public long? BeginTime { get; set; }

            /// <summary>
            /// <para>The ID of the instance associated with the bill. For the default compute groups (the FE compute group and the default BE compute group), the value is the instance ID. Otherwise, the value is the compute group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-96f3bc7f04b2****</para>
            /// </summary>
            [NameInMap("BillingInstanceId")]
            [Validation(Required=false)]
            public string BillingInstanceId { get; set; }

            /// <summary>
            /// <para>The commodity code.</para>
            /// 
            /// <b>Example:</b>
            /// <para>emapreduce_starrockspost_public_cn</para>
            /// </summary>
            [NameInMap("CommodityCode")]
            [Validation(Required=false)]
            public string CommodityCode { get; set; }

            /// <summary>
            /// <para>The compute group type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>FE</description></item>
            /// <item><description>BE</description></item>
            /// <item><description>CN</description></item>
            /// <item><description>OBSERVER</description></item>
            /// <item><description>AGENT</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FE</para>
            /// </summary>
            [NameInMap("ComponentType")]
            [Validation(Required=false)]
            public string ComponentType { get; set; }

            /// <summary>
            /// <para>The number of compute units (CUs). A CU is the basic metering unit of the service. One CU consists of one CPU core and 4 GiB of memory. When SpecType is set to memory-enhanced instance family, one CU consists of one CPU core and 8 GiB of memory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Cu")]
            [Validation(Required=false)]
            public int? Cu { get; set; }

            /// <summary>
            /// <para>Indicates whether the compute group is the default compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("DefaultGroup")]
            [Validation(Required=false)]
            public bool? DefaultGroup { get; set; }

            /// <summary>
            /// <para>The description of the compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ETL compute group</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The number of disks.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("DiskNumber")]
            [Validation(Required=false)]
            public int? DiskNumber { get; set; }

            /// <summary>
            /// <para>The number of elastic nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("ElasticNodeNumber")]
            [Validation(Required=false)]
            public int? ElasticNodeNumber { get; set; }

            /// <summary>
            /// <para>Indicates whether public network access is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("EnablePublicNetwork")]
            [Validation(Required=false)]
            public bool? EnablePublicNetwork { get; set; }

            /// <summary>
            /// <para>The endpoint of the compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>be-c-79b0bb9f58ef****-internal.starrocks.aliyuncs.com</para>
            /// </summary>
            [NameInMap("Endpoint")]
            [Validation(Required=false)]
            public string Endpoint { get; set; }

            /// <summary>
            /// <para>The time when the compute group expires. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1742179008000</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <para>The HTTP port of the compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8030</para>
            /// </summary>
            [NameInMap("HttpPort")]
            [Validation(Required=false)]
            public int? HttpPort { get; set; }

            /// <summary>
            /// <para>The instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>c-96f3bc7f04b2****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The local SSD instance type of the node group. This value is valid only when the compute group is deployed based on ECS instances and SpecType is set to localSSD or bigData.</para>
            /// 
            /// <b>Example:</b>
            /// <para>local_ssd_4_4xlarge</para>
            /// </summary>
            [NameInMap("LocalStorageInstanceType")]
            [Validation(Required=false)]
            public string LocalStorageInstanceType { get; set; }

            /// <summary>
            /// <para>The ratio of memory size to the number of CUs. The value is 8 when SpecType is set to memory-enhanced instance family, and 4 for other specification types.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("MemoryCpuRatio")]
            [Validation(Required=false)]
            public int? MemoryCpuRatio { get; set; }

            /// <summary>
            /// <para>The compute group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ng-5e2ba600fee3****</para>
            /// </summary>
            [NameInMap("NodeGroupId")]
            [Validation(Required=false)]
            public string NodeGroupId { get; set; }

            /// <summary>
            /// <para>The compute group name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ng_1</para>
            /// </summary>
            [NameInMap("NodeGroupName")]
            [Validation(Required=false)]
            public string NodeGroupName { get; set; }

            /// <summary>
            /// <para>The information about the nodes in the compute group.</para>
            /// </summary>
            [NameInMap("NodeInfo")]
            [Validation(Required=false)]
            public List<DescribeNodeGroupsResponseBodyDataNodeInfo> NodeInfo { get; set; }
            public class DescribeNodeGroupsResponseBodyDataNodeInfo : TeaModel {
                /// <summary>
                /// <para>The node ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-e1733d44-0</para>
                /// </summary>
                [NameInMap("NodeId")]
                [Validation(Required=false)]
                public string NodeId { get; set; }

            }

            /// <summary>
            /// <para>The billing method. Valid values:</para>
            /// <ol>
            /// <item><description>prePaid: subscription.</description></item>
            /// <item><description>postPaid: pay-as-you-go.</description></item>
            /// </ol>
            /// 
            /// <b>Example:</b>
            /// <para>prePaid</para>
            /// </summary>
            [NameInMap("PayType")]
            [Validation(Required=false)]
            public string PayType { get; set; }

            /// <summary>
            /// <para>The public IP address. This parameter has a value only when EnablePublicNetwork is set to true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>fe-c-79b0bb9f58ef****.starrocks.aliyuncs.com</para>
            /// </summary>
            [NameInMap("PublicAddress")]
            [Validation(Required=false)]
            public string PublicAddress { get; set; }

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
            /// <para>The number of nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("ResidentNodeNumber")]
            [Validation(Required=false)]
            public int? ResidentNodeNumber { get; set; }

            /// <summary>
            /// <para>The running time of the compute group. Unit: seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10000</para>
            /// </summary>
            [NameInMap("RunningTime")]
            [Validation(Required=false)]
            public long? RunningTime { get; set; }

            /// <summary>
            /// <para>The specification type of the compute group. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>standard: Standard Edition.</description></item>
            /// <item><description>localSSD: Local SSD.</description></item>
            /// <item><description>bigData: Large-capacity storage.</description></item>
            /// <item><description>ramEnhanced: Memory-enhanced instance family.</description></item>
            /// <item><description>networkEnhanced: Network-enhanced.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>standard</para>
            /// </summary>
            [NameInMap("SpecType")]
            [Validation(Required=false)]
            public string SpecType { get; set; }

            /// <summary>
            /// <para>The compute group status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>UNPAID: Unpaid.</description></item>
            /// <item><description>PAID: Paid.</description></item>
            /// <item><description>CREATING_FAILED: Creation failed.</description></item>
            /// <item><description>CREATING: Creating.</description></item>
            /// <item><description>RUNNING: Running.</description></item>
            /// <item><description>MODIFYING_CONFIG: Modifying configurations.</description></item>
            /// <item><description>MODIFYING_TIMEZONE: Modifying the time zone.</description></item>
            /// <item><description>ELASTIC_SCALING_OUT: Elastically scaling out.</description></item>
            /// <item><description>ELASTIC_SCALING_IN: Elastically scaling in.</description></item>
            /// <item><description>SCALING_OUT: Scaling out.</description></item>
            /// <item><description>RESTARTING: Restarting.</description></item>
            /// <item><description>SCALING_IN: Scaling in.</description></item>
            /// <item><description>SCALING_UP: Scaling up.</description></item>
            /// <item><description>SCALING_DOWN: Scaling down.</description></item>
            /// <item><description>UPGRADING: Upgrading.</description></item>
            /// <item><description>ENABLE_PUBLIC_NETWORK: Enabling public network access.</description></item>
            /// <item><description>DISABLE_PUBLIC_NETWORK: Disabling public network access.</description></item>
            /// <item><description>SWITCH_AZ: Switching zones.</description></item>
            /// <item><description>DISABLE: Disabled.</description></item>
            /// <item><description>DELETING: Deleting.</description></item>
            /// <item><description>DELETED: Deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The performance level (PL) of the cloud disk. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>pl0: A single disk delivers up to 10,000 random read/write IOPS.</description></item>
            /// <item><description>pl1: A single disk delivers up to 50,000 random read/write IOPS.</description></item>
            /// <item><description>pl2: A single disk delivers up to 100,000 random read/write IOPS.</description></item>
            /// <item><description>pl3: A single disk delivers up to 1,000,000 random read/write IOPS.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>pl1</para>
            /// </summary>
            [NameInMap("StoragePerformanceLevel")]
            [Validation(Required=false)]
            public string StoragePerformanceLevel { get; set; }

            /// <summary>
            /// <para>The storage size. Unit: GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("StorageSize")]
            [Validation(Required=false)]
            public int? StorageSize { get; set; }

            /// <summary>
            /// <para>The list of tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<DescribeNodeGroupsResponseBodyDataTags> Tags { get; set; }
            public class DescribeNodeGroupsResponseBodyDataTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>k1</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>v1</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The target number of elastic nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("TargetElasticNodeNumber")]
            [Validation(Required=false)]
            public int? TargetElasticNodeNumber { get; set; }

            /// <summary>
            /// <para>The number of WAL disks per node in a dual-disk KV compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("WalDiskNumber")]
            [Validation(Required=false)]
            public int? WalDiskNumber { get; set; }

            /// <summary>
            /// <para>The ESSD performance level of the WAL disks in a dual-disk KV compute group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PL1</para>
            /// </summary>
            [NameInMap("WalStoragePerformanceLevel")]
            [Validation(Required=false)]
            public string WalStoragePerformanceLevel { get; set; }

            /// <summary>
            /// <para>The capacity of a single WAL disk in a dual-disk KV compute group. Unit: GiB.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("WalStorageSize")]
            [Validation(Required=false)]
            public int? WalStorageSize { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-i</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

            /// <summary>
            /// <para>The ID of the data storage volume bound to the current KV compute group. This parameter is returned when you query a specific KV compute group and the request includes the storage volume ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000-0000-0000-0000-000000000001</para>
            /// </summary>
            [NameInMap("dataStorageVolumeId")]
            [Validation(Required=false)]
            public string DataStorageVolumeId { get; set; }

            /// <summary>
            /// <para>Indicates whether the compute group is associated with a managed KV storage volume.</para>
            /// </summary>
            [NameInMap("managedKvStorage")]
            [Validation(Required=false)]
            public bool? ManagedKvStorage { get; set; }

            /// <summary>
            /// <para>The preferred zone and vSwitch for scaling out the compute group.</para>
            /// </summary>
            [NameInMap("preferredScaleOutZone")]
            [Validation(Required=false)]
            public DescribeNodeGroupsResponseBodyDataPreferredScaleOutZone PreferredScaleOutZone { get; set; }
            public class DescribeNodeGroupsResponseBodyDataPreferredScaleOutZone : TeaModel {
                /// <summary>
                /// <para>The vSwitch ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-example-k</para>
                /// </summary>
                [NameInMap("vswId")]
                [Validation(Required=false)]
                public string VswId { get; set; }

                /// <summary>
                /// <para>The zone ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou-k</para>
                /// </summary>
                [NameInMap("zoneId")]
                [Validation(Required=false)]
                public string ZoneId { get; set; }

            }

            /// <summary>
            /// <para>The list of zones and vSwitches available for scaling out the compute group.</para>
            /// </summary>
            [NameInMap("scaleOutZones")]
            [Validation(Required=false)]
            public List<DescribeNodeGroupsResponseBodyDataScaleOutZones> ScaleOutZones { get; set; }
            public class DescribeNodeGroupsResponseBodyDataScaleOutZones : TeaModel {
                /// <summary>
                /// <para>The vSwitch ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vsw-example-k</para>
                /// </summary>
                [NameInMap("vswId")]
                [Validation(Required=false)]
                public string VswId { get; set; }

                /// <summary>
                /// <para>The zone ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou-k</para>
                /// </summary>
                [NameInMap("zoneId")]
                [Validation(Required=false)]
                public string ZoneId { get; set; }

            }

            /// <summary>
            /// <para>The ID of the WAL storage volume bound to the current KV compute group. This parameter is returned when you query a specific KV compute group and the request includes the storage volume ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>00000000-0000-0000-0000-000000000002</para>
            /// </summary>
            [NameInMap("walStorageVolumeId")]
            [Validation(Required=false)]
            public string WalStorageVolumeId { get; set; }

            /// <summary>
            /// <para>The type of the compute group. Valid values: GENERAL, KV, OLAP_INTERNAL, OLAP_LAKE, MULTIMODAL_INTERNAL, and MULTIMODAL_LAKE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GENERAL</para>
            /// </summary>
            [NameInMap("warehouseType")]
            [Validation(Required=false)]
            public string WarehouseType { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParams</para>
        /// </summary>
        [NameInMap("ErrCode")]
        [Validation(Required=false)]
        public string ErrCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid params: [instance not exists].</para>
        /// </summary>
        [NameInMap("ErrMessage")]
        [Validation(Required=false)]
        public string ErrMessage { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F285E0EC-E928-5E0B-B2C3-7F3FE42F2BE5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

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
        /// <para>The total number of query results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
