// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class CompleteUploadResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CompleteUploadResponseBodyData Data { get; set; }
        public class CompleteUploadResponseBodyData : TeaModel {
            /// <summary>
            /// <para>实际文件大小，单位为字节。</para>
            /// 
            /// <b>Example:</b>
            /// <para>16</para>
            /// </summary>
            [NameInMap("ActualSizeBytes")]
            [Validation(Required=false)]
            public long? ActualSizeBytes { get; set; }

            /// <summary>
            /// <para>错误。</para>
            /// </summary>
            [NameInMap("Error")]
            [Validation(Required=false)]
            public CompleteUploadResponseBodyDataError Error { get; set; }
            public class CompleteUploadResponseBodyDataError : TeaModel {
                /// <summary>
                /// <para>代码。</para>
                /// 
                /// <b>Example:</b>
                /// <para>ResourceNotFound</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>消息。</para>
                /// 
                /// <b>Example:</b>
                /// <para>登录用例已完成</para>
                /// </summary>
                [NameInMap("Message")]
                [Validation(Required=false)]
                public string Message { get; set; }

            }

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
            /// <para>文件名称。</para>
            /// 
            /// <b>Example:</b>
            /// <para>login.md</para>
            /// </summary>
            [NameInMap("FileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

            /// <summary>
            /// <para>材料引用。</para>
            /// </summary>
            [NameInMap("MaterialRef")]
            [Validation(Required=false)]
            public CompleteUploadResponseBodyDataMaterialRef MaterialRef { get; set; }
            public class CompleteUploadResponseBodyDataMaterialRef : TeaModel {
                /// <summary>
                /// <para>文件内容的 SHA-256 摘要，使用十六进制字符串表示。</para>
                /// 
                /// <b>Example:</b>
                /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
                /// </summary>
                [NameInMap("Sha256")]
                [Validation(Required=false)]
                public string Sha256 { get; set; }

                /// <summary>
                /// <para>内容大小，单位为字节。</para>
                /// 
                /// <b>Example:</b>
                /// <para>128</para>
                /// </summary>
                [NameInMap("SizeBytes")]
                [Validation(Required=false)]
                public long? SizeBytes { get; set; }

                /// <summary>
                /// <para>上传 ID。</para>
                /// 
                /// <b>Example:</b>
                /// <para>62911584-31ea-5300-a449-e1d87f2cb843</para>
                /// </summary>
                [NameInMap("UploadId")]
                [Validation(Required=false)]
                public string UploadId { get; set; }

            }

            /// <summary>
            /// <para>上传文件解析任务的状态。</para>
            /// 
            /// <b>Example:</b>
            /// <para>processing</para>
            /// </summary>
            [NameInMap("ParseStatus")]
            [Validation(Required=false)]
            public string ParseStatus { get; set; }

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
            /// <para>当前资源或操作的处理状态。</para>
            /// 
            /// <b>Example:</b>
            /// <para>RUNNING</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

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
            /// <para>服务端核验得到的文件 SHA-256 摘要。</para>
            /// 
            /// <b>Example:</b>
            /// <para>b852c87ce9332466257a5514f3955783ab51372e707a6da8026cd14e8c865d9c</para>
            /// </summary>
            [NameInMap("VerifiedSha256")]
            [Validation(Required=false)]
            public string VerifiedSha256 { get; set; }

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
