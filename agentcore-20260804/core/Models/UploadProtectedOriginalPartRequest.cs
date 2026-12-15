// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalPartRequest : TeaModel {
        /// <summary>
        /// <para>每片 4 MiB，末片可小于 4 MiB。同一资产 ID 和文件校验值可以乱序上传和重试。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UploadProtectedOriginalPartRequestBody Body { get; set; }
        public class UploadProtectedOriginalPartRequestBody : TeaModel {
            /// <summary>
            /// <para>当前分片原始字节的标准 Base64 编码。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dGVzdA==</para>
            /// </summary>
            [NameInMap("contentBase64")]
            [Validation(Required=false)]
            public string ContentBase64 { get; set; }

            /// <summary>
            /// <para>完整文件原始字节的 SHA-256，64 位小写十六进制。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("fileSha256")]
            [Validation(Required=false)]
            public string FileSha256 { get; set; }

            /// <summary>
            /// <para>解码后的总字节数，范围为 1 至 52428800。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("fileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>从 1 开始，最多 13 片。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("partNumber")]
            [Validation(Required=false)]
            public int? PartNumber { get; set; }

            /// <summary>
            /// <para>本片原始字节的 SHA-256，64 位小写十六进制。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("partSha256")]
            [Validation(Required=false)]
            public string PartSha256 { get; set; }

        }

    }

}
