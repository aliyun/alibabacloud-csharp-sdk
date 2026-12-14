// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OpenAgent20260801.Models
{
    public class CreateAttachmentsUploadTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The session attachment upload task and direct upload credential information.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateAttachmentsUploadTaskResponseBodyData Data { get; set; }
        public class CreateAttachmentsUploadTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The expiration time of the credential or download URL, in ISO 8601 format (UTC).</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-01-01T00:15:00Z</para>
            /// </summary>
            [NameInMap("expiresAt")]
            [Validation(Required=false)]
            public string ExpiresAt { get; set; }

            /// <summary>
            /// <para>The ID of the attachment file, returned by the upload task creation API.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>att_12345678</para>
            /// </summary>
            [NameInMap("fileId")]
            [Validation(Required=false)]
            public string FileId { get; set; }

            /// <summary>
            /// <para>The set of signature fields required for direct form-based upload. When uploading the file, you must submit all key-value pairs as form fields exactly as they are.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;key&quot;:&quot;source/att_12345678.md&quot;,&quot;policy&quot;:&quot;eyJleHBpcmF0aW9uIjoiMjAyNi0wMS0wMVQwMDoxNTowMFoifQ==&quot;,&quot;x-oss-signature-version&quot;:&quot;OSS4-HMAC-SHA256&quot;}</para>
            /// </summary>
            [NameInMap("formFields")]
            [Validation(Required=false)]
            public Dictionary<string, string> FormFields { get; set; }

            /// <summary>
            /// <para>The destination HTTPS URL for direct form-based upload of the file (HTTP POST multipart/form-data).</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com">https://example-bucket.oss-cn-hangzhou.aliyuncs.com</a></para>
            /// </summary>
            [NameInMap("uploadUrl")]
            [Validation(Required=false)]
            public string UploadUrl { get; set; }

            /// <summary>
            /// <para>The relative path of the file in the session workspace. This path is consistent with the workspacePath returned when the upload task is created.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>source/att_12345678.md</para>
            /// </summary>
            [NameInMap("workspacePath")]
            [Validation(Required=false)]
            public string WorkspacePath { get; set; }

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
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
