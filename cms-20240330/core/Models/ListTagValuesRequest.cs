// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListTagValuesRequest : TeaModel {
        /// <summary>
        /// <para>The tag category used for filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>all: All tags.</description></item>
        /// <item><description>custom: Custom tags.</description></item>
        /// <item><description>system: System tags.
        /// Default value: all.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>custom</para>
        /// </summary>
        [NameInMap("category")]
        [Validation(Required=false)]
        public string Category { get; set; }

        /// <summary>
        /// <para>The tag key for which to list values.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>env</para>
        /// </summary>
        [NameInMap("key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>The maximum number of tag values to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. This parameter is optional for the first query. To query the next page, pass the nextToken value from the previous response as is, and keep the resourceType, key, and category parameters unchanged.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cGFnaW5hdGlvbi10b2tlbi1mb3JtYXQtZXhhbXBsZS1vbmx5</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The resource type for which to query tag values, such as Workspace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Workspace</para>
        /// </summary>
        [NameInMap("resourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
