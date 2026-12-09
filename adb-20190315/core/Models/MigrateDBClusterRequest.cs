// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20190315.Models
{
    public class MigrateDBClusterRequest : TeaModel {
        /// <summary>
        /// <para>The reserved compute resources. Valid values: 0 ACU to 4096 ACU. Step size: 16. 1 ACU is approximately equal to 1 core and 4 GB of memory.</para>
        /// <remarks>
        /// <para>You must include the unit when you specify this parameter. Specify this parameter only when ProductForm is set to LegacyForm.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>32ACU</para>
        /// </summary>
        [NameInMap("ComputeResource")]
        [Validation(Required=false)]
        public string ComputeResource { get; set; }

        /// <summary>
        /// <para>The ID of the Data Warehouse Edition cluster.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp1xxxxxxxx47</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>Specifies whether to only precheck the request. Default value: false. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Sends a check request to verify whether the migration requirements are met, and does <b>not</b> perform the actual migration.</description></item>
        /// <item><description><b>false</b> (default): Sends a normal request.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The product form. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>IntegrationForm</b>: Integration form</description></item>
        /// <item><description><b>LegacyForm</b>: Data Lakehouse Edition</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>LegacyForm</para>
        /// </summary>
        [NameInMap("ProductForm")]
        [Validation(Required=false)]
        public string ProductForm { get; set; }

        /// <summary>
        /// <para>The product edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>BasicVersion</b>: Basic Edition</description></item>
        /// <item><description><b>EnterpriseVersion</b>: Enterprise Edition<remarks>
        /// <para>Specify this parameter only when ProductForm is set to IntegrationForm.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EnterpriseVersion</para>
        /// </summary>
        [NameInMap("ProductVersion")]
        [Validation(Required=false)]
        public string ProductVersion { get; set; }

        /// <summary>
        /// <para>The number of reserved nodes. </para>
        /// <list type="bullet">
        /// <item><description>For Enterprise Edition, the default value is 3 and the step size is 3.</description></item>
        /// <item><description>For Basic Edition, the default value is 1.<remarks>
        /// <para>Specify this parameter only when ProductForm is set to IntegrationForm.</para>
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
        /// <para>You must include the unit when you specify this parameter. Specify this parameter only when ProductForm is set to IntegrationForm.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>8ACU</para>
        /// </summary>
        [NameInMap("ReservedNodeSize")]
        [Validation(Required=false)]
        public string ReservedNodeSize { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the secondary vSwitch.</para>
        /// <remarks>
        /// <para>This parameter cannot be the same as the VSwitchId parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1aadw9k19x451gx****</para>
        /// </summary>
        [NameInMap("SecondaryVSwitchId")]
        [Validation(Required=false)]
        public string SecondaryVSwitchId { get; set; }

        /// <summary>
        /// <para>The ID of the secondary zone.</para>
        /// <remarks>
        /// <para>This parameter cannot be the same as the ZoneId parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing-h</para>
        /// </summary>
        [NameInMap("SecondaryZoneId")]
        [Validation(Required=false)]
        public string SecondaryZoneId { get; set; }

        /// <summary>
        /// <para>The number of shards. Specifies the number of shards for the instance after the migration.</para>
        /// <remarks>
        /// <para>Specify this parameter only when ProductForm is set to LegacyForm.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>128</para>
        /// </summary>
        [NameInMap("ShardNumber")]
        [Validation(Required=false)]
        public string ShardNumber { get; set; }

        /// <summary>
        /// <para>The reserved storage resources. Valid values: 0 ACU to 2064 ACU. The step size is equal to the number of ACUs specified by the StorageResourceSize parameter multiplied by 3 (default: 24 ACUs). 1 ACU is approximately equal to 1 core and 4 GB of memory.</para>
        /// <remarks>
        /// <para>You must include the unit when you specify this parameter. Specify this parameter only when ProductForm is set to LegacyForm.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>24ACU</para>
        /// </summary>
        [NameInMap("StorageResource")]
        [Validation(Required=false)]
        public string StorageResource { get; set; }

        /// <summary>
        /// <para>The node specifications for reserved storage resources. Valid values: 8 ACU, 12 ACU, and 16 ACU.</para>
        /// <remarks>
        /// <para>You must include the unit when you specify this parameter. Specify this parameter only when ProductForm is set to LegacyForm.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>8ACU</para>
        /// </summary>
        [NameInMap("StorageResourceSize")]
        [Validation(Required=false)]
        public string StorageResourceSize { get; set; }

    }

}
