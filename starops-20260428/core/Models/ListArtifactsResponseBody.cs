// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListArtifactsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of artifacts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;path&quot;:&quot;reports/summary.pdf&quot;,&quot;size&quot;:1024,&quot;lastModified&quot;:&quot;2026-05-25T08:00:00Z&quot;,&quot;isDirectory&quot;:false}]</para>
        /// </summary>
        [NameInMap("artifacts")]
        [Validation(Required=false)]
        public List<ListArtifactsResponseBodyArtifacts> Artifacts { get; set; }
        public class ListArtifactsResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>Specifies whether the artifact is a directory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("isDirectory")]
            [Validation(Required=false)]
            public bool? IsDirectory { get; set; }

            /// <summary>
            /// <para>The last modified time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-04-30T16:03:54Z</para>
            /// </summary>
            [NameInMap("lastModified")]
            [Validation(Required=false)]
            public string LastModified { get; set; }

            /// <summary>
            /// <para>The path.</para>
            /// 
            /// <b>Example:</b>
            /// <para>missions/mission-xxx/artifacts/2026-05/05-01/xxxx.md</para>
            /// </summary>
            [NameInMap("path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>The size.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21950</para>
            /// </summary>
            [NameInMap("size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

        }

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
        /// <para>The pagination token for the next page. An empty string indicates that no more results are available. To query the next page, pass this value as is in the request for the same directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agents/1234567890123456/test/home/starops/missions/mission-xxx/artifacts/2026-05/05-01/xxxx.md</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8FDE2569-626B-5176-9844-28877A*****</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
