// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ColumnKnowledgeVO : TeaModel {
        /// <summary>
        /// <para>The business knowledge content of the column.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Uniquely identifies an order</para>
        /// </summary>
        [NameInMap("AssetDescription")]
        [Validation(Required=false)]
        public string AssetDescription { get; set; }

        /// <summary>
        /// <para>The last modification time of the business knowledge, in the yyyy-MM-dd HH:mm:ss format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:30:00</para>
        /// </summary>
        [NameInMap("AssetModifiedGmt")]
        [Validation(Required=false)]
        public string AssetModifiedGmt { get; set; }

        /// <summary>
        /// <para>Specifies whether the column is auto-incremented. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The column is auto-incremented.</description></item>
        /// <item><description>false: The column is not auto-incremented.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("AutoIncrement")]
        [Validation(Required=false)]
        public bool? AutoIncrement { get; set; }

        /// <summary>
        /// <para>The ID of the column in DMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("ColumnId")]
        [Validation(Required=false)]
        public long? ColumnId { get; set; }

        /// <summary>
        /// <para>The key type of the column. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PRIMARY: Primary key.</description></item>
        /// <item><description>UNIQUE: Unique key.</description></item>
        /// <item><description>INDEX: Index column.</description></item>
        /// <item><description>FOREIGN: Foreign key.
        /// If the column has multiple key attributes, the value is returned based on the preceding priority order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PRIMARY</para>
        /// </summary>
        [NameInMap("ColumnKeyType")]
        [Validation(Required=false)]
        public string ColumnKeyType { get; set; }

        /// <summary>
        /// <para>The name of the column.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order_id</para>
        /// </summary>
        [NameInMap("ColumnName")]
        [Validation(Required=false)]
        public string ColumnName { get; set; }

        /// <summary>
        /// <para>The data type of the column, including the length or precision of the type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bigint</para>
        /// </summary>
        [NameInMap("ColumnType")]
        [Validation(Required=false)]
        public string ColumnType { get; set; }

        /// <summary>
        /// <para>The column comment in the table creation statement.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order number</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The knowledge popularity level. A value of 0 indicates no popularity score. Values from 1 to 5 indicate popularity levels from low to high.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("HotLevel")]
        [Validation(Required=false)]
        public int? HotLevel { get; set; }

        /// <summary>
        /// <para>The knowledge level. This level is used to distinguish the generation, confirmation, and lock statuses of the knowledge. A value greater than 3 indicates the locked status.</para>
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
        /// <item><description>to_completed: Pending completion.</description></item>
        /// <item><description>to_verify: Pending verification.</description></item>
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
        /// <para>Specifies whether the column allows null values. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Null values are allowed.</description></item>
        /// <item><description>false: Null values are not allowed.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Nullable")]
        [Validation(Required=false)]
        public bool? Nullable { get; set; }

        /// <summary>
        /// <para>Specifies whether the current user has plaintext access permissions for the column. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Plaintext access is allowed.</description></item>
        /// <item><description>false: Plaintext access is not allowed.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Plain")]
        [Validation(Required=false)]
        public bool? Plain { get; set; }

        /// <summary>
        /// <para>The ordinal position of the column in the table definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Position")]
        [Validation(Required=false)]
        public int? Position { get; set; }

        /// <summary>
        /// <para>The security level of the column. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>UNKNOWN: Unknown.</description></item>
        /// <item><description>INNER: Internal.</description></item>
        /// <item><description>SENSITIVE: Sensitive.</description></item>
        /// <item><description>CONFIDENTIAL: Confidential.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>INNER</para>
        /// </summary>
        [NameInMap("SecurityLevel")]
        [Validation(Required=false)]
        public string SecurityLevel { get; set; }

        /// <summary>
        /// <para>The ID of the table in DMS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("TableId")]
        [Validation(Required=false)]
        public long? TableId { get; set; }

        /// <summary>
        /// <para>The Chinese business name of the column.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order number</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The sensitivity level identifier of the column configured by the tenant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>S1</para>
        /// </summary>
        [NameInMap("UserSensitivityLevel")]
        [Validation(Required=false)]
        public string UserSensitivityLevel { get; set; }

    }

}
