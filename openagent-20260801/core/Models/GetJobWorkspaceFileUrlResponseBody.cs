// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class GetJobWorkspaceFileUrlResponseBody : TeaModel {
        /// <summary>
        /// <para>The download link information for the scheduled job artifact file.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;path&quot;:&quot;output/report.md&quot;,&quot;downloadUrl&quot;:&quot;<a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/output/report.md?OSSAccessKeyId=TMP.example&Expires=1767226500&Signature=exampleSig%22,%22expiresAt%22:%222026-01-01T00:15:00Z%22%7D">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/output/report.md?OSSAccessKeyId=TMP.example&amp;Expires=1767226500&amp;Signature=exampleSig&quot;,&quot;expiresAt&quot;:&quot;2026-01-01T00:15:00Z&quot;}</a></para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetJobWorkspaceFileUrlResponseBodyData Data { get; set; }
        public class GetJobWorkspaceFileUrlResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The temporary HTTPS download URL of the file. You can use an HTTP GET request to download the file content.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/output/report.md?OSSAccessKeyId=TMP.example&Expires=1767226500&Signature=exampleSig">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/output/report.md?OSSAccessKeyId=TMP.example&amp;Expires=1767226500&amp;Signature=exampleSig</a></para>
            /// </summary>
            [NameInMap("downloadUrl")]
            [Validation(Required=false)]
            public string DownloadUrl { get; set; }

            /// <summary>
            /// <para>The expiration time of the credential or download link, in ISO 8601 format (UTC).</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-01T00:15:00Z</para>
            /// </summary>
            [NameInMap("expiresAt")]
            [Validation(Required=false)]
            public string ExpiresAt { get; set; }

            /// <summary>
            /// <para>The relative path of the file in the workspace.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>output/report.md</para>
            /// </summary>
            [NameInMap("path")]
            [Validation(Required=false)]
            public string Path { get; set; }

        }

        /// <summary>
        /// <para>The request ID, which is used to locate and troubleshoot issues.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. A value of true indicates success.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
