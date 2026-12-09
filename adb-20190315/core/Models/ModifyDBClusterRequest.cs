// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class ModifyDBClusterRequest : TeaModel {
        /// <summary>
        /// <para>The compute resource. You can call the <a href="https://help.aliyun.com/document_detail/190632.html">DescribeAvailableResource</a> operation to query available compute resources in a specified region.</para>
        /// <remarks>
        /// <para>This parameter is required when Mode is set to Flexible (elastic mode).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>32Core128GBNEW</para>
        /// </summary>
        [NameInMap("ComputeResource")]
        [Validation(Required=false)]
        public string ComputeResource { get; set; }

        /// <summary>
        /// <para>The edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Cluster</b>: Cluster Edition in reserved mode.</description></item>
        /// </list>
        /// <para>&lt;props=&quot;china&quot;&gt;</para>
        /// <remarks>
        /// <para>You can purchase Cluster Edition in reserved mode only in regions in the Chinese mainland and the Singapore region. In the Singapore region, you can purchase Cluster Edition in reserved mode only in pay-as-you-go mode.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>MixedStorage</b>: Cluster Edition in elastic mode (new version).<remarks>
        /// <para>If DBClusterCategory is set to Cluster, Mode must be set to Reserver. If DBClusterCategory is set to MixedStorage, Mode must be set to Flexible. Otherwise, the cluster fails to be created.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MixedStorage</para>
        /// </summary>
        [NameInMap("DBClusterCategory")]
        [Validation(Required=false)]
        public string DBClusterCategory { get; set; }

        /// <summary>
        /// <para>The ID of the Data Warehouse Edition cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp1u8c0mgfg58****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The node specifications. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>C8</b></description></item>
        /// <item><description><b>C32</b><remarks>
        /// <para>This parameter is required when Mode is set to Reserver (reserved mode).</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>C32</para>
        /// </summary>
        [NameInMap("DBNodeClass")]
        [Validation(Required=false)]
        public string DBNodeClass { get; set; }

        /// <summary>
        /// <para>The number of node groups. Valid values: 1 to 200.</para>
        /// <remarks>
        /// <para>This parameter is required when Mode is set to Reserver (reserved mode).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("DBNodeGroupCount")]
        [Validation(Required=false)]
        public string DBNodeGroupCount { get; set; }

        /// <summary>
        /// <para>The storage space of a node. Valid values:
        /// &lt;props=&quot;china&quot;&gt;</para>
        /// <list type="bullet">
        /// <item><description>If the node class is C8, valid values are 100 to 1000 GB.
        /// &lt;props=&quot;intl&quot;&gt;</description></item>
        /// <item><description>If the node class is C8, valid values are 100 to 2000 GB.</description></item>
        /// <item><description>If the node class is C32, valid values are 100 to 8000 GB.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required when Mode is set to Reserver (reserved mode).</description></item>
        /// <item><description>The step size is 100 GB for values less than 1000 GB, and 1000 GB for values of 1000 GB or greater.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("DBNodeStorage")]
        [Validation(Required=false)]
        public string DBNodeStorage { get; set; }

        /// <summary>
        /// <para>The performance level (PL) of the cloud disk. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PL0</description></item>
        /// <item><description>PL1</description></item>
        /// <item><description>PL2</description></item>
        /// <item><description>PL3</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PL1</para>
        /// </summary>
        [NameInMap("DiskPerformanceLevel")]
        [Validation(Required=false)]
        public string DiskPerformanceLevel { get; set; }

        /// <summary>
        /// <para>The number of elastic I/O resources. The maximum number of elastic I/O resources that you can purchase varies based on the specification.</para>
        /// <list type="bullet">
        /// <item><description>If the elastic I/O resource specification is 8 cores and 64 GB, you can purchase up to 32 groups.</description></item>
        /// <item><description>If the elastic I/O resource specification is 12 cores and 96 GB, you can purchase up to 16 groups.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ElasticIOResource")]
        [Validation(Required=false)]
        public int? ElasticIOResource { get; set; }

        /// <summary>
        /// <para>The node specifications for a single node of elastic I/O resources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>8Core64GB</b>: If the node specifications for a single node are set to <b>8Core64GB</b>, the specifications of a group of elastic I/O resources are 24 cores and 192 GB.</description></item>
        /// <item><description><b>12Core96GB</b>: If the node specifications for a single node are set to <b>12Core96GB</b>, the specifications of a group of elastic I/O resources are 36 cores and 288 GB.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This configuration is supported only when the cluster meets the following conditions:</para>
        /// <list type="bullet">
        /// <item><description>The cluster must be in elastic mode.</description></item>
        /// <item><description>The cluster is in the China (Guangzhou), China (Shenzhen), China (Hangzhou), China (Shanghai), China (Qingdao), China (Beijing), or China (Zhangjiakou) region, and has a compute resource of 16 cores and 64 GB (Cluster Edition) or higher specifications.</description></item>
        /// <item><description>The cluster is in other regions and has a compute resource of 32 cores and 128 GB or higher specifications.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>8Core64GB</para>
        /// </summary>
        [NameInMap("ElasticIOResourceSize")]
        [Validation(Required=false)]
        public string ElasticIOResourceSize { get; set; }

        /// <summary>
        /// <para>Not applicable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("ExecutorCount")]
        [Validation(Required=false)]
        public string ExecutorCount { get; set; }

        /// <summary>
        /// <para>The mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Reserver</b>: reserved mode.</description></item>
        /// <item><description><b>Flexible</b>: elastic mode.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Flexible</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The modification type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Upgrade</b>: Upgrades the cluster.</description></item>
        /// <item><description><b>Downgrade</b>: Downgrades the cluster.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Upgrade</para>
        /// </summary>
        [NameInMap("ModifyType")]
        [Validation(Required=false)]
        public string ModifyType { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The region ID. You can call the <a href="https://help.aliyun.com/document_detail/143074.html">DescribeRegions</a> operation to query available regions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>Not applicable.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("StorageResource")]
        [Validation(Required=false)]
        public string StorageResource { get; set; }

    }

}
