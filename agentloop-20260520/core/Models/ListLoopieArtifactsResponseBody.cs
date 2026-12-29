// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListLoopieArtifactsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of files and subdirectories in the current directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;path&quot;:&quot;threads/thread-abc123/report.md&quot;,&quot;size&quot;:2048,&quot;lastModified&quot;:&quot;2026-12-01T08:05:00Z&quot;,&quot;isDirectory&quot;:false}]</para>
        /// </summary>
        [NameInMap("artifacts")]
        [Validation(Required=false)]
        public List<ListLoopieArtifactsResponseBodyArtifacts> Artifacts { get; set; }
        public class ListLoopieArtifactsResponseBodyArtifacts : TeaModel {
            /// <summary>
            /// <para>Indicates whether the item is a directory. A value of true indicates a directory, and a value of false indicates a file.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("isDirectory")]
            [Validation(Required=false)]
            public bool? IsDirectory { get; set; }

            /// <summary>
            /// <para>The last modified time of the file. An empty string may be returned for a directory.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-01T08:05:00Z</para>
            /// </summary>
            [NameInMap("lastModified")]
            [Validation(Required=false)]
            public string LastModified { get; set; }

            /// <summary>
            /// <para>The relative path of the file or directory. When downloading a file, pass the file path as the artifactPath parameter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>threads/thread-abc123/report.md</para>
            /// </summary>
            [NameInMap("path")]
            [Validation(Required=false)]
            public string Path { get; set; }

            /// <summary>
            /// <para>The size of the file, in bytes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2048</para>
            /// </summary>
            [NameInMap("size")]
            [Validation(Required=false)]
            public long? Size { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of files and directories to return per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next page. If this parameter is not returned or is empty, it indicates that the last page is reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>token-example-002</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
