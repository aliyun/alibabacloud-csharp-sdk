// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAssetSpec : TeaModel {
        /// <summary>
        /// <para>The alias of the asset in the Clean Room. The alias must be unique within the same participant and match the regular expression [a-z][a-z0-9_]{0,63}.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>users</para>
        /// </summary>
        [NameInMap("alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>Specifies whether to authorize all columns of the source table. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Authorizes all columns. The columns parameter must be empty.</description></item>
        /// <item><description>false: Authorizes only the columns specified by the columns parameter.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("allColumns")]
        [Validation(Required=false)]
        public bool? AllColumns { get; set; }

        /// <summary>
        /// <para>The object type of the asset to register. Currently, only TABLE is supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TABLE</para>
        /// </summary>
        [NameInMap("assetType")]
        [Validation(Required=false)]
        public string AssetType { get; set; }

        /// <summary>
        /// <para>The ID of the DLF Paimon catalog where the source table resides. The catalog must belong to the caller&quot;s account, be in the RUNNING state, and be a non-shared Paimon catalog.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>The subset of column names authorized to be visible in the Clean Room. This parameter must be omitted or left empty when allColumns is set to true, and must not be empty when allColumns is set to false. If both allColumns and columns are omitted, all columns are authorized by default.</para>
        /// </summary>
        [NameInMap("columns")]
        [Validation(Required=false)]
        public List<string> Columns { get; set; }

        /// <summary>
        /// <para>The data security level of the asset. Currently, only L1 is supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>L1</para>
        /// </summary>
        [NameInMap("dataLevel")]
        [Validation(Required=false)]
        public string DataLevel { get; set; }

        /// <summary>
        /// <para>The name of the database where the source table resides.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>analytics_db</para>
        /// </summary>
        [NameInMap("databaseName")]
        [Validation(Required=false)]
        public string DatabaseName { get; set; }

        /// <summary>
        /// <para>The name of the source managed Paimon table. External tables, branch tables, SSE-KMS encrypted tables, and tables containing BLOB columns are not supported. The caller must have the SELECT permission on the table.</para>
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
