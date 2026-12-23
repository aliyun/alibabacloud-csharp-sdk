// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAssetSpec : TeaModel {
        /// <summary>
        /// <para>资产在 Clean Room 内的别名，在同一参与方内唯一，匹配 [a-z][a-z0-9_]{0,63}。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>users</para>
        /// </summary>
        [NameInMap("alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>显式指定是否授权源表全部列（true 表示全部列且 columns 必须为空；false 表示仅授权 columns 指定的列）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("allColumns")]
        [Validation(Required=false)]
        public bool? AllColumns { get; set; }

        /// <summary>
        /// <para>要注册的资产对象类型，当前仅支持 TABLE。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("assetType")]
        [Validation(Required=false)]
        public string AssetType { get; set; }

        /// <summary>
        /// <para>源表所在的 DLF Paimon catalog ID，必须属于调用方账号且处于 RUNNING 状态的非共享 Paimon catalog。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>授权给 Clean Room 可见的列名子集。传入 allColumns=true 时必须省略或为空；传入 allColumns=false 时必须非空；省略 allColumns 且省略 columns 时默认授权全部列。</para>
        /// </summary>
        [NameInMap("columns")]
        [Validation(Required=false)]
        public List<string> Columns { get; set; }

        /// <summary>
        /// <para>资产的数据等级，当前仅支持 L1。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>L1</para>
        /// </summary>
        [NameInMap("dataLevel")]
        [Validation(Required=false)]
        public string DataLevel { get; set; }

        /// <summary>
        /// <para>源表所在的数据库名称。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>analytics_db</para>
        /// </summary>
        [NameInMap("databaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>源托管 Paimon 表名称（不支持外表、分支表、SSE-KMS 加密表及含 BLOB 列的表；调用方须具备该表的 SELECT 权限）。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user_profiles</para>
        /// </summary>
        [NameInMap("tableName")]
        [Validation(Required=false)]
        public string TableName { get; set; }

    }

}
