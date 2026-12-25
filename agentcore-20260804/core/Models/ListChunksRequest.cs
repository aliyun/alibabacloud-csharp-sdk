// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListChunksRequest : TeaModel {
        /// <summary>
        /// <para>Optional. If specified, only chunks of the current published generation for this asset are queried. If omitted, the entire knowledge base is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asset-001</para>
        /// </summary>
        [NameInMap("assetId")]
        [Validation(Required=false)]
        public string AssetId { get; set; }

        /// <summary>
        /// <para>If omitted, all chunk types supported by the knowledge base are returned. For plain text knowledge bases, only TEXT is returned. Valid values: TEXT, IMAGE, AUDIO, and VIDEO. Keep this parameter unchanged during pagination.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IMAGE</para>
        /// </summary>
        [NameInMap("chunkType")]
        [Validation(Required=false)]
        public string ChunkType { get; set; }

        /// <summary>
        /// <para>Specifies whether to filter by enabled status. If set to true, only enabled chunks are queried. If set to false, only disabled chunks are queried. If omitted, chunks are not filtered by enabled status.</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>Filters chunks by content keywords. The maximum length is 1,024 characters. This parameter is allowed only when assetId is specified. Otherwise, an InvalidParameter error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product documentation</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>Valid values: 0 to 100. If this parameter is omitted or set to 0, the default value 20 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The nextToken returned in the previous response. It is bound to the tenant, workspace, knowledge base, filter conditions, and sorting order, and cannot be reused across different scopes. If assetId is specified, it is also bound to the current publish result. If the publish result changes, a VersionConflict (409) error is returned. Cross-asset pagination is sorted by assetId and chunkSeq, and a full-knowledge-base snapshot is not guaranteed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-next-token</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
