// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dts20200101.Models
{
    public class PreCheckCreateGadOrderRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the global active instance group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gad-bp1i99e8l7913****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The name of the primary database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo1</para>
        /// </summary>
        [NameInMap("MasterDatabaseName")]
        [Validation(Required=false)]
        public string MasterDatabaseName { get; set; }

        /// <summary>
        /// <para>The architecture type of the primary database. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: replica set</description></item>
        /// <item><description>2: sharded cluster</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MasterEngineArchType")]
        [Validation(Required=false)]
        public string MasterEngineArchType { get; set; }

        /// <summary>
        /// <para>The shard account of the primary database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dts_shard_user</para>
        /// </summary>
        [NameInMap("MasterShardAccountName")]
        [Validation(Required=false)]
        public string MasterShardAccountName { get; set; }

        /// <summary>
        /// <para>The password of the shard account for the primary database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DtsShard****2026</para>
        /// </summary>
        [NameInMap("MasterShardAccountPassword")]
        [Validation(Required=false)]
        public string MasterShardAccountPassword { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The region where the DTS instance resides. For more information, see <a href="https://help.aliyun.com/document_detail/141033.html">Supported regions</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource group ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfntftbiobqyky</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The name of the secondary database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo1</para>
        /// </summary>
        [NameInMap("SlaveDatabaseName")]
        [Validation(Required=false)]
        public string SlaveDatabaseName { get; set; }

        /// <summary>
        /// <para>The instance ID of the secondary database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rm-bp17562h64****</para>
        /// </summary>
        [NameInMap("SlaveDbInstanceId")]
        [Validation(Required=false)]
        public string SlaveDbInstanceId { get; set; }

        /// <summary>
        /// <para>The region of the secondary database instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("SlaveDbInstanceRegion")]
        [Validation(Required=false)]
        public string SlaveDbInstanceRegion { get; set; }

        /// <summary>
        /// <para>The architecture type of the secondary database engine.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SlaveEngineArchType")]
        [Validation(Required=false)]
        public string SlaveEngineArchType { get; set; }

    }

}
