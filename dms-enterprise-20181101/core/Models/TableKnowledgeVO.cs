// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class TableKnowledgeVO : TeaModel {
        /// <summary>
        /// <para>The creation time of the business knowledge. The format is yyyy-MM-dd HH:mm:ss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:00:00</para>
        /// </summary>
        [NameInMap("AssetCreatedGmt")]
        [Validation(Required=false)]
        public string AssetCreatedGmt { get; set; }

        /// <summary>
        /// <para>The business knowledge content of the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Stores orders and their associated business information</para>
        /// </summary>
        [NameInMap("AssetDescription")]
        [Validation(Required=false)]
        public string AssetDescription { get; set; }

        /// <summary>
        /// <para>The last modification time of the business knowledge. The format is yyyy-MM-dd HH:mm:ss.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:30:00</para>
        /// </summary>
        [NameInMap("AssetModifiedGmt")]
        [Validation(Required=false)]
        public string AssetModifiedGmt { get; set; }

        /// <summary>
        /// <para>The database ID in DMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>101</para>
        /// </summary>
        [NameInMap("DbId")]
        [Validation(Required=false)]
        public int? DbId { get; set; }

        /// <summary>
        /// <para>The database name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>business_db</para>
        /// </summary>
        [NameInMap("DbName")]
        [Validation(Required=false)]
        public string DbName { get; set; }

        /// <summary>
        /// <para>The database type. For example, mysql indicates MySQL.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mysql</para>
        /// </summary>
        [NameInMap("DbType")]
        [Validation(Required=false)]
        public string DbType { get; set; }

        /// <summary>
        /// <para>The table comment in the CREATE TABLE statement.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order table</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The environment type of the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>product</para>
        /// </summary>
        [NameInMap("EnvType")]
        [Validation(Required=false)]
        public string EnvType { get; set; }

        /// <summary>
        /// <para>The knowledge popularity level. A value of 0 indicates that no popularity score is available. Values from 1 to 5 indicate popularity levels from low to high.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("HotLevel")]
        [Validation(Required=false)]
        public int? HotLevel { get; set; }

        /// <summary>
        /// <para>The instance ID in DMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public int? InstanceId { get; set; }

        /// <summary>
        /// <para>The instance name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Business database instance</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The knowledge level. This parameter is used to distinguish the generation, confirmation, and lock statuses of the knowledge. A value greater than 3 indicates the locked status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public int? Level { get; set; }

        /// <summary>
        /// <para>The knowledge status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>to_completed: To be supplemented.</description></item>
        /// <item><description>to_verify: To be verified.</description></item>
        /// <item><description>verified: Verified.</description></item>
        /// <item><description>verify_failed: Verification failed.</description></item>
        /// <item><description>is_delete: Deleted.</description></item>
        /// <item><description>unlocked: Unlocked.</description></item>
        /// <item><description>locked: Locked.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>locked</para>
        /// </summary>
        [NameInMap("LevelType")]
        [Validation(Required=false)]
        public string LevelType { get; set; }

        /// <summary>
        /// <para>Specifies whether the table is a logical table. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The table is a logical table.</description></item>
        /// <item><description>false: The table is a physical table.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Logic")]
        [Validation(Required=false)]
        public bool? Logic { get; set; }

        /// <summary>
        /// <para>The number of rows in the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("NumRows")]
        [Validation(Required=false)]
        public long? NumRows { get; set; }

        /// <summary>
        /// <para>The schema name of the database.</para>
        /// 
        /// <b>Example:</b>
        /// <para>business_db</para>
        /// </summary>
        [NameInMap("SchemaName")]
        [Validation(Required=false)]
        public string SchemaName { get; set; }

        /// <summary>
        /// <para>The storage capacity of the table. Unit: MB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128</para>
        /// </summary>
        [NameInMap("Size")]
        [Validation(Required=false)]
        public long? Size { get; set; }

        /// <summary>
        /// <para>The summary of the business knowledge for the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order business data</para>
        /// </summary>
        [NameInMap("Summary")]
        [Validation(Required=false)]
        public string Summary { get; set; }

        /// <summary>
        /// <para>The table ID in DMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("TableId")]
        [Validation(Required=false)]
        public long? TableId { get; set; }

        /// <summary>
        /// <para>The table name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("TableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

        /// <summary>
        /// <para>The business title of the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order information</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
