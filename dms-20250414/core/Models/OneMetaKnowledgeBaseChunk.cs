// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class OneMetaKnowledgeBaseChunk : TeaModel {
        /// <summary>
        /// <para>The time when the chunk was last modified.</para>
        /// </summary>
        [NameInMap("ChunkMtime")]
        [Validation(Required=false)]
        public string ChunkMtime { get; set; }

        /// <summary>
        /// <para>The title of the chunk.</para>
        /// </summary>
        [NameInMap("ChunkTitle")]
        [Validation(Required=false)]
        public string ChunkTitle { get; set; }

        /// <summary>
        /// <para>The content of the chunk.</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The name of the document.</para>
        /// </summary>
        [NameInMap("DocName")]
        [Validation(Required=false)]
        public string DocName { get; set; }

        /// <summary>
        /// <para>The unique identifier for the chunk.</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

    }

}
