// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListDataSourcesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The environment type of the data source. Valid values:</para>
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
        /// <para>The name of the data source. Fuzzy match is supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The sort order of the data sources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Desc: descending order.</description></item>
        /// <item><description>Asc: ascending order.</description></item>
        /// </list>
        /// <para>Default value: Desc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Desc</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The page number. Default value: 1.</para>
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
        /// <para>The ID of the DataWorks workspace. You can log on to the <a href="https://workbench.data.aliyun.com/console">DataWorks console</a> and go to the Workspace Management page to obtain the workspace ID.</para>
        /// <para>This parameter specifies the DataWorks workspace for the current API call.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>17820</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

        /// <summary>
        /// <para>The field by which to sort the data sources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CreateTime: sort by creation time.</description></item>
        /// <item><description>Id: sort by data source ID.</description></item>
        /// <item><description>Name: sort by data source name.</description></item>
        /// </list>
        /// <para>Default value: CreateTime.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CreateTime</para>
        /// </summary>
        [NameInMap("SortBy")]
        [Validation(Required=false)]
        public string SortBy { get; set; }

        /// <summary>
        /// <para>The tags of the data sources. You can filter data sources by tag.</para>
        /// <list type="bullet">
        /// <item><description>Multiple values are connected by the AND operator. For example, if you specify <c>[&quot;tag1&quot;, &quot;tag2&quot;, &quot;tag3&quot;]</c>, the system queries data sources that have all three tags.</description></item>
        /// <item><description>If you do not specify this parameter or leave it empty, no tag filtering is applied. You can specify up to 10 tags.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;tag1&quot;, &quot;tag2&quot;, &quot;tag3&quot;]</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>The types of the data sources used to filter the query results. You can specify multiple types.</para>
        /// </summary>
        [NameInMap("Types")]
        [Validation(Required=false)]
        public string TypesShrink { get; set; }

    }

}
