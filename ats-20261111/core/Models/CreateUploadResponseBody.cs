// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class CreateUploadResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateUploadResponseBodyData Data { get; set; }
        public class CreateUploadResponseBodyData : TeaModel {
            /// <summary>
            /// <para>客户端期望的文件 SHA-256 摘要，用于上传校验。</para>
            /// 
            /// <b>Example:</b>
            /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
            /// </summary>
            [NameInMap("ExpectedSha256")]
            [Validation(Required=false)]
            public string ExpectedSha256 { get; set; }

            /// <summary>
            /// <para>过期时刻，示例使用 ISO 8601 格式。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-12T00:00:00Z</para>
            /// </summary>
            [NameInMap("ExpiresAt")]
            [Validation(Required=false)]
            public string ExpiresAt { get; set; }

            /// <summary>
            /// <para>表单字段。</para>
            /// </summary>
            [NameInMap("FormFields")]
            [Validation(Required=false)]
            public Dictionary<string, string> FormFields { get; set; }

            /// <summary>
            /// <para>业务响应的 HTTP 头，例如 Content-Type。</para>
            /// </summary>
            [NameInMap("Headers")]
            [Validation(Required=false)]
            public Dictionary<string, string> Headers { get; set; }

            /// <summary>
            /// <para>方式。</para>
            /// 
            /// <b>Example:</b>
            /// <para>PUT</para>
            /// </summary>
            [NameInMap("Method")]
            [Validation(Required=false)]
            public string Method { get; set; }

            /// <summary>
            /// <para>用途。</para>
            /// 
            /// <b>Example:</b>
            /// <para>CHAT_ATTACHMENT</para>
            /// </summary>
            [NameInMap("Purpose")]
            [Validation(Required=false)]
            public string Purpose { get; set; }

            /// <summary>
            /// <para>上传授权要求的文件大小，单位为字节。</para>
            /// 
            /// <b>Example:</b>
            /// <para>128</para>
            /// </summary>
            [NameInMap("RequiredSizeBytes")]
            [Validation(Required=false)]
            public long? RequiredSizeBytes { get; set; }

            /// <summary>
            /// <para>上传 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>62911584-31ea-5300-a449-e1d87f2cb843</para>
            /// </summary>
            [NameInMap("UploadId")]
            [Validation(Required=false)]
            public string UploadId { get; set; }

            /// <summary>
            /// <para>访问资源的 URL。</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/artifacts/report.json">https://example.com/artifacts/report.json</a></para>
            /// </summary>
            [NameInMap("Url")]
            [Validation(Required=false)]
            public string Url { get; set; }

        }

        /// <summary>
        /// <para>请求的唯一标识，可用于定位本次调用。</para>
        /// 
        /// <b>Example:</b>
        /// <para>072a44b4-39bf-52c5-8427-55e9e2636c18</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
