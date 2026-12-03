// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Smc20190601.Models
{
    public class ModifyReplicationJobAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The Docker namespace. For more information about Docker container images, see <a href="https://help.aliyun.com/document_detail/60744.html">Container Registry</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testNamespace</para>
        /// </summary>
        [NameInMap("ContainerNamespace")]
        [Validation(Required=false)]
        public string ContainerNamespace { get; set; }

        /// <summary>
        /// <para>The Docker image repository. For more information about Docker container images, see <a href="https://help.aliyun.com/document_detail/60744.html">Container Registry</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testRepository</para>
        /// </summary>
        [NameInMap("ContainerRepository")]
        [Validation(Required=false)]
        public string ContainerRepository { get; set; }

        /// <summary>
        /// <para>The Docker image tag. For more information about Docker container images, see <a href="https://help.aliyun.com/document_detail/60744.html">Container Registry</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CentOS:v1</para>
        /// </summary>
        [NameInMap("ContainerTag")]
        [Validation(Required=false)]
        public string ContainerTag { get; set; }

        /// <summary>
        /// <para>The list of data cloud disks.</para>
        /// </summary>
        [NameInMap("DataDisk")]
        [Validation(Required=false)]
        public List<ModifyReplicationJobAttributeRequestDataDisk> DataDisk { get; set; }
        public class ModifyReplicationJobAttributeRequestDataDisk : TeaModel {
            /// <summary>
            /// <para>The index of the data cloud disk on the target ECS instance. Valid values: 1 to 16.</para>
            /// <para>The initial value is 1.</para>
            /// <remarks>
            /// <para>You can only create target data cloud disks for data cloud disks that exist on the source server.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Index")]
            [Validation(Required=false)]
            public int? Index { get; set; }

            /// <summary>
            /// <para>The partition list.</para>
            /// </summary>
            [NameInMap("Part")]
            [Validation(Required=false)]
            public List<ModifyReplicationJobAttributeRequestDataDiskPart> Part { get; set; }
            public class ModifyReplicationJobAttributeRequestDataDiskPart : TeaModel {
                /// <summary>
                /// <para>Specifies whether to enable block replication for partition N on target data cloud disk N. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true</description></item>
                /// <item><description>false</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Block")]
                [Validation(Required=false)]
                public bool? Block { get; set; }

                /// <summary>
                /// <para>The device identifier of partition N on target data cloud disk N.</para>
                /// <remarks>
                /// <para>For the actual value of N, refer to the partition device identifier of the migration source.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>0_1</para>
                /// </summary>
                [NameInMap("Device")]
                [Validation(Required=false)]
                public string Device { get; set; }

                /// <summary>
                /// <para>The size of partition N on target data cloud disk N. Unit: bytes. Default value: the size of the corresponding partition on the source data cloud disk.</para>
                /// <remarks>
                /// <para>The size of a partition cannot exceed the size of the data cloud disk, and the total size of all partitions on the same data cloud disk cannot exceed the size of the data cloud disk.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>254803968</para>
                /// </summary>
                [NameInMap("SizeBytes")]
                [Validation(Required=false)]
                public long? SizeBytes { get; set; }

            }

            /// <summary>
            /// <para>The size of the data cloud disk on the target ECS instance. Unit: GiB. Valid values: 20 to 32768.</para>
            /// <remarks>
            /// <para>The value of this parameter must be greater than the actual used space of the data cloud disk on the source server. For example, if the source data cloud disk is 500 GiB in size and 100 GiB is actually used, the value of this parameter must be greater than 100 GiB.</para>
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
        /// <para>The description of the migration task. The description must be 2 to 128 characters in length and start with a letter or a Chinese character. It cannot start with <c>http://</c> or <c>https://</c>. It can contain digits, colons (:), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>This_is_my_migration_task</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The interval at which the incremental migration task runs. Unit: hours. Valid values: 1 to 168.</para>
        /// <para>This parameter is required when the <c>RunOnce</c> parameter is set to false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Frequency")]
        [Validation(Required=false)]
        public int? Frequency { get; set; }

        /// <summary>
        /// <para>The name of the destination image delivered by the migration task. The name of the destination image must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The image name must be unique within the same Alibaba Cloud region.</description></item>
        /// <item><description>It must be 2 to 128 characters in length, must start with a letter or a Chinese character, and cannot start with <c>http://</c> or <c>https://</c>. It can contain digits, half-width colons (:), underscores (_), and hyphens (-).</description></item>
        /// </list>
        /// <remarks>
        /// <para>If an image with the same name already exists in the current region when the migration task is running, the system automatically appends the migration task ID (JobId) to the image name as a suffix, such as ImageName-JobId.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testAliCloudImageName</para>
        /// </summary>
        [NameInMap("ImageName")]
        [Validation(Required=false)]
        public string ImageName { get; set; }

        /// <summary>
        /// <para>The target instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp1f1dvfto1sigz5****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The name of the RAM role for the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SMCAdmin</para>
        /// </summary>
        [NameInMap("InstanceRamRole")]
        [Validation(Required=false)]
        public string InstanceRamRole { get; set; }

        /// <summary>
        /// <para>The instance type of the intermediate instance.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/25620.html">DescribeInstanceTypes</a> operation to query the instance types provided by Elastic Compute Service (ECS) servers.</para>
        /// <list type="bullet">
        /// <item><description>If you specify this parameter, the system uses this instance type to create the intermediate instance. If the inventory of this instance type is insufficient, the migration task fails to be created.</description></item>
        /// <item><description>If you do not specify this parameter, the system by default selects an instance type in a specific order to create the intermediate instance. For more information, see <a href="https://help.aliyun.com/document_detail/121707.html">SMC FAQ: What are the instance types of intermediate instances?</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.c5.large</para>
        /// </summary>
        [NameInMap("InstanceType")]
        [Validation(Required=false)]
        public string InstanceType { get; set; }

        /// <summary>
        /// <para>The ID of the migration task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>j-bp19vlwm0tyigbmj****</para>
        /// </summary>
        [NameInMap("JobId")]
        [Validation(Required=false)]
        public string JobId { get; set; }

        /// <summary>
        /// <para>The LaunchParameters parameter takes effect only when TargetType is set to NewInstance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{     &quot;regionId&quot;: &quot;cn-hangzhou&quot;,     &quot;zoneId&quot;: &quot;cn-hangzhou-i&quot;,     &quot;instanceType&quot;: &quot;ecs.c5.large&quot;,     &quot;diskCategory&quot;: &quot;cloud_essd&quot;,     &quot;diskPerformanceLevel&quot;: &quot;PL0&quot;,     &quot;diskEncrypted&quot;: true,     &quot;vpcId&quot;: &quot;vpc-xxx&quot;,     &quot;vSwitchId&quot;: &quot;vsw-xxx&quot;,     &quot;securityGroupId&quot;: &quot;sg-xxx&quot;,     &quot;internetMaxBandwidthOut&quot;: 10,     &quot;ipStrategy&quot;:&quot;auto&quot;,     &quot;autoStart&quot;: true }</para>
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
        /// <para>Latest</para>
        /// </summary>
        [NameInMap("LaunchTemplateVersion")]
        [Validation(Required=false)]
        public string LaunchTemplateVersion { get; set; }

        /// <summary>
        /// <para>The maximum number of images retained by default for the incremental migration task. Valid values: 1 to 10.</para>
        /// <para>This parameter is required when the <c>RunOnce</c> parameter is set to false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("MaxNumberOfImageToKeep")]
        [Validation(Required=false)]
        public int? MaxNumberOfImageToKeep { get; set; }

        /// <summary>
        /// <para>The name of the migration task. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description>The task name must be unique.</description></item>
        /// <item><description>The name must be 2 to 128 characters in length. It must start with a letter or a Chinese character and cannot start with <c>http://</c> or <c>https://</c>. It can contain digits, colons (:), underscores (_), and hyphens (-).</description></item>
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
        /// <item><description>0: Internet transmission mode. This mode requires that your source server can access the Internet. Migration data is transmitted over the Internet.</description></item>
        /// <item><description>2: Internal network transmission mode. If you select this mode, you must specify the VSwitchId parameter. The VpcId parameter is optional because the service can query it internally through an API operation.</description></item>
        /// </list>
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
        /// <para>The parameter information of the replication driver. The parameter information is a JSON-formatted key-value pair with fixed keys. Maximum length: 2,048 characters.</para>
        /// <para>A replication driver is a tool used to replicate data from the source server to the intermediate instance. Different replication drivers may support different parameters. The SMT replication driver currently supports the following parameters:</para>
        /// <list type="bullet">
        /// <item><description>bandwidth_limit: the bandwidth limit for transmission speed.</description></item>
        /// <item><description>compress_level: the compression ratio for transmission.</description></item>
        /// <item><description>checksum: specifies whether to enable checksum verification.</description></item>
        /// </list>
        /// <para>For the values of the replication driver, see the <c>SourceServers.ReplicationDriver</c> response parameter in <a href="https://help.aliyun.com/document_detail/2402126.html">DescribeSourceServers</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;bandwidth_limit&quot;:0,&quot;compress_level&quot;:1,&quot;checksum&quot;:true}</para>
        /// </summary>
        [NameInMap("ReplicationParameters")]
        [Validation(Required=false)]
        public string ReplicationParameters { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        /// <summary>
        /// <para>The scheduled start time of the migration task. SMC automatically starts the migration task at the specified time.</para>
        /// <para>The time must follow the ISO 8601 standard and use UTC. The format is YYYY-MM-DDThh:mm:ssZ. For example, 2018-01-01T12:00:00Z indicates 20:00:00 on January 1, 2018 (UTC+8).</para>
        /// <remarks>
        /// <para>If the start time is left empty, SMC does not automatically start the migration task. You must call the <a href="https://help.aliyun.com/document_detail/121823.html">StartReplicationJob</a> operation to start the task.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2019-06-04T13:35:00Z</para>
        /// </summary>
        [NameInMap("ScheduledStartTime")]
        [Validation(Required=false)]
        public string ScheduledStartTime { get; set; }

        /// <summary>
        /// <para>The partition list of the system cloud disk.</para>
        /// </summary>
        [NameInMap("SystemDiskPart")]
        [Validation(Required=false)]
        public List<ModifyReplicationJobAttributeRequestSystemDiskPart> SystemDiskPart { get; set; }
        public class ModifyReplicationJobAttributeRequestSystemDiskPart : TeaModel {
            /// <summary>
            /// <para>Specifies whether to enable block replication for partition N on the target system cloud disk. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true</description></item>
            /// <item><description>false</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Block")]
            [Validation(Required=false)]
            public bool? Block { get; set; }

            /// <summary>
            /// <para>The device identifier of partition N on the target system cloud disk.</para>
            /// <remarks>
            /// <para>For the actual value of N, refer to the partition device identifier of the migration source.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0_1</para>
            /// </summary>
            [NameInMap("Device")]
            [Validation(Required=false)]
            public string Device { get; set; }

            /// <summary>
            /// <para>The size of partition N on the target system cloud disk. Unit: bytes. Default value: the size of the corresponding partition on the source system cloud disk.</para>
            /// <remarks>
            /// <para>The size of a partition cannot exceed the size of the system cloud disk, and the total size of all partitions on the system cloud disk cannot exceed the size of the system cloud disk.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>254803968</para>
            /// </summary>
            [NameInMap("SizeBytes")]
            [Validation(Required=false)]
            public long? SizeBytes { get; set; }

        }

        /// <summary>
        /// <para>The size of the system cloud disk on the target ECS instance. Unit: GiB. Valid values: 20 to 500.</para>
        /// <remarks>
        /// <para>The value of this parameter must be greater than the actual used space of the system cloud disk on the source server. For example, if the source system cloud disk is 500 GiB in size and 100 GiB is actually used, the value of this parameter must be greater than 100 GiB.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("SystemDiskSize")]
        [Validation(Required=false)]
        public int? SystemDiskSize { get; set; }

        /// <summary>
        /// <para>The target type for migration delivery. This parameter can only be modified before the migration task is started. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Image: After the migration succeeds, Server Migration Center (SMC) generates an Alibaba Cloud image for your source server. You can use this image to create an ECS instance to complete the migration to Alibaba Cloud.</description></item>
        /// <item><description>ContainerImage: After the migration succeeds, SMC generates a container image for your source server. You can use this image in Container Registry.</description></item>
        /// <item><description>TargetInstance: After the migration succeeds, SMC migrates your migration source directly to the target instance. When you set this parameter to TargetInstance, you must also specify the <c>InstanceId</c> parameter.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The value of this parameter is not case-sensitive.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Windows and ARM-based operating systems do not support migration to container images.</description></item>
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
        /// <item><description>The expiration time can only be modified when the migration task is in the Ready, Running, Stopped, InError, or Waiting state.</description></item>
        /// <item><description>The expiration time must follow the ISO 8601 standard and use UTC. The format is <c>YYYY-MM-DDThh:mm:ssZ</c>. For example, 2018-01-01T12:00:00Z indicates 20:00:00 on January 1, 2018 (UTC+8).</description></item>
        /// <item><description>If the expiration time is left empty, the task is valid indefinitely.</description></item>
        /// <item><description>After the task expires, it is marked as expired and retained for 7 days. The system automatically cleans it up after 7 days.</description></item>
        /// </list>
        /// <para>Default value: 30 days after the migration task is created, which means the default validity period of the migration task is 30 days after creation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2019-06-04T13:35:00Z</para>
        /// </summary>
        [NameInMap("ValidTime")]
        [Validation(Required=false)]
        public string ValidTime { get; set; }

        /// <summary>
        /// <para>The ID of the VPC that is configured with Express Connect or a VPN gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1vwnn14rqpyiczj****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
