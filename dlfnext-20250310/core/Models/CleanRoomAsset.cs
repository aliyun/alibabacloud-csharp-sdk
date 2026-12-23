// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAsset : TeaModel {
        /// <summary>
        /// <para>资产在 Clean Room 内的别名，在同一参与方内唯一，匹配 [a-z][a-z0-9_]{0,63}。</para>
        /// 
        /// <b>Example:</b>
        /// <para>users</para>
        /// </summary>
        [NameInMap("alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>是否授权源表全部列（true 表示全部列，false 表示仅授权指定列子集）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("allColumns")]
        [Validation(Required=false)]
        public bool? AllColumns { get; set; }

        /// <summary>
        /// <para>资产唯一标识，由服务端生成，格式为 crd- 加 UUID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>crd-123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("assetId")]
        [Validation(Required=false)]
        public string AssetId { get; set; }

        /// <summary>
        /// <para>资产对象类型，当前取值：TABLE。</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("assetType")]
        [Validation(Required=false)]
        public string AssetType { get; set; }

        /// <summary>
        /// <para>资产可见范围版本号，从 1 开始，每次变更可见列或源表 schema 后递增；修改资产可见列时需传入该值作为乐观锁。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("assetVersion")]
        [Validation(Required=false)]
        public int? AssetVersion { get; set; }

        /// <summary>
        /// <para>资产所属 Clean Room 的 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cr-123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("cleanRoomId")]
        [Validation(Required=false)]
        public string CleanRoomId { get; set; }

        /// <summary>
        /// <para>授权给 Clean Room 可见的列名称与数据类型列表。</para>
        /// </summary>
        [NameInMap("columns")]
        [Validation(Required=false)]
        public List<CleanRoomAssetColumn> Columns { get; set; }

        /// <summary>
        /// <para>资产注册时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>注册该资产的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("createdBy")]
        [Validation(Required=false)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// <para>资产的数据等级，当前取值：L1。</para>
        /// 
        /// <b>Example:</b>
        /// <para>L1</para>
        /// </summary>
        [NameInMap("dataLevel")]
        [Validation(Required=false)]
        public string DataLevel { get; set; }

        /// <summary>
        /// <para>注册该资产的参与方别名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a</para>
        /// </summary>
        [NameInMap("ownerAlias")]
        [Validation(Required=false)]
        public string OwnerAlias { get; set; }

        /// <summary>
        /// <para>源表所属 DLF Paimon catalog ID，仅对资产所有方返回，对其他参与方隐藏。</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("sourceCatalogId")]
        [Validation(Required=false)]
        public string SourceCatalogId { get; set; }

        /// <summary>
        /// <para>源表所属数据库名称，仅对资产所有方返回，对其他参与方隐藏。</para>
        /// 
        /// <b>Example:</b>
        /// <para>analytics_db</para>
        /// </summary>
        [NameInMap("sourceDatabaseName")]
        [Validation(Required=false)]
        public string SourceDatabaseName { get; set; }

        /// <summary>
        /// <para>源表名称，仅对资产所有方返回，对其他参与方隐藏。</para>
        /// 
        /// <b>Example:</b>
        /// <para>user_profiles</para>
        /// </summary>
        [NameInMap("sourceTableName")]
        [Validation(Required=false)]
        public string SourceTableName { get; set; }

        /// <summary>
        /// <para>资产当前状态，取值：ACTIVE。</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACTIVE</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>资产最近一次更新时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735693200000</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

        /// <summary>
        /// <para>最近一次更新该资产的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("updatedBy")]
        [Validation(Required=false)]
        public string UpdatedBy { get; set; }

    }

}
