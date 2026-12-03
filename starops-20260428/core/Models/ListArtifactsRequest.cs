// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListArtifactsRequest : TeaModel {
        /// <summary>
        /// <para>The artifact path.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>missions/mission-xxx/artifacts/2026-05/05-01/</para>
        /// </summary>
        [NameInMap("artifactPath")]
        [Validation(Required=false)]
        public string ArtifactPath { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Omit this parameter for the first query. To query the next page in the same directory, pass the <c>nextToken</c> value returned in the previous response as is.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agents/1234567890123456/test/home/starops/missions/mission-xxx/artifacts/2026-05/05-01/xxxx.md</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

    }

}
