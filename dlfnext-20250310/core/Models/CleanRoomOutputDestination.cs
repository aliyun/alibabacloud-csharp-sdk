// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomOutputDestination : TeaModel {
        /// <summary>
        /// <para>创建者账号下托管 Paimon catalog 的 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>创建者账号下目标 Paimon catalog 的名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod_paimon_catalog</para>
        /// </summary>
        [NameInMap("catalogName")]
        [Validation(Required=false)]
        public string CatalogName { get; set; }

        /// <summary>
        /// <para>目标 Paimon 数据库的 databaseId。</para>
        /// 
        /// <b>Example:</b>
        /// <para>db-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("databaseId")]
        [Validation(Required=false)]
        public string DatabaseId { get; set; }

        /// <summary>
        /// <para>目标 Paimon 数据库名称（位于创建者账号内且非 system 库）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cleanroom_outputs</para>
        /// </summary>
        [NameInMap("databaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>输出目标类型，当前取值：TABLE。</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("destinationType")]
        [Validation(Required=false)]
        public string DestinationType { get; set; }

        /// <summary>
        /// <para>结果表格式，当前固定为 PAIMON。</para>
        /// 
        /// <b>Example:</b>
        /// <para>PAIMON</para>
        /// </summary>
        [NameInMap("tableFormat")]
        [Validation(Required=false)]
        public string TableFormat { get; set; }

    }

}
