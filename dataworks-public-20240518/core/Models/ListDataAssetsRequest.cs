// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListDataAssetsRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the asset domain.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1001</para>
        /// </summary>
        [NameInMap("AssetDomainId")]
        [Validation(Required=false)]
        public long? AssetDomainId { get; set; }

        /// <summary>
        /// <para>The ID of the asset category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cate-xxxxxxxx</para>
        /// </summary>
        [NameInMap("CategoryUuid")]
        [Validation(Required=false)]
        public string CategoryUuid { get; set; }

        /// <summary>
        /// <para>The list of unique IDs of the data assets.</para>
        /// </summary>
        [NameInMap("DataAssetIds")]
        [Validation(Required=false)]
        public List<string> DataAssetIds { get; set; }

        /// <summary>
        /// <para>The data asset type.</para>
        /// <list type="bullet">
        /// <item><description>DataWorks table (<c>ACS::DataWorks::Table</c>)</description></item>
        /// <item><description>DataWorks scheduled task (<c>ACS::DataWorks::Task</c>)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ACS::DataWorks::Task</para>
        /// </summary>
        [NameInMap("DataAssetType")]
        [Validation(Required=false)]
        public string DataAssetType { get; set; }

        /// <summary>
        /// <para>The workspace environment to which the data asset belongs. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Dev: development environment.</description></item>
        /// <item><description>Prod: production environment.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Prod</para>
        /// </summary>
        [NameInMap("EnvType")]
        [Validation(Required=false)]
        public string EnvType { get; set; }

        /// <summary>
        /// <para>The name of the asset. Fuzzy search by name is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Asset domain name</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The page number. Page numbers start at 1. The default value is 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the workspace.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The tags used to filter data assets.</para>
        /// <list type="bullet">
        /// <item><description>If you specify multiple tags, a data asset is returned if it has any of them. For example, <c>[&quot;key1:v1&quot;, &quot;key2:v1&quot;, &quot;key3:v1&quot;]</c> matches assets that have at least one of these three tags.</description></item>
        /// <item><description>If you omit this parameter or leave it empty, the results are not filtered by tag.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<ListDataAssetsRequestTags> Tags { get; set; }
        public class ListDataAssetsRequestTags : TeaModel {
            /// <summary>
            /// <para>The custom tag key.</para>
            /// <para>The key can be up to 64 characters long and cannot start with <c>dw:</c>. It can contain only Chinese characters, English letters, digits, and the following special characters: <c>-@#*&lt;&gt;|[]()+=&amp;%$!~</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>key</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>value</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
