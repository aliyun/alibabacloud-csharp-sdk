// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class ColumnKnowledgeInfo : TeaModel {
        /// <summary>
        /// <para>The business knowledge content of the field, which can be edited by calling EditMetaKnowledgeAsset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Uniquely identifies an order</para>
        /// </summary>
        [NameInMap("AssetDescription")]
        [Validation(Required=false)]
        public string AssetDescription { get; set; }

        /// <summary>
        /// <para>The time when the business knowledge was last modified, in the yyyy-MM-dd HH:mm:ss format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-22 10:30:00</para>
        /// </summary>
        [NameInMap("AssetModifiedGmt")]
        [Validation(Required=false)]
        public string AssetModifiedGmt { get; set; }

        /// <summary>
        /// <para>The name of the field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order_id</para>
        /// </summary>
        [NameInMap("ColumnName")]
        [Validation(Required=false)]
        public string ColumnName { get; set; }

        /// <summary>
        /// <para>The data type of the field, including its length or precision.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bigint</para>
        /// </summary>
        [NameInMap("ColumnType")]
        [Validation(Required=false)]
        public string ColumnType { get; set; }

        /// <summary>
        /// <para>The field description in the table creation statement.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Order ID</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The knowledge level, which is used to distinguish the generation, confirmation, and lock statuses of the knowledge. A value greater than 3 indicates the locked status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public int? Level { get; set; }

        /// <summary>
        /// <para>The ordinal position of the field in the table definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Position")]
        [Validation(Required=false)]
        public int? Position { get; set; }

    }

}
