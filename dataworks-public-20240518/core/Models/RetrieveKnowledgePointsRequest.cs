// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RetrieveKnowledgePointsRequest : TeaModel {
        /// <summary>
        /// <para>The graph objects to focus the search on. You can specify up to 2 unique objects. The objects must be within the current authorized search scope and do not expand permissions.</para>
        /// </summary>
        [NameInMap("FocusObjects")]
        [Validation(Required=false)]
        public List<RetrieveKnowledgePointsRequestFocusObjects> FocusObjects { get; set; }
        public class RetrieveKnowledgePointsRequestFocusObjects : TeaModel {
            /// <summary>
            /// <para>The ID used to locate the knowledge point. Copy it exactly as shown in the search results and use it with the associated <c>KnowledgeBaseId</c> and <c>Type</c>. Do not parse or convert it.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>node-sales</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The ID of the knowledge base that contains the knowledge point. Use it with <c>Type</c> and <c>Id</c> to locate the knowledge point.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345678-1234-4234-8234-123456789abc</para>
            /// </summary>
            [NameInMap("KnowledgeBaseId")]
            [Validation(Required=false)]
            public string KnowledgeBaseId { get; set; }

            /// <summary>
            /// <para>The category used to read the knowledge point. Use <c>GRAPH</c> for current focus objects and graph nodes.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>GRAPH</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

        /// <summary>
        /// <para>The list of knowledge base IDs to search. Specify 1 to 50 unique IDs. If omitted, the service discovers knowledge bases that the caller is authorized to access. If specified, the service checks access to each knowledge base. The entire request fails if the caller lacks access to any of them.</para>
        /// </summary>
        [NameInMap("KnowledgeBaseIds")]
        [Validation(Required=false)]
        public List<string> KnowledgeBaseIds { get; set; }

        /// <summary>
        /// <para>The types of knowledge points to include in the search. Specify 1 to 3 distinct types: <c>GRAPH</c> (knowledge graph), <c>WIKI</c> (wiki page), or <c>KNOWLEDGE_CONTENT</c> (knowledge content). If omitted, no type filter is applied. If you specify <c>FocusObjects</c>, the list must include <c>GRAPH</c>. The service returns results for a selected type only if it finds relevant matches of that type.</para>
        /// </summary>
        [NameInMap("KnowledgePointTypes")]
        [Validation(Required=false)]
        public List<string> KnowledgePointTypes { get; set; }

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
        /// <para>The natural language question. After trimming leading and trailing whitespace, the question must be non-empty and contain no more than 256 Unicode code points.</para>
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
