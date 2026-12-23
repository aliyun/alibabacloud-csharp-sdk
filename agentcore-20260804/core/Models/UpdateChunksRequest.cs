// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateChunksRequest : TeaModel {
        /// <summary>
        /// <para>A maximum of 100 items within the same asset.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateChunksRequestBody Body { get; set; }
        public class UpdateChunksRequestBody : TeaModel {
            /// <summary>
            /// <para>The list of chunks. 1 to 100 items are supported, and chunkSeq must be unique. All tokens are validated and write targets are fixed based on the published results read at the start of the request.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("chunks")]
            [Validation(Required=false)]
            public List<UpdateChunksRequestBodyChunks> Chunks { get; set; }
            public class UpdateChunksRequestBodyChunks : TeaModel {
                /// <summary>
                /// <para>The logical sequence number of the chunk within the asset, starting from 1. This number must be returned together with the chunkToken of the item.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("chunkSeq")]
                [Validation(Required=false)]
                public int? ChunkSeq { get; set; }

                /// <summary>
                /// <para>The chunk token returned by the query. Pass this value back as is. If the token has expired at the start of the request, Chunk.VersionConflict is returned.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ct-0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
                /// </summary>
                [NameInMap("chunkToken")]
                [Validation(Required=false)]
                public string ChunkToken { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the chunk. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>true: Enabled.</description></item>
                /// <item><description>false: Disabled.
                /// Only the published results determined at the start of the request are modified. Indexes are synchronized asynchronously, and retrieval may experience brief delays.</description></item>
                /// </list>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

            }

        }

    }

}
