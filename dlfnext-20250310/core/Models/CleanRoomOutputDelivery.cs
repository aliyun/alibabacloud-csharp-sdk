// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomOutputDelivery : TeaModel {
        /// <summary>
        /// <para>结果表所在的创建者 DLF Paimon catalog ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>结果表所在的数据库名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cleanroom_outputs</para>
        /// </summary>
        [NameInMap("databaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>结果交付目标类型，当前取值：TABLE。</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("destinationType")]
        [Validation(Required=false)]
        public string DestinationType { get; set; }

        /// <summary>
        /// <para>交付结果表的表格式，当前固定为 PAIMON。</para>
        /// 
        /// <b>Example:</b>
        /// <para>PAIMON</para>
        /// </summary>
        [NameInMap("tableFormat")]
        [Validation(Required=false)]
        public string TableFormat { get; set; }

        /// <summary>
        /// <para>DLF 中已发布结果表的 tableId。</para>
        /// 
        /// <b>Example:</b>
        /// <para>tbl-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("tableId")]
        [Validation(Required=false)]
        public string TableId { get; set; }

        /// <summary>
        /// <para>实际创建的结果表名称（由逻辑输出表名附加本次运行 ID 后缀生成）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>overlap_summary_crr_123e4567e89b12d3a456426614174000</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

    }

}
