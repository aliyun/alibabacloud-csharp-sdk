// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.NAS20170626.Models
{
    public class CreateFileSystemRequest : TeaModel {
        /// <summary>
        /// <para>The maximum throughput of the file system. Unit: MB/s.
        /// For available values, refer to the specifications on the buy page.
        /// &lt;props=&quot;china&quot;&gt;
        /// <a href="https://common-buy.aliyun.com/?commodityCode=nas_cpfs_post#/buy">parallel file system CPFS pay-as-you-go buy page</a></para>
        /// <para>&lt;props=&quot;intl&quot;&gt;
        /// <a href="https://common-buy-intl.alibabacloud.com/?spm=5176.nas_overview.0.0.7ea01dbft0dTui&commodityCode=nas_cpfspost_public_intl#/buy">parallel file system CPFS pay-as-you-go buy page</a></para>
        /// 
        /// <b>Example:</b>
        /// <para>150</para>
        /// </summary>
        [NameInMap("Bandwidth")]
        [Validation(Required=false)]
        public long? Bandwidth { get; set; }

        /// <summary>
        /// <para>The capacity of the file system. Unit: GiB.
        /// This parameter is required and valid only when FileSystemType is set to extreme, cpfs, or cpfsse.
        /// For available values, refer to the specifications on the buy page:
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description><a href="https://common-buy.aliyun.com/?commodityCode=nas_extreme_post#/buy">Extreme NAS pay-as-you-go buy page</a></description></item>
        /// <item><description><a href="https://common-buy.aliyun.com/?commodityCode=nas_cpfs_post#/buy">parallel file system CPFS pay-as-you-go buy page</a></description></item>
        /// </list>
        /// <para>&lt;props=&quot;intl&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description><a href="https://common-buy-intl.alibabacloud.com/?commodityCode=nas_extpost_public_intl#/buy">Extreme NAS pay-as-you-go buy page</a></description></item>
        /// <item><description><a href="https://common-buy-intl.alibabacloud.com/?spm=5176.nas_overview.0.0.7ea01dbft0dTui&commodityCode=nas_cpfspost_public_intl#/buy">parallel file system CPFS pay-as-you-go buy page</a></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("Capacity")]
        [Validation(Required=false)]
        public long? Capacity { get; set; }

        /// <summary>
        /// <para>The billing method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PayAsYouGo: pay-as-you-go. This is the default value.</description></item>
        /// <item><description>Subscription: subscription.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PayAsYouGo</para>
        /// </summary>
        [NameInMap("ChargeType")]
        [Validation(Required=false)]
        public string ChargeType { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must make sure that the value is unique among different requests. The client token can contain only ASCII characters and cannot exceed 64 characters in length. For more information, see <a href="https://help.aliyun.com/document_detail/25693.html">Ensure idempotence</a>.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the system automatically uses the RequestId of the API request as the ClientToken. The RequestId of each API request may be different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>123e4567-e89b-12d3-a456-42665544****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the file system.
        /// Limits:</para>
        /// <list type="bullet">
        /// <item><description>The description must be 2 to 128 characters in length.</description></item>
        /// <item><description>The description must start with a letter and cannot start with <c>http://</c> or <c>https://</c>.</description></item>
        /// <item><description>The description can contain digits, colons (:), underscores (_), and hyphens (-).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>The description of this file system</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a dry run on the creation request.
        /// A dry run helps you check parameter validity and inventory without actually creating the instance or incurring fees.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: performs a dry run without creating the instance. The system checks whether required parameters are specified, the request format, service limits, and File Storage NAS inventory. If the request fails the dry run, the corresponding error is returned. If the request passes the dry run, the 200 HTTP status code is returned, but FileSystemId is empty.</description></item>
        /// <item><description>false: performs a normal request and creates the instance directly after the request passes the check. This is the default value.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>The subscription duration. Unit: months. This parameter is required and valid only when ChargeType is set to Subscription.
        /// If no renewal is performed when the subscription instance expires, the instance is automatically released.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Duration")]
        [Validation(Required=false)]
        public int? Duration { get; set; }

        /// <summary>
        /// <para>Specifies whether to encrypt the file system.
        /// Uses Key Management Service (KMS) to manage keys and encrypts data at rest in the file system. You do not need to decrypt the data when reading or writing encrypted data.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Not encrypted. This is the default value.</description></item>
        /// <item><description>1: NAS-managed key. Supported when FileSystemType is set to standard or extreme.</description></item>
        /// <item><description>2: Custom key. Supported when FileSystemType is set to standard or extreme.<remarks>
        /// <list type="bullet">
        /// <item><description>Extreme NAS: The custom key (KMS) feature is supported in all regions except China East 1 Finance.</description></item>
        /// <item><description>General-purpose NAS: The custom key (KMS) feature is supported in all regions.</description></item>
        /// </list>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EncryptType")]
        [Validation(Required=false)]
        public int? EncryptType { get; set; }

        /// <summary>
        /// <para>The file system type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>standard: General-purpose NAS. This is the default value.</description></item>
        /// <item><description>extreme: Extreme NAS.</description></item>
        /// <item><description>cpfs: Cloud Parallel File Storage (locally redundant).</description></item>
        /// <item><description>cpfsse: Cloud Parallel File Storage SE (zone-redundant).</description></item>
        /// <item><description>bmcpfs: CPFS for Lingjun.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("FileSystemType")]
        [Validation(Required=false)]
        public string FileSystemType { get; set; }

        /// <summary>
        /// <para>The cluster ID (high-performance network zone). This parameter is required when FileSystemType is set to bmcpfs and cannot be modified after creation. You can call the DescribeSpecifications operation to query available values. Example: B1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B1</para>
        /// </summary>
        [NameInMap("HpnZone")]
        [Validation(Required=false)]
        public string HpnZone { get; set; }

        /// <summary>
        /// <para>The KMS key ID.
        /// This parameter is required only when EncryptType is set to 2.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fcbd****-62**-4a**-b605-c58cc1d5****</para>
        /// </summary>
        [NameInMap("KmsKeyId")]
        [Validation(Required=false)]
        public string KmsKeyId { get; set; }

        /// <summary>
        /// <para>The file transfer protocol type.</para>
        /// <list type="bullet">
        /// <item><description>When FileSystemType is set to standard, valid values are NFS and SMB.</description></item>
        /// <item><description>When FileSystemType is set to extreme, the valid value is NFS.</description></item>
        /// <item><description>When FileSystemType is set to cpfs, the valid value is cpfs.</description></item>
        /// <item><description>When FileSystemType is set to cpfsse, the valid value is cpfs.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NFS</para>
        /// </summary>
        [NameInMap("ProtocolType")]
        [Validation(Required=false)]
        public string ProtocolType { get; set; }

        /// <summary>
        /// <para>The read cache capacity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("ReadCacheCapacity")]
        [Validation(Required=false)]
        public long? ReadCacheCapacity { get; set; }

        /// <summary>
        /// <para>The storage redundancy type. This parameter takes effect only for Cloud Parallel File Storage SE. Valid value: ZRS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ZRS</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("RedundancyType")]
        [Validation(Required=false)]
        public string RedundancyType { get; set; }

        /// <summary>
        /// <para>The list of zone-redundant vSwitch IDs.
        /// This parameter is required when RedundancyType is set to ZRS. You must specify three vSwitch IDs, and the vSwitches must reside in three different zones.</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("RedundancyVSwitchIds")]
        [Validation(Required=false)]
        public List<string> RedundancyVSwitchIds { get; set; }

        /// <summary>
        /// <para>The resource group ID.
        /// You can view the resource group ID in the <a href="https://resourcemanager.console.aliyun.com/resource-groups?">Resource Management console</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmwavnfdf****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The snapshot ID.
        /// This parameter is supported only for Advanced Extreme NAS.</para>
        /// <remarks>
        /// <para>When you create a file system from a snapshot, the version of the created file system is the same as the version of the source file system of the snapshot. For example, if the source file system of the snapshot is version 1 and you want to create a version 2 file system, you can first create File System A from the snapshot, then create File System B that meets the version 2 configuration, copy the data from File System A to File System B, and migrate your business to File System B after the copy is complete.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>s-extreme-snapsho****</para>
        /// </summary>
        [NameInMap("SnapshotId")]
        [Validation(Required=false)]
        public string SnapshotId { get; set; }

        /// <summary>
        /// <para>The storage type.</para>
        /// <list type="bullet">
        /// <item><description>When FileSystemType is set to standard, valid values are Performance (Performance NAS), Capacity (Capacity NAS), Premium (Premium NAS), and Agentic (AgenticFS).</description></item>
        /// <item><description>When FileSystemType is set to extreme, valid values are standard (Standard Extreme NAS) and advance (Advanced Extreme NAS).</description></item>
        /// <item><description>When FileSystemType is set to cpfs, valid values are advance_100 (100 MB/s/TiB baseline), advance_200 (200 MB/s/TiB baseline), and economic (Economy).</description></item>
        /// <item><description>When FileSystemType is set to cpfsse, the valid value is advance_100 (100 MB/s/TiB baseline).</description></item>
        /// <item><description>When FileSystemType is set to bmcpfs, valid values are bm_advance_100 (100 MB/s/TiB baseline), bm_advance_400 (400 MB/s/TiB baseline), bm_advance_400_large (400 MB/s/TiB large capacity), bm_advance_new (performance small capacity), bm_advance_new_large (performance large capacity), cpfslight_100 (lite edition), bm_p100_stepsize_300 (P100 300 TiB step size), bm_p400_stepsize_1 (P400 1 TiB step size), and bm_p400_stepsize_300 (P400 300 TiB step size).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Performance</para>
        /// </summary>
        [NameInMap("StorageType")]
        [Validation(Required=false)]
        public string StorageType { get; set; }

        /// <summary>
        /// <para>The tags.
        /// Array length: 1 to 20. If the array contains multiple tag objects, the tag keys must be unique.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateFileSystemRequestTag> Tag { get; set; }
        public class CreateFileSystemRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key.
            /// Limits:</para>
            /// <list type="bullet">
            /// <item><description>The tag key cannot be empty or an empty string.</description></item>
            /// <item><description>The tag key can be up to 128 characters in length.</description></item>
            /// <item><description>The tag key cannot start with <c>aliyun</c> or <c>acs:</c>.</description></item>
            /// <item><description>The tag key cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>nastest</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.
            /// Limits:</para>
            /// <list type="bullet">
            /// <item><description>The tag value cannot be empty or an empty string.</description></item>
            /// <item><description>The tag value can be up to 128 characters in length.</description></item>
            /// <item><description>The tag value cannot contain <c>http://</c> or <c>https://</c>.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>testValue</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The vSwitch ID.</para>
        /// <list type="bullet">
        /// <item><description>This parameter is required when FileSystemType is set to cpfs.</description></item>
        /// <item><description>This parameter is reserved for the API and does not take effect when FileSystemType is not set to cpfs. You do not need to configure it.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp131dkqilvw5pnlt****</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The virtual private cloud (VPC) ID.</para>
        /// <list type="bullet">
        /// <item><description>This parameter is required when FileSystemType is set to cpfs or cpfsse.</description></item>
        /// <item><description>This parameter is reserved for the API and does not take effect when FileSystemType is set to standard or extreme. You do not need to configure it.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp18cx9a7zoh0h9b4****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>The zone ID.
        /// A zone is a physical area with independent power and network resources in a region.
        /// When FileSystemType is set to standard, this parameter is optional. By default, the system randomly selects an active zone that meets the conditional criteria based on the ProtocolType and StorageType settings.
        /// When FileSystemType is set to extreme or cpfs, this parameter is required.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>File systems and Elastic Computing Service server instances in different zones of the same region can communicate with each other.</description></item>
        /// <item><description>Deploy the file system and the Elastic Computing Service server in the same zone to avoid cross-zone latency.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-b</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
