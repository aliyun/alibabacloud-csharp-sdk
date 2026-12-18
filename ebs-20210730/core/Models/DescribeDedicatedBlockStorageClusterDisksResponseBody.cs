// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ebs20210730.Models
{
    public class DescribeDedicatedBlockStorageClusterDisksResponseBody : TeaModel {
        /// <summary>
        /// <para>The collection of cloud disk information.</para>
        /// </summary>
        [NameInMap("Disks")]
        [Validation(Required=false)]
        public DescribeDedicatedBlockStorageClusterDisksResponseBodyDisks Disks { get; set; }
        public class DescribeDedicatedBlockStorageClusterDisksResponseBodyDisks : TeaModel {
            /// <summary>
            /// <para>The collection of cloud disk information.</para>
            /// </summary>
            [NameInMap("Disk")]
            [Validation(Required=false)]
            public List<DescribeDedicatedBlockStorageClusterDisksResponseBodyDisksDisk> Disk { get; set; }
            public class DescribeDedicatedBlockStorageClusterDisksResponseBodyDisksDisk : TeaModel {
                /// <summary>
                /// <para>The time when the cloud disk was last attached. The time follows the <a href="https://help.aliyun.com/document_detail/25696.html">ISO 8601</a> standard in UTC+0. Format: yyyy-MM-ddThh:mmZ.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-06-07T06:08:56Z</para>
                /// </summary>
                [NameInMap("AttachedTime")]
                [Validation(Required=false)]
                public string AttachedTime { get; set; }

                /// <summary>
                /// <para>This parameter is in invitational preview and is not available.</para>
                /// 
                /// <b>Example:</b>
                /// <para>null</para>
                /// </summary>
                [NameInMap("BdfId")]
                [Validation(Required=false)]
                public string BdfId { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the burst feature. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: enabled</description></item>
                /// <item><description>false: disabled</description></item>
                /// </list>
                /// <para>This parameter is supported only when <c>DiskCategory</c> is set to <c>cloud_auto</c>. For more information, see <a href="https://help.aliyun.com/document_detail/368372.html">ESSD AutoPL cloud disks</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("BurstingEnabled")]
                [Validation(Required=false)]
                public bool? BurstingEnabled { get; set; }

                /// <summary>
                /// <para>The category of the cloud disk or local disk. A value of cloud_essd indicates an ESSD cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cloud_essd</para>
                /// </summary>
                [NameInMap("Category")]
                [Validation(Required=false)]
                public string Category { get; set; }

                /// <summary>
                /// <para>Specifies whether to delete automatic snapshots when the cloud disk is released. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: deletes the snapshots of the cloud disk</description></item>
                /// <item><description>false: retains the snapshots of the cloud disk</description></item>
                /// </list>
                /// <para>Snapshots created by calling the <a href="https://help.aliyun.com/document_detail/25524.html">CreateSnapshot</a> operation or in the console are not affected by this parameter and are always retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("DeleteAutoSnapshot")]
                [Validation(Required=false)]
                public bool? DeleteAutoSnapshot { get; set; }

                /// <summary>
                /// <para>Specifies whether to release the cloud disk when the instance is released. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: releases the cloud disk when the instance is released</description></item>
                /// <item><description>false: retains the cloud disk when the instance is released</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("DeleteWithInstance")]
                [Validation(Required=false)]
                public bool? DeleteWithInstance { get; set; }

                /// <summary>
                /// <para>The description of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testDescription</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The time when the cloud disk was last detached. The time follows the <a href="https://help.aliyun.com/document_detail/25696.html">ISO 8601</a> standard in UTC+0. Format: yyyy-MM-ddTHH:mm:ssZ. Example: 2021-06-07T21:01:22Z.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-06-07T21:01:22Z</para>
                /// </summary>
                [NameInMap("DetachedTime")]
                [Validation(Required=false)]
                public string DetachedTime { get; set; }

                /// <summary>
                /// <para>The device name of the instance to which the cloud disk is attached, such as /dev/xvdb. Take note of the following items:</para>
                /// <list type="bullet">
                /// <item><description><para>This parameter has a value only when the <c>Status</c> parameter is set to <c>In_use</c>. Otherwise, it is empty.</para>
                /// </description></item>
                /// <item><description><para>For a cloud disk with the multi-attach feature enabled, this value is always empty. You can view all attachment information of the cloud disk from the list of returned <c>Attachment</c> objects.</para>
                /// </description></item>
                /// </list>
                /// <remarks>
                /// <para><b>[Deprecated]</b> This parameter will be deprecated. To improve code compatibility, do not use this parameter.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>/dev/xvdb</para>
                /// </summary>
                [NameInMap("Device")]
                [Validation(Required=false)]
                public string Device { get; set; }

                /// <summary>
                /// <para>The billing method of the cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PrePaid: subscription</description></item>
                /// <item><description>PostPaid: pay-as-you-go</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PrePaid</para>
                /// </summary>
                [NameInMap("DiskChargeType")]
                [Validation(Required=false)]
                public string DiskChargeType { get; set; }

                /// <summary>
                /// <para>The ID of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>d-bp67acfmxazb4p****</para>
                /// </summary>
                [NameInMap("DiskId")]
                [Validation(Required=false)]
                public string DiskId { get; set; }

                /// <summary>
                /// <para>The name of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testDiskName</para>
                /// </summary>
                [NameInMap("DiskName")]
                [Validation(Required=false)]
                public string DiskName { get; set; }

                /// <summary>
                /// <para>Indicates whether the automatic snapshot policy feature is enabled for the cloud disk.</para>
                /// <remarks>
                /// <para><b>[Deprecated]</b> The automatic snapshot policy feature is enabled by default for created cloud disks. You only need to apply an automatic snapshot policy to the cloud disk to use it normally.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("EnableAutoSnapshot")]
                [Validation(Required=false)]
                public bool? EnableAutoSnapshot { get; set; }

                /// <summary>
                /// <para>Indicates whether the cloud disk is encrypted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Encrypted")]
                [Validation(Required=false)]
                public bool? Encrypted { get; set; }

                /// <summary>
                /// <para>The maximum number of read and write (I/O) operations per second. Unit: operations per second.</para>
                /// 
                /// <b>Example:</b>
                /// <para>4000</para>
                /// </summary>
                [NameInMap("IOPS")]
                [Validation(Required=false)]
                public long? IOPS { get; set; }

                /// <summary>
                /// <para>The ID of the image used to create the ECS instance. This parameter has a value only for cloud disks created from images. Otherwise, it is empty. This value remains unchanged throughout the lifecycle of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>m-bp13aqm171qynt3u***</para>
                /// </summary>
                [NameInMap("ImageId")]
                [Validation(Required=false)]
                public string ImageId { get; set; }

                /// <summary>
                /// <para>The ID of the instance to which the cloud disk is attached. Take note of the following items:</para>
                /// <list type="bullet">
                /// <item><description><para>This parameter has a value only when the <c>Status</c> parameter is set to <c>In_use</c>. Otherwise, it is empty.</para>
                /// </description></item>
                /// <item><description><para>For a cloud disk with the multi-attach attribute enabled, this value is always empty. You can view all attachment information of the cloud disk from the list of returned <c>Attachment</c> objects.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>i-bp67acfmxazb4q****</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The ID of the KMS key used by the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0e478b7a-4262-4802-b8cb-00d3fb40****</para>
                /// </summary>
                [NameInMap("KMSKeyId")]
                [Validation(Required=false)]
                public string KMSKeyId { get; set; }

                /// <summary>
                /// <para>The number of instances to which the shared storage is attached.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("MountInstanceNum")]
                [Validation(Required=false)]
                public int? MountInstanceNum { get; set; }

                /// <summary>
                /// <para>Indicates whether the multi-attach feature is enabled for the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Disabled</para>
                /// </summary>
                [NameInMap("MultiAttach")]
                [Validation(Required=false)]
                public string MultiAttach { get; set; }

                /// <summary>
                /// <para>The performance level of the ESSD cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>PL0: up to 10,000 random read/write IOPS per disk</description></item>
                /// <item><description>PL1: up to 50,000 random read/write IOPS per disk</description></item>
                /// <item><description>PL2: up to 100,000 random read/write IOPS per disk</description></item>
                /// <item><description>PL3: up to 1,000,000 random read/write IOPS per disk</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PL0</para>
                /// </summary>
                [NameInMap("PerformanceLevel")]
                [Validation(Required=false)]
                public string PerformanceLevel { get; set; }

                /// <summary>
                /// <para>Indicates whether the cloud disk is detachable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Portable")]
                [Validation(Required=false)]
                public bool? Portable { get; set; }

                /// <summary>
                /// <para>The provisioned read and write IOPS of the ESSD AutoPL cloud disk. Valid values: 0 to min{50,000, 1,000 × Capacity - Baseline performance}.</para>
                /// <para>Baseline performance = min{1,800 + 50 × Capacity, 50,000}.</para>
                /// <para>This parameter is supported only when <c>DiskCategory</c> is set to <c>cloud_auto</c>. For more information, see <a href="https://help.aliyun.com/document_detail/368372.html">ESSD AutoPL cloud disks</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>40000</para>
                /// </summary>
                [NameInMap("ProvisionedIops")]
                [Validation(Required=false)]
                public long? ProvisionedIops { get; set; }

                /// <summary>
                /// <para>The region ID of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-heyuan</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The size of the cloud disk. Unit: GiB.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("Size")]
                [Validation(Required=false)]
                public int? Size { get; set; }

                /// <summary>
                /// <para>The ID of the snapshot used to create the cloud disk.</para>
                /// <para>If no snapshot is specified when the cloud disk is created, this parameter is empty. This value remains unchanged throughout the lifecycle of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>s-bp67acfmxazb4p****</para>
                /// </summary>
                [NameInMap("SourceSnapshotId")]
                [Validation(Required=false)]
                public string SourceSnapshotId { get; set; }

                /// <summary>
                /// <para>The status of the cloud disk. For more information, see <a href="https://help.aliyun.com/document_detail/25689.html">Cloud disk status</a>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>In_use</description></item>
                /// <item><description>Available</description></item>
                /// <item><description>Attaching</description></item>
                /// <item><description>Detaching</description></item>
                /// <item><description>Creating</description></item>
                /// <item><description>ReIniting</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>In_use</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The ID of the dedicated block storage cluster to which the cloud disk belongs. If your cloud disk is in a public cloud block storage cluster, this value is empty.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dbsc-j5e1sf2vaf5he8m2****</para>
                /// </summary>
                [NameInMap("StorageClusterId")]
                [Validation(Required=false)]
                public string StorageClusterId { get; set; }

                /// <summary>
                /// <para>The ID of the storage set.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ss-i-bp1j4i2jdf3owlhe****</para>
                /// </summary>
                [NameInMap("StorageSetId")]
                [Validation(Required=false)]
                public string StorageSetId { get; set; }

                /// <summary>
                /// <para>The maximum number of partitions in the storage set.</para>
                /// 
                /// <b>Example:</b>
                /// <para>11</para>
                /// </summary>
                [NameInMap("StorageSetPartitionNumber")]
                [Validation(Required=false)]
                public int? StorageSetPartitionNumber { get; set; }

                /// <summary>
                /// <para>The tags of the cloud disk.</para>
                /// </summary>
                [NameInMap("Tags")]
                [Validation(Required=false)]
                public List<DescribeDedicatedBlockStorageClusterDisksResponseBodyDisksDiskTags> Tags { get; set; }
                public class DescribeDedicatedBlockStorageClusterDisksResponseBodyDisksDiskTags : TeaModel {
                    /// <summary>
                    /// <para>The tag key.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TestKey</para>
                    /// </summary>
                    [NameInMap("TagKey")]
                    [Validation(Required=false)]
                    public string TagKey { get; set; }

                    /// <summary>
                    /// <para>The tag value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TestValue</para>
                    /// </summary>
                    [NameInMap("TagValue")]
                    [Validation(Required=false)]
                    public string TagValue { get; set; }

                }

                /// <summary>
                /// <para>The amount of data successfully transferred per unit of time. Unit: MB/s.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Throughput")]
                [Validation(Required=false)]
                public long? Throughput { get; set; }

                /// <summary>
                /// <para>The type of the cloud disk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>system: system cloud disk</description></item>
                /// <item><description>data: data cloud disk</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>system</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The zone ID of the cloud disk.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-heyuan-i</para>
                /// </summary>
                [NameInMap("ZoneId")]
                [Validation(Required=false)]
                public string ZoneId { get; set; }

            }

        }

        /// <summary>
        /// <para>The query token returned by the current call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAdDWBF2</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11B55F58-D3A4-4A9B-9596-342420D0****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
