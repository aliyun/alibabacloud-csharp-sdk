// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class ModifyDBClusterRequest : TeaModel {
        /// <summary>
        /// <para>The number of AI nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("AINodeNumber")]
        [Validation(Required=false)]
        public int? AINodeNumber { get; set; }

        /// <summary>
        /// <para>The AI node specifications.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ADB.MLPlus.4</para>
        /// </summary>
        [NameInMap("AINodeSpec")]
        [Validation(Required=false)]
        public string AINodeSpec { get; set; }

        /// <summary>
        /// <para>The reserved computing resources. Valid values: 0 ACU to 4096 ACU. Step size: 16. 1 ACU is approximately equal to 1 core and 4 GB of memory.</para>
        /// <remarks>
        /// <para>Specify the unit when you set this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>16ACU</para>
        /// </summary>
        [NameInMap("ComputeResource")]
        [Validation(Required=false)]
        public string ComputeResource { get; set; }

        /// <summary>
        /// <para>The ID of the Data Lakehouse Edition cluster.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/454250.html">DescribeDBClusters</a> operation to query the ID of the Data Lakehouse Edition cluster.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>amv-bp1r053byu48p****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>Specifies whether to allocate all reserved computing resources to the default resource group (user_default). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true (default): Yes.</description></item>
        /// <item><description>false: No.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableDefaultResourcePool")]
        [Validation(Required=false)]
        public bool? EnableDefaultResourcePool { get; set; }

        /// <summary>
        /// <para>The product form. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>IntegrationForm</b>: Integration form.</description></item>
        /// <item><description><b>LegacyForm</b>: Data Lakehouse Edition.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>LegacyForm</para>
        /// </summary>
        [NameInMap("ProductForm")]
        [Validation(Required=false)]
        public string ProductForm { get; set; }

        /// <summary>
        /// <para>The target product edition. When you switch from LegacyForm to IntegrationForm Enterprise Edition in-place, set this parameter to enterprise_version, and specify ProductForm, ReservedNodeSize, and ReservedNodeCount at the same time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise_version</para>
        /// </summary>
        [NameInMap("ProductVersion")]
        [Validation(Required=false)]
        public string ProductVersion { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/454314.html">DescribeRegions</a> operation to query the region ID of the specified Data Lakehouse Edition cluster.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The number of reserved nodes. </para>
        /// <list type="bullet">
        /// <item><description>For Enterprise Edition, the default value is 3, and the step size is 3.</description></item>
        /// <item><description>For Basic Edition, the default value is 1.<remarks>
        /// <para>This parameter is required only when ProductForm is set to IntegrationForm.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("ReservedNodeCount")]
        [Validation(Required=false)]
        public int? ReservedNodeCount { get; set; }

        /// <summary>
        /// <para>The node specifications for reserved storage resources. Valid values: 8 ACU, 12 ACU, and 16 ACU.</para>
        /// <remarks>
        /// <para>Specify the unit when you set this parameter. This parameter is required only when ProductForm is set to IntegrationForm.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>8ACU</para>
        /// </summary>
        [NameInMap("ReservedNodeSize")]
        [Validation(Required=false)]
        public string ReservedNodeSize { get; set; }

        /// <summary>
        /// <para>The total number of paid routing controller (RC) nodes after the specification change. Valid values: 0 to 128. The actual available quantity is subject to instance limits. You can set this parameter to 0 when applicable, and free nodes are calculated separately. You can omit this parameter if you do not want to change the quantity. When you migrate a Data Warehouse Edition cluster to Enterprise Edition, you must purchase at least one paid routing controller node and specify this parameter together with RoutingControllerNodeSize.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("RoutingControllerNodeCountPaid")]
        [Validation(Required=false)]
        public int? RoutingControllerNodeCountPaid { get; set; }

        /// <summary>
        /// <para>The target specification of a single routing controller (RC) node after the specification change, in ACUs. Pass a pure numeric string. For example, <c>4</c> indicates 4 ACUs. The available specifications are subject to the sales configurations in the region where the instance resides. You can omit this parameter if you do not want to change the specification. When you migrate a Data Warehouse Edition cluster to Enterprise Edition, you must specify this parameter together with RoutingControllerNodeCountPaid.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("RoutingControllerNodeSize")]
        [Validation(Required=false)]
        public string RoutingControllerNodeSize { get; set; }

        /// <summary>
        /// <para>The reserved storage resources. Valid values: 0 ACU to 2064 ACU. Step size: 24. 1 ACU is approximately equal to 1 core and 4 GB of memory.</para>
        /// <remarks>
        /// <para>Specify the unit when you set this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>24ACU</para>
        /// </summary>
        [NameInMap("StorageResource")]
        [Validation(Required=false)]
        public string StorageResource { get; set; }

    }

}
