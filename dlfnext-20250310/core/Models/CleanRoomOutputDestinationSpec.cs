// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomOutputDestinationSpec : TeaModel {
        /// <summary>
        /// <para>创建者账号下的非共享托管 Paimon catalog ID（最长 64 个字符；destinationType 为 TABLE 时必填）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>目标 Paimon catalog 中已存在的非 system 数据库名称（最长 128 个字符；destinationType 为 TABLE 时必填）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cleanroom_outputs</para>
        /// </summary>
        [NameInMap("databaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>输出目标类型，当前仅支持 TABLE。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("destinationType")]
        [Validation(Required=false)]
        public string DestinationType { get; set; }

        /// <summary>
        /// <para>目标表格式（可选），仅支持 PAIMON，省略时默认为 PAIMON。</para>
        /// 
        /// <b>Example:</b>
        /// <para>PAIMON</para>
        /// </summary>
        [NameInMap("tableFormat")]
        [Validation(Required=false)]
        public string TableFormat { get; set; }

    }

}
