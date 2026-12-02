// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class ListChunksRequest : TeaModel {
        /// <summary>
        /// <para>Optional. If specified, only chunks in the current published generation of this asset are queried. If omitted, the entire knowledge base is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asset-001</para>
        /// </summary>
        [NameInMap("assetId")]
        [Validation(Required=false)]
        public string AssetId { get; set; }

        /// <summary>
        /// <para>Specifies whether to filter chunks by enabling status. A value of true queries only enabled chunks. A value of false queries only disabled chunks. If omitted, chunks are not filtered by enabling status.</para>
        /// </summary>
        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>Filters chunks by content keyword. The maximum length is 1,024 characters. This parameter is allowed only when assetId is specified. Otherwise, an InvalidParameter error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Product documentation</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The maximum number of records per page. Valid values: 0 to 100. If omitted or set to 0, the default value 20 is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The next token returned in the previous response. The token is bound to the tenant, workspace, knowledge base, filter conditions, and sort order, and cannot be reused across different scopes. If assetId is specified, the token is also bound to the current publish result. If the publish result changes, a VersionConflict (409) error is returned. Cross-asset pagination is sorted by assetId and chunkSeq, and a full-base snapshot is not guaranteed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-next-token</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
