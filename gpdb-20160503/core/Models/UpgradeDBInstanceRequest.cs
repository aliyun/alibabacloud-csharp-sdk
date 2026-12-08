// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Gpdb20160503.Models
{
    public class UpgradeDBInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The cache space of the Serverless instance. Unit: GB.</para>
        /// <remarks>
        /// <para>This parameter is required only for Serverless Pro instances.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>800</para>
        /// </summary>
        [NameInMap("CacheStorageSize")]
        [Validation(Required=false)]
        public string CacheStorageSize { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("DBInstanceClass")]
        [Validation(Required=false)]
        public string DBInstanceClass { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("DBInstanceGroupCount")]
        [Validation(Required=false)]
        public string DBInstanceGroupCount { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/86911.html">DescribeDBInstances</a> operation to query the IDs of all AnalyticDB for PostgreSQL instances in the specified region.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gp-rj***************</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>The effective time. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Immediate</b> (default): The change takes effect immediately.</description></item>
        /// <item><description><b>MaintainTime</b>: The change takes effect during the specified maintenance window. For more information, see ModifyDBInstanceMaintainTime.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Immediate</para>
        /// </summary>
        [NameInMap("EffectiveTime")]
        [Validation(Required=false)]
        public string EffectiveTime { get; set; }

        /// <summary>
        /// <para>The specifications of segment nodes. For more information about supported node specifications, see <a href="https://help.aliyun.com/document_detail/35406.html">Specifications and selection</a>.</para>
        /// <remarks>
        /// <para>This parameter is supported only for instances in elastic storage mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>4C16G</para>
        /// </summary>
        [NameInMap("InstanceSpec")]
        [Validation(Required=false)]
        public string InstanceSpec { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("MasterNodeNum")]
        [Validation(Required=false)]
        public string MasterNodeNum { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b> This parameter is deprecated. You do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>null</para>
        /// </summary>
        [NameInMap("PayType")]
        [Validation(Required=false)]
        public string PayType { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/86912.html">DescribeRegions</a> operation to query available region IDs.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the instance belongs. For more information about how to obtain the resource group ID, see <a href="https://help.aliyun.com/document_detail/151181.html">View the basic information of a resource group</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-bp67acfmxazb4p****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The performance level (PL) of the cloud disk. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>pl0</b>: PL0.</description></item>
        /// <item><description><b>pl1</b>: PL1.</description></item>
        /// <item><description><b>pl2</b>: PL2.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>pl1</para>
        /// </summary>
        [NameInMap("SegDiskPerformanceLevel")]
        [Validation(Required=false)]
        public string SegDiskPerformanceLevel { get; set; }

        /// <summary>
        /// <para>The number of segment nodes. The supported number of nodes varies based on the instance resource type and edition as follows:</para>
        /// <list type="bullet">
        /// <item><description>High-availability Edition in elastic storage mode: Valid values: 4 to 512. Step: 4.</description></item>
        /// <item><description>&lt;props=&quot;china&quot;&gt;Basic Edition (formerly High-instance edition)&lt;props=&quot;intl&quot;&gt;High-instance edition in elastic storage mode: Valid values: 2 to 512. Step: 2.</description></item>
        /// <item><description>Serverless manual scheduling mode: Valid values: 2 to 512. Step: 2.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("SegNodeNum")]
        [Validation(Required=false)]
        public string SegNodeNum { get; set; }

        /// <summary>
        /// <para>The new disk storage type. Currently, only ESSDs (standard SSDs) are supported. Set the value to <b>cloud_essd</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloud_essd</para>
        /// </summary>
        [NameInMap("SegStorageType")]
        [Validation(Required=false)]
        public string SegStorageType { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description><para>Serverless instance:
        /// The threshold of compute resources. Valid values: 8 to 32. Step: 8. Unit: ACU. Default value: 32.</para>
        /// </description></item>
        /// <item><description><para>Serverless Pro instance:
        /// The reserved compute resources. Valid values: 16 to 1024. Unit: ACU. Default value: 16. Step rules:</para>
        /// <list type="bullet">
        /// <item><description>16 to 32: Step is 4.</description></item>
        /// <item><description>32 to 64: Step is 8.</description></item>
        /// <item><description>64 to 128: Step is 16.</description></item>
        /// <item><description>128 to 256: Step is 32.</description></item>
        /// <item><description>Greater than 256: Step is 64.<remarks>
        /// <para>This parameter is required only for instances in Serverless automatic scheduling mode and Serverless Pro instances.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("ServerlessResource")]
        [Validation(Required=false)]
        public string ServerlessResource { get; set; }

        /// <summary>
        /// <para>The storage capacity of segment nodes. Unit: GB. Valid values: 50 to &lt;props=&quot;china&quot;&gt;8000&lt;props=&quot;intl&quot;&gt;6000. Step: 50.</para>
        /// <remarks>
        /// <para>This parameter is supported only for instances in elastic storage mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("StorageSize")]
        [Validation(Required=false)]
        public string StorageSize { get; set; }

        /// <summary>
        /// <para>The type of instance specification change. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b> (default): Changes the number of segment nodes. The SegNodeNum parameter is required, and other parameters do not take effect.</description></item>
        /// <item><description><b>1</b>: Changes the node specifications and storage space size of segment nodes. The InstanceSpec parameter is required. The StorageSize parameter is optional and must be greater than or equal to the current instance storage.</description></item>
        /// <item><description><b>2</b>: Changes the number of master nodes. The MasterNodeNum parameter is required, and other parameters do not take effect.</description></item>
        /// <item><description><b>3</b>: Changes the disk storage type and performance level (PL). The SegDiskPerformanceLevel and SegStorageType parameters are required, and other parameters do not take effect.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The support for changing the specifications of compute nodes varies based on the instance resource type. For more information, see <a href="https://help.aliyun.com/document_detail/50956.html">Precautions</a>.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>After you select a change type, only the corresponding parameters take effect. For example, if you set the <b>UpgradeType</b> parameter to 0 and specify parameters for changing both the number of segment nodes and the number of master nodes, only the parameters for changing the number of segment nodes take effect.</description></item>
        /// <item><description>Only the China site supports changing the number of master nodes.</description></item>
        /// <item><description>You can only change the disk storage type from ultra disk to ESSD (standard SSD).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("UpgradeType")]
        [Validation(Required=false)]
        public long? UpgradeType { get; set; }

    }

}
