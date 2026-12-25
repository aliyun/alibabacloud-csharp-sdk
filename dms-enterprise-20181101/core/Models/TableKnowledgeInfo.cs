// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class TableKnowledgeInfo : TeaModel {
        /// <summary>
        /// <para>The usage instructions for the table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Use order_id to locate orders when querying orders</para>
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
        /// <para>The column list information.</para>
        /// </summary>
        [NameInMap("ColumnList")]
        [Validation(Required=false)]
        public List<ColumnKnowledgeInfo> ColumnList { get; set; }

        /// <summary>
        /// <para>The table description in the table creation statement.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order table</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The knowledge level. It is used to distinguish the generation, confirmation, and lock statuses of the knowledge. A value greater than 3 indicates the locked status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public int? Level { get; set; }

        /// <summary>
        /// <para>The business description of the table, which can be edited by calling EditMetaKnowledgeAsset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Stores order business data</para>
        /// </summary>
        [NameInMap("Summary")]
        [Validation(Required=false)]
        public string Summary { get; set; }

        /// <summary>
        /// <para>The table name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>orders</para>
        /// </summary>
        [NameInMap("TableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

    }

}
