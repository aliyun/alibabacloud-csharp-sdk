// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RetrieveKnowledgePointsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The graph objects to focus the search on. You can specify up to 2 unique objects. The objects must be within the current authorized search scope and do not expand permissions.</para>
        /// </summary>
        [NameInMap("FocusObjects")]
        [Validation(Required=false)]
        public string FocusObjectsShrink { get; set; }

        /// <summary>
        /// <para>The list of knowledge base IDs to restrict the search. You can specify 1 to 50 unique IDs. If this parameter is omitted, knowledge bases are discovered within the authorization scope of the current caller. If knowledge bases are explicitly specified, access permissions are checked for each one. If the caller lacks permissions for any specified knowledge base, the entire request fails.</para>
        /// </summary>
        [NameInMap("KnowledgeBaseIds")]
        [Validation(Required=false)]
        public string KnowledgeBaseIdsShrink { get; set; }

        /// <summary>
        /// <para>The knowledge point types to restrict the search. You can specify 1 to 3 unique types: GRAPH (knowledge graph), WIKI (wiki page), and KNOWLEDGE_CONTENT (knowledge content). If this parameter is omitted, no type filtering is applied. If FocusObjects is specified, the type list must include GRAPH. If no relevant hits are found for a specified type, no results of that type are returned.</para>
        /// </summary>
        [NameInMap("KnowledgePointTypes")]
        [Validation(Required=false)]
        public string KnowledgePointTypesShrink { get; set; }

        /// <summary>
        /// <para>The maximum number of hits across all knowledge bases combined. Default value: 10. Valid values: 1 to 50. This is not a quota per knowledge base, nor is it a page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The natural language question. The value cannot be empty after leading and trailing whitespace is removed and can contain up to 256 Unicode code points.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>How is sales revenue calculated, and which tables does it come from?</para>
        /// </summary>
        [NameInMap("Query")]
        [Validation(Required=false)]
        public string Query { get; set; }

    }

}
