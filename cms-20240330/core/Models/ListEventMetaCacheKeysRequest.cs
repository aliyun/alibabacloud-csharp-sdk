// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEventMetaCacheKeysRequest : TeaModel {
        /// <summary>
        /// <para>The type of the event metadata field to query. Valid values: <c>label</c> (label, default), <c>annotation</c> (annotation), and <c>resource.tag</c> (resource tag).</para>
        /// 
        /// <b>Example:</b>
        /// <para>label</para>
        /// </summary>
        [NameInMap("fieldType")]
        [Validation(Required=false)]
        public string FieldType { get; set; }

        /// <summary>
        /// <para>The keyword used for fuzzy matching of key names. If omitted, key names that meet other filter conditions are returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>_cms_rule</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of key names to return per page. Valid values: 1 to 200. Default value: 100. If a value greater than 200 is specified, it is treated as 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Omit this parameter for the first query. To query the next page, keep the filter conditions consistent and pass the nextToken value from the previous response exactly as it was returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ0eXBlIjoiZ3JvdXBieSIsImN1cnNvciI6Il9jbXNfcnVsZV9uYW1lIn0</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the workspace to query. If omitted, the query spans across workspaces within the current query scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-cn-hangzhou-278432</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
