// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListKnowledgePointsRequest : TeaModel {
        /// <summary>
        /// <para>The stable ID of the target knowledge base. You can obtain this ID by calling ListKnowledgeBases.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678-1234-4234-8234-123456789abc</para>
        /// </summary>
        [NameInMap("KnowledgeBaseId")]
        [Validation(Required=false)]
        public string KnowledgeBaseId { get; set; }

        /// <summary>
        /// <para>The maximum number of knowledge points to return per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor. Do not specify this parameter for the first page. For subsequent pages, pass the NextToken value from the previous response as is, and keep the knowledge base, type, and page size unchanged. An empty cursor indicates the end of the list. If the current page is empty but the cursor is not empty, continue querying.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJvZmZzZXQiOjIwfQ</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The type of the knowledge point. GRAPH indicates a local graph entry, WIKI indicates a Wiki page, and KNOWLEDGE_CONTENT indicates knowledge content. If this parameter is omitted, all types are listed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>GRAPH</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
