// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetAgentSessionArtifactMetaResponseBody : TeaModel {
        /// <summary>
        /// <para>The JSON-RPC response result.</para>
        /// </summary>
        [NameInMap("JsonRpcResponse")]
        [Validation(Required=false)]
        public GetAgentSessionArtifactMetaResponseBodyJsonRpcResponse JsonRpcResponse { get; set; }
        public class GetAgentSessionArtifactMetaResponseBodyJsonRpcResponse : TeaModel {
            /// <summary>
            /// <para>The ID provided by the requester. This value is returned as-is.</para>
            /// 
            /// <b>Example:</b>
            /// <para>300010555</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The JSON-RPC version. Fixed at 2.0.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2.0</para>
            /// </summary>
            [NameInMap("Jsonrpc")]
            [Validation(Required=false)]
            public string Jsonrpc { get; set; }

            /// <summary>
            /// <para>The metadata of the model artifact.</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public GetAgentSessionArtifactMetaResponseBodyJsonRpcResponseResult Result { get; set; }
            public class GetAgentSessionArtifactMetaResponseBodyJsonRpcResponseResult : TeaModel {
                /// <summary>
                /// <para>The artifact content.</para>
                /// 
                /// <b>Example:</b>
                /// <para>This is md content</para>
                /// </summary>
                [NameInMap("ArtifactContent")]
                [Validation(Required=false)]
                public string ArtifactContent { get; set; }

                /// <summary>
                /// <para>The artifact ID, which is consistent with the artifact ID returned by ListAgentSessionArtifacts.</para>
                /// 
                /// <b>Example:</b>
                /// <para>artifact-example-id</para>
                /// </summary>
                [NameInMap("ArtifactId")]
                [Validation(Required=false)]
                public string ArtifactId { get; set; }

                /// <summary>
                /// <para>The artifact name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mock_report.md</para>
                /// </summary>
                [NameInMap("ArtifactName")]
                [Validation(Required=false)]
                public string ArtifactName { get; set; }

                /// <summary>
                /// <para>The artifact path.</para>
                /// 
                /// <b>Example:</b>
                /// <para>mock/mock_report.md</para>
                /// </summary>
                [NameInMap("ArtifactPath")]
                [Validation(Required=false)]
                public string ArtifactPath { get; set; }

                /// <summary>
                /// <para>The artifact type, which is usually the file name extension.</para>
                /// 
                /// <b>Example:</b>
                /// <para>csv</para>
                /// </summary>
                [NameInMap("ArtifactType")]
                [Validation(Required=false)]
                public string ArtifactType { get; set; }

                /// <summary>
                /// <para>The temporary HTTPS download URL issued only when IncludeDownloadUrl is set to true. The URL is valid for 10 minutes. Request a new URL after it expires. Use the URL as is. Do not log or forward it.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/example.csv?signature=example">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/example.csv?signature=example</a></para>
                /// </summary>
                [NameInMap("DownloadUrl")]
                [Validation(Required=false)]
                public string DownloadUrl { get; set; }

                /// <summary>
                /// <para>The expiration time of the download URL in ISO 8601 format in UTC. This parameter is provided only when a download URL is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-22T02:30:00Z</para>
                /// </summary>
                [NameInMap("DownloadUrlExpireTime")]
                [Validation(Required=false)]
                public string DownloadUrlExpireTime { get; set; }

                /// <summary>
                /// <para>The size of the original file, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>71</para>
                /// </summary>
                [NameInMap("FileSize")]
                [Validation(Required=false)]
                public long? FileSize { get; set; }

            }

        }

        /// <summary>
        /// <para>The <c>trace_id</c> of the request. You can use it to correlate with logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CE70C54F-A3BD-5C19-88EF-2A7D3451C449</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
