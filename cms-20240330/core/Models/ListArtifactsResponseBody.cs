// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListArtifactsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of artifacts returned by this query.</para>
        /// </summary>
        [NameInMap("artifacts")]
        [Validation(Required=false)]
        public List<ListArtifactsResponseBodyArtifacts> Artifacts { get; set; }
        public class ListArtifactsResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>Indicates whether the artifact entry is a directory.</para>
            /// </summary>
            [NameInMap("isDirectory")]
            [Validation(Required=false)]
            public bool? IsDirectory { get; set; }

            /// <summary>
            /// <para>The last modification time of the current artifact entry.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-04-30T16:03:54Z</para>
            /// </summary>
            [NameInMap("lastModified")]
            [Validation(Required=false)]
            public string LastModified { get; set; }

            /// <summary>
            /// <para>The path of the current artifact entry.</para>
            /// 
            /// <b>Example:</b>
            /// <para>missions/mission-report-demo/artifacts/summary.md</para>
            /// </summary>
            [NameInMap("path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>The size of the current artifact entry.</para>
            /// 
            /// <b>Example:</b>
            /// <para>21950</para>
            /// </summary>
            [NameInMap("size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of results used in this paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to query the next page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agents/1234567890123456/de-report-demo/home/starops/missions/mission-report-demo/artifacts/summary.md</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-1234567890AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
