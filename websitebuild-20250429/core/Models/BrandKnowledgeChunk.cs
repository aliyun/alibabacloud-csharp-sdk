// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class BrandKnowledgeChunk : TeaModel {
        /// <summary>
        /// <para>The knowledge base chunk ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>chunk_example001</para>
        /// </summary>
        [NameInMap("ChunkId")]
        [Validation(Required=false)]
        public string ChunkId { get; set; }

        /// <summary>
        /// <para>The extracted or parsed content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sample Technology provides enterprise software services</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The hierarchical title of the chunk in the original document.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Products and services</para>
        /// </summary>
        [NameInMap("HierarchicalTitle")]
        [Validation(Required=false)]
        public string HierarchicalTitle { get; set; }

        /// <summary>
        /// <para>The page number of the chunk in the source document.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

    }

}
