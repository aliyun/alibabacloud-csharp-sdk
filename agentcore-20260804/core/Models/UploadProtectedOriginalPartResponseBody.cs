// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalPartResponseBody : TeaModel {
        /// <summary>
        /// <para>请求成功时返回 SUCCESS，失败时返回对应的错误码。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>只确认本片已保存。全部分片上传后再提交原件。</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UploadProtectedOriginalPartResponseBodyData Data { get; set; }
        public class UploadProtectedOriginalPartResponseBodyData : TeaModel {
            /// <summary>
            /// <para>完整文件原始字节的 SHA-256，64 位小写十六进制。</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("fileSha256")]
            [Validation(Required=false)]
            public string FileSha256 { get; set; }

            /// <summary>
            /// <para>解码后的总字节数，范围为 1 至 52428800。</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("fileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>按 4 MiB 计算，末片可以更小。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("partCount")]
            [Validation(Required=false)]
            public int? PartCount { get; set; }

            /// <summary>
            /// <para>从 1 开始，最多 13 片。</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("partNumber")]
            [Validation(Required=false)]
            public int? PartNumber { get; set; }

            /// <summary>
            /// <para>本片原始字节的 SHA-256，64 位小写十六进制。</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("partSha256")]
            [Validation(Required=false)]
            public string PartSha256 { get; set; }

        }

        /// <summary>
        /// <para>本次请求返回的 HTTP 状态码。</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>请求的处理结果。请求失败时，可结合 code 查看原因。</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>本次请求的唯一标识。排查问题时，请提供此 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>A4B61D85-7B55-4CE2-A1AC-117D60F34026</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>返回 true 表示当前分片已保存。全部分片上传成功后，请调用 CompleteProtectedOriginalUpload 合并原件。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
