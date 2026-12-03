// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class CreateReplicationJobRequest : TeaModel {
        /// <summary>
        /// <para>Ensures the idempotence of the request. You can generate a parameter value of up to 64 ASCII characters from the client and assign the value to ClientToken to ensure the idempotence of retried requests. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">How to ensure idempotence</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-426655440000</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The namespace of Docker. For more information about Docker container images, see <a href="https://help.aliyun.com/document_detail/60744.html">Container Registry</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testNamespace</para>
        /// </summary>
        [NameInMap("ContainerNamespace")]
        [Validation(Required=false)]
        public string ContainerNamespace { get; set; }

        /// <summary>
        /// <para>The image repository of Docker. For more information about Docker container images, see <a href="https://help.aliyun.com/document_detail/60744.html">Container Registry</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testRepository</para>
        /// </summary>
        [NameInMap("ContainerRepository")]
        [Validation(Required=false)]
        public string ContainerRepository { get; set; }

        /// <summary>
        /// <para>The image tag of Docker. For more information about Docker container images, see <a href="https://help.aliyun.com/document_detail/60744.html">Container Registry</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CentOS:v1</para>
        /// </summary>
        [NameInMap("ContainerTag")]
        [Validation(Required=false)]
        public string ContainerTag { get; set; }

        /// <summary>
        /// <para>The list of data cloud disk information.</para>
        /// </summary>
        [NameInMap("DataDisk")]
        [Validation(Required=false)]
        public List<CreateReplicationJobRequestDataDisk> DataDisk { get; set; }
        public class CreateReplicationJobRequestDataDisk : TeaModel {
            /// <summary>
            /// <para>The sequence number of the data cloud disk of the target ECS server. The initial value is 1. Valid values: 1 to 16.</para>
            /// <remarks>
            /// <para>You can only create target data cloud disks for the data cloud disks that exist on the migration source.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Index")]
            [Validation(Required=false)]
            public int? Index { get; set; }

            /// <summary>
            /// <para>The list of partitions.</para>
            /// </summary>
            [NameInMap("Part")]
            [Validation(Required=false)]
            public List<CreateReplicationJobRequestDataDiskPart> Part { get; set; }
            public class CreateReplicationJobRequestDataDiskPart : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable block replication for partition N on data cloud disk N. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true</description></item>
                /// <item><description>false</description></item>
                /// </list>
                /// <para>Default value: true.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Block")]
                [Validation(Required=false)]
                public bool? Block { get; set; }

                /// <summary>
                /// <para>The device identifier of partition N on destination data cloud disk N. For the actual value of N, refer to the partition device identifier of the migration source.</para>
                /// <remarks>
                /// <para>When DataDisk.N.Part.N.SizeBytes is not empty, this parameter cannot be empty.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>0_1</para>
                /// </summary>
                [NameInMap("Device")]
                [Validation(Required=false)]
                public string Device { get; set; }

                /// <summary>
                /// <para>The size of partition N on destination data cloud disk N. Unit: bytes. Default value: the size of the source data cloud disk partition.</para>
                /// <remarks>
                /// <list type="bullet">
                /// <item><description>The size of a partition cannot exceed the size of the data cloud disk, and the sum of the sizes of all partitions on the same data cloud disk cannot exceed the size of the data cloud disk.</description></item>
                /// </list>
                /// </remarks>
                /// <list type="bullet">
                /// <item><description>When DataDisk.N.Part.N.Device is not empty, this parameter cannot be empty.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>254803968</para>
                /// </summary>
                [NameInMap("SizeBytes")]
                [Validation(Required=false)]
                public long? SizeBytes { get; set; }

            }

            /// <summary>
            /// <para>The size of the data cloud disk of the target ECS server. Unit: GiB. Valid values: 20 to 32768.</para>
            /// <remarks>
            /// <para>The value of this parameter must be greater than the actual used space of the data cloud disk on the migration source. For example, if the size of the source data cloud disk is 500 GiB and the actual used space is 100 GiB, the value of this parameter must be greater than 100 GiB.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Size")]
            [Validation(Required=false)]
            public int? Size { get; set; }

        }

        /// <summary>
        /// <para>The description of the migration task.</para>
        /// <para>The description must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It cannot start with <c>http://</c> or <c>https://</c>. It can contain digits, colons (:), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>This_is_a_migration_task</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The disk information.</para>
        /// </summary>
        [NameInMap("Disks")]
        [Validation(Required=false)]
        public CreateReplicationJobRequestDisks Disks { get; set; }
        public class CreateReplicationJobRequestDisks : TeaModel {
            /// <summary>
            /// <para>The partition information of the data cloud disk.</para>
            /// </summary>
            [NameInMap("Data")]
            [Validation(Required=false)]
            public List<CreateReplicationJobRequestDisksData> Data { get; set; }
            public class CreateReplicationJobRequestDisksData : TeaModel {
                /// <summary>
                /// <para>The ID of the data cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d-2ze8hyowhdgd6ou2m5z6</para>
                /// </summary>
                [NameInMap("DiskId")]
                [Validation(Required=false)]
                public string DiskId { get; set; }

                /// <summary>
                /// <para>Specifies whether to use LVM for the data cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>true: uses LVM.</para>
                /// </description></item>
                /// <item><description><para>false: does not use LVM.</para>
                /// </description></item>
                /// </list>
                /// </summary>
                [NameInMap("LVM")]
                [Validation(Required=false)]
                public bool? LVM { get; set; }

                /// <summary>
                /// <para>The partition information of the data cloud disk.</para>
                /// </summary>
                [NameInMap("Part")]
                [Validation(Required=false)]
                public List<CreateReplicationJobRequestDisksDataPart> Part { get; set; }
                public class CreateReplicationJobRequestDisksDataPart : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable block replication for the data cloud disk partition. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>true: enables block replication for the data cloud disk partition.</description></item>
                    /// <item><description>false: disables block replication for the data cloud disk partition.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Block")]
                    [Validation(Required=false)]
                    public bool? Block { get; set; }

                    /// <summary>
                    /// <para>The path of the data cloud disk partition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/home/date</para>
                    /// </summary>
                    [NameInMap("Path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The size of the data cloud disk partition. Unit: bytes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>21474836480</para>
                    /// </summary>
                    [NameInMap("SizeBytes")]
                    [Validation(Required=false)]
                    public long? SizeBytes { get; set; }

                }

                /// <summary>
                /// <para>The size of the data cloud disk on the migration source. Unit: GiB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public int? Size { get; set; }

            }

            /// <summary>
            /// <para>The system cloud disk information.</para>
            /// </summary>
            [NameInMap("System")]
            [Validation(Required=false)]
            public CreateReplicationJobRequestDisksSystem System { get; set; }
            public class CreateReplicationJobRequestDisksSystem : TeaModel {
                /// <summary>
                /// <para>Specifies whether to use Logical Volume Manager (LVM). Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>true: uses LVM.</para>
                /// </description></item>
                /// <item><description><para>false: does not use LVM.</para>
                /// </description></item>
                /// </list>
                /// <para>LVM is not supported in the following scenarios:</para>
                /// <list type="bullet">
                /// <item><description>The migration source runs a Windows operating system.</description></item>
                /// <item><description>The system cloud disk does not have a boot partition.</description></item>
                /// </list>
                /// <para>If LVM is enabled, this feature does not take effect in the following scenarios:</para>
                /// <list type="bullet">
                /// <item><description><para>The migration source does not support lvm2 or the lvm2 package is not installed.</para>
                /// </description></item>
                /// <item><description><para>The migration source runs a Debian operating system with a kernel version of 3.x or earlier, and a disk mounted with the XFS file system.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("LVM")]
                [Validation(Required=false)]
                public bool? LVM { get; set; }

                /// <summary>
                /// <para>The partition information of the system cloud disk.</para>
                /// </summary>
                [NameInMap("Part")]
                [Validation(Required=false)]
                public List<CreateReplicationJobRequestDisksSystemPart> Part { get; set; }
                public class CreateReplicationJobRequestDisksSystemPart : TeaModel {
                    /// <summary>
                    /// <para>Specifies whether to enable block replication for the system cloud disk partition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("Block")]
                    [Validation(Required=false)]
                    public bool? Block { get; set; }

                    /// <summary>
                    /// <para>The path of the system cloud disk partition.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>/boot</para>
                    /// </summary>
                    [NameInMap("Path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The size of the system cloud disk partition. Unit: bytes.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>254803968</para>
                    /// </summary>
                    [NameInMap("SizeBytes")]
                    [Validation(Required=false)]
                    public long? SizeBytes { get; set; }

                }

                /// <summary>
                /// <para>The size of the system cloud disk on the migration source. Unit: GiB. Valid values: 20 to 32768.</para>
                /// <remarks>
                /// <para>The value of this parameter must be greater than the actual used space of the system cloud disk on the source server. For example, if the size of the source system cloud disk is 500 GiB and the actual used space is 100 GiB, the value of this parameter must be greater than 100 GiB.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public int? Size { get; set; }

            }

        }

        /// <summary>
        /// <para>The time interval at which the incremental migration task runs. Unit: hours. Valid values: 1 to 168.</para>
        /// <para>This parameter is required when the RunOnce parameter is set to false.</para>
        /// <para>Default value: none.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("Frequency")]
        [Validation(Required=false)]
        public int? Frequency { get; set; }

        /// <summary>
        /// <para>The name of the destination Alibaba Cloud image delivered by the migration task. The name of the destination image must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The image name must be unique within the same Alibaba Cloud region.</description></item>
        /// <item><description>The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It cannot start with <c>http://</c> or <c>https://</c>. It can contain digits, colons (:), underscores (_), and hyphens (-).</description></item>
        /// </list>
        /// <remarks>
        /// <para>During the execution of the migration task, if an image with the same name already exists in the current region, the system automatically appends the migration task ID (JobId) to the image name as a suffix. Example: ImageName_j-2zexxxxxxxxxxxxx.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testAliCloudImageName</para>
        /// </summary>
        [NameInMap("ImageName")]
        [Validation(Required=false)]
        public string ImageName { get; set; }

        /// <summary>
        /// <para>The ID of the target instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp1f1dvfto1sigz5****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The name of the instance RAM role.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMCAdmin</para>
        /// </summary>
        [NameInMap("InstanceRamRole")]
        [Validation(Required=false)]
        public string InstanceRamRole { get; set; }

        /// <summary>
        /// <para>The instance type of the intermediate instance.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/25620.html">DescribeInstanceTypes</a> operation to query the instance types provided by ECS servers.</para>
        /// <list type="bullet">
        /// <item><description>If you specify this parameter, the system uses this instance type to create the intermediate instance. If the inventory of this instance type is insufficient, the creation of the migration task fails.</description></item>
        /// <item><description>If you do not specify this parameter, the system selects an instance type in a specific order to create the intermediate instance by default. For more information, see <a href="https://help.aliyun.com/document_detail/121707.html">What are the instance types of intermediate instances?</a> in the SMC FAQ.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.c6.large</para>
        /// </summary>
        [NameInMap("InstanceType")]
        [Validation(Required=false)]
        public string InstanceType { get; set; }

        /// <summary>
        /// <para>The type of the migration task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: server migration.</description></item>
        /// <item><description>1: operating system migration.</description></item>
        /// <item><description>2: cross-zone migration.</description></item>
        /// <item><description>3: VMware agentless migration.</description></item>
        /// <item><description>8: scale-in migration.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public int? JobType { get; set; }

        /// <summary>
        /// <para>The launch parameters. This parameter is required when TargetType is set to NewInstance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample parameter configuration: {     &quot;regionId&quot;: &quot;cn-hangzhou&quot;,     &quot;zoneId&quot;: &quot;cn-hangzhou-i&quot;,     &quot;instanceType&quot;: &quot;ecs.c5.large&quot;,     &quot;diskCategory&quot;: &quot;cloud_essd&quot;,     &quot;diskPerformanceLevel&quot;: &quot;PL0&quot;,     &quot;diskEncrypted&quot;: true,     &quot;vpcId&quot;: &quot;vpc-xxx&quot;,     &quot;vSwitchId&quot;: &quot;vsw-xxx&quot;,     &quot;securityGroupId&quot;: &quot;sg-xxx&quot;,     &quot;internetMaxBandwidthOut&quot;: 10,     &quot;ipStrategy&quot;:&quot;auto&quot;,     &quot;autoStart&quot;: true }</para>
        /// </summary>
        [NameInMap("LaunchParameters")]
        [Validation(Required=false)]
        public string LaunchParameters { get; set; }

        /// <summary>
        /// <para>The ID of the instance launch template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lt-bp16jovvln1cgaaq****</para>
        /// </summary>
        [NameInMap("LaunchTemplateId")]
        [Validation(Required=false)]
        public string LaunchTemplateId { get; set; }

        /// <summary>
        /// <para>The version of the instance launch template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("LaunchTemplateVersion")]
        [Validation(Required=false)]
        public string LaunchTemplateVersion { get; set; }

        /// <summary>
        /// <para>The license type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Empty value: no license.</description></item>
        /// <item><description>BYOL: Bring Your Own License.</description></item>
        /// </list>
        /// <para>For more information, see <a href="https://help.aliyun.com/document_detail/121707.html">SMC FAQ</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BYOL</para>
        /// </summary>
        [NameInMap("LicenseType")]
        [Validation(Required=false)]
        public string LicenseType { get; set; }

        /// <summary>
        /// <para>The maximum number of images retained by default for the incremental migration task. Valid values: 1 to 10.</para>
        /// <para>This parameter is required when the RunOnce parameter is set to false.</para>
        /// <para>Default value: none.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxNumberOfImageToKeep")]
        [Validation(Required=false)]
        public int? MaxNumberOfImageToKeep { get; set; }

        /// <summary>
        /// <para>The name of the migration task. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The task name must be unique.</description></item>
        /// <item><description>The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It cannot start with <c>http://</c> or <c>https://</c>. It can contain digits, colons (:), underscores (_), and hyphens (-).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>testMigrationTaskName</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The network mode for data transmission. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Internet transmission mode. In this mode, your source server must be able to access the Internet, and the migration data is transmitted over the Internet.</description></item>
        /// <item><description>2: Internal network transmission mode. If you select this mode, you must set the VSwitchId parameter. The VpcId parameter is optional because the service can query it internally through an API operation.</description></item>
        /// </list>
        /// <para>Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("NetMode")]
        [Validation(Required=false)]
        public int? NetMode { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the destination Alibaba Cloud region to which the migration source is migrated.</para>
        /// <para>For example, if you want to migrate the source server to Hangzhou, the corresponding Alibaba Cloud region ID is <c>cn-hangzhou</c>. You can call the <a href="https://help.aliyun.com/document_detail/25609.html">DescribeRegions</a> operation to query the latest list of Alibaba Cloud regions.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The parameter information of the replication driver. The parameter information is in the JSON format and consists of fixed key-value pairs. Maximum length: 2,048 characters.</para>
        /// <para>A replication driver is a tool used to replicate data from the source server to the intermediate instance. Different replication drivers may support different parameters. The SMT replication driver currently supports the following parameters:</para>
        /// <list type="bullet">
        /// <item><description>bandwidth_limit: the bandwidth limit for the transmission speed.</description></item>
        /// <item><description>compress_level: the compression ratio for the transmission.</description></item>
        /// <item><description>checksum: specifies whether to enable checksum verification.</description></item>
        /// </list>
        /// <para>For the valid values of the replication driver, see the SourceServers.ReplicationDriver response parameter in <a href="https://help.aliyun.com/document_detail/121818.html">DescribeSourceServers</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;bandwidth_limit&quot;:0,&quot;compress_level&quot;:1,&quot;checksum&quot;:true}</para>
        /// </summary>
        [NameInMap("ReplicationParameters")]
        [Validation(Required=false)]
        public string ReplicationParameters { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmw3ty5y7****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        /// <summary>
        /// <para>Specifies whether to create a one-time migration task or an incremental migration task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: one-time migration task. After the task is created, it is executed only once. This is the default value.</para>
        /// </description></item>
        /// <item><description><para>false: incremental migration task. After the task is created, it is automatically executed on a periodic basis based on the value of the Frequency parameter. You can use an incremental migration task to synchronize incremental data from the source server to Alibaba Cloud without interrupting your business, and generate a full data image of the source server at the time the task runs.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>You can specify this parameter only when you create a migration task. After the parameter is specified, it cannot be changed.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RunOnce")]
        [Validation(Required=false)]
        public bool? RunOnce { get; set; }

        /// <summary>
        /// <para>The execution time of the migration task. The value of this parameter must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The time must follow the ISO 8601 standard and use the UTC+0 time zone. The format is YYYY-MM-DDThh:mm:ssZ. For example, 2018-01-01T12:00:00Z specifies 20:00:00 on January 1, 2018 (UTC+8).</description></item>
        /// <item><description>The time must be later than the current time and within 30 days.</description></item>
        /// </list>
        /// <remarks>
        /// <para>If this parameter is left empty, SMC does not start the migration task. You must call the <a href="https://help.aliyun.com/document_detail/121823.html">StartReplicationJob</a> operation to start the task.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2019-06-04T13:35:00Z</para>
        /// </summary>
        [NameInMap("ScheduledStartTime")]
        [Validation(Required=false)]
        public string ScheduledStartTime { get; set; }

        /// <summary>
        /// <para>The ID of the migration source.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-bp1e2fsl57knvuug****</para>
        /// </summary>
        [NameInMap("SourceId")]
        [Validation(Required=false)]
        public string SourceId { get; set; }

        /// <summary>
        /// <para>The partition information of the system cloud disk.</para>
        /// </summary>
        [NameInMap("SystemDiskPart")]
        [Validation(Required=false)]
        public List<CreateReplicationJobRequestSystemDiskPart> SystemDiskPart { get; set; }
        public class CreateReplicationJobRequestSystemDiskPart : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable block replication for system cloud disk partition N. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true</description></item>
            /// <item><description>false</description></item>
            /// </list>
            /// <para>Default value: true.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Block")]
            [Validation(Required=false)]
            public bool? Block { get; set; }

            /// <summary>
            /// <para>The device identifier of destination system cloud disk partition N. For the actual value of N, refer to the partition device identifier of the migration source.</para>
            /// <remarks>
            /// <para>When SystemDiskPart.N.SizeBytes is not empty, this parameter cannot be empty.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0_1</para>
            /// </summary>
            [NameInMap("Device")]
            [Validation(Required=false)]
            public string Device { get; set; }

            /// <summary>
            /// <para>The size of system cloud disk partition N. Unit: bytes. Default value: the size of the source system cloud disk partition.</para>
            /// <remarks>
            /// <list type="bullet">
            /// <item><description>The size of a partition cannot exceed the size of the system cloud disk, and the sum of the sizes of all partitions on the system cloud disk cannot exceed the size of the system cloud disk.</description></item>
            /// </list>
            /// </remarks>
            /// <list type="bullet">
            /// <item><description>When SystemDiskPart.N.Device is not empty, this parameter cannot be empty.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>254803968</para>
            /// </summary>
            [NameInMap("SizeBytes")]
            [Validation(Required=false)]
            public long? SizeBytes { get; set; }

        }

        /// <summary>
        /// <para>The size of the system cloud disk of the target ECS server. Unit: GiB. Valid values: 20 to 2048.</para>
        /// <remarks>
        /// <para>The value of this parameter must be greater than the actual used space of the system cloud disk on the migration source. For example, if the size of the source system cloud disk is 500 GiB and the actual used space is 100 GiB, the value of this parameter must be greater than 100 GiB.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("SystemDiskSize")]
        [Validation(Required=false)]
        public int? SystemDiskSize { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateReplicationJobRequestTag> Tag { get; set; }
        public class CreateReplicationJobRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the migration task. Valid values of N: 1 to 20.</para>
            /// <para>Once specified, this value cannot be an empty string. It can be up to 128 characters in length and cannot start with <c>aliyun</c>, <c>acs:</c>, <c>http://</c>, or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestKey</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the migration task. Valid values of N: 1 to 20.</para>
            /// <para>Once specified, this value can be an empty string. It can be up to 128 characters in length and cannot start with <c>aliyun</c>, <c>acs:</c>, <c>http://</c>, or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TestValue</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The type of the migration target delivered by the migration task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Image: After the migration succeeds, Server Migration Center (SMC) generates an Alibaba Cloud image for your migration source.</description></item>
        /// <item><description>ContainerImage: After the migration succeeds, SMC generates a Docker container image for your migration source.</description></item>
        /// <item><description>TargetInstance: After the migration succeeds, SMC migrates your migration source directly to the target instance. When you specify the value for this parameter, you must also specify the InstanceId parameter.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Image</para>
        /// </summary>
        [NameInMap("TargetType")]
        [Validation(Required=false)]
        public string TargetType { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch in the specified VPC.</para>
        /// <para>This parameter is required when you migrate data over a VPC internal network.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1ddbrxdlrcbim46****</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The expiration time of the migration task. Valid values: 7 days to 90 days after the migration task is created.</para>
        /// <list type="bullet">
        /// <item><description>The expiration time must follow the ISO 8601 standard and use the UTC+0 time zone. The format is YYYY-MM-DDThh:mm:ssZ. For example, 2018-01-01T12:00:00Z specifies 20:00:00 on January 1, 2018 (UTC+8).</description></item>
        /// <item><description>If the expiration time is left empty, the task is valid indefinitely.</description></item>
        /// <item><description>After a task expires, it is marked as Expired and retained for 7 days. The system automatically cleans up the task after 7 days.</description></item>
        /// </list>
        /// <para>Default value: 30 days after the migration task is created. This indicates that the default validity period of the migration task is 30 days after creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-06-04T13:35:00Z</para>
        /// </summary>
        [NameInMap("ValidTime")]
        [Validation(Required=false)]
        public string ValidTime { get; set; }

        /// <summary>
        /// <para>The ID of the virtual private cloud (VPC) that is configured with Express Connect or a VPN gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1vwnn14rqpyiczj****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
