// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEventMetaCacheValuesRequest : TeaModel {
        /// <summary>
        /// <para>The metadata field type to query. Valid values: <c>label</c>, <c>annotation</c>, and <c>resource.tag</c>. Default value: <c>label</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>label</para>
        /// </summary>
        [NameInMap("fieldType")]
        [Validation(Required=false)]
        public string FieldType { get; set; }

        /// <summary>
        /// <para>The metadata key name for which to query the value list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>_cms_rule_id</para>
        /// </summary>
        [NameInMap("key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>The keyword used for fuzzy matching of metadata values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rule-abc</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return for a single request. Valid values: 1 to 200. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Do not specify this parameter for the first request. To query subsequent pages, specify the nextToken value returned in the previous response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJ0eXBlIjoiZ3JvdXBieSIsImN1cnNvciI6InJ1bGUteHl6LTQ1NiJ9</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The workspace ID. If this parameter is not specified, the query is performed across workspaces.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-cn-hangzhou-278432</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
