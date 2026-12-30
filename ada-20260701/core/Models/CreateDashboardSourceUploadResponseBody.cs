// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class CreateDashboardSourceUploadResponseBody : TeaModel {
        /// <summary>
        /// <para>The expiration time of the upload ticket and the signed form. The value is a UNIX timestamp in milliseconds. The ticket is valid for 15 minutes from the time of creation. If you submit a request after the ticket expires, the 410 SourceUpload.Expired error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1795166100000</para>
        /// </summary>
        [NameInMap("ExpiresAt")]
        [Validation(Required=false)]
        public long? ExpiresAt { get; set; }

        /// <summary>
        /// <para>The key-value pairs of the signed fields required for form upload. When you submit the upload request, these fields must be placed before the file field. Keep them secure to prevent leakage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;key&quot;:&quot;tmp-resource/0123456789abcdef0123456789abcdef/source.json&quot;,&quot;policy&quot;:&quot;eyJleHBpcmF0aW9uIjoiMjAyNi0xMS0yMFQwOToxNTowMFoifQ==&quot;,&quot;OSSAccessKeyId&quot;:&quot;STS.ExampleAccessKeyId&quot;,&quot;signature&quot;:&quot;exampleSignatureValue=&quot;,&quot;x-oss-security-token&quot;:&quot;exampleSecurityToken&quot;,&quot;x-oss-forbid-overwrite&quot;:&quot;true&quot;,&quot;Content-Type&quot;:&quot;application/json&quot;}</para>
        /// </summary>
        [NameInMap("FormFields")]
        [Validation(Required=false)]
        public Dictionary<string, string> FormFields { get; set; }

        /// <summary>
        /// <para>The unique identity of the request. This ID is used for Tracing Analysis and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the signed temporary upload ticket. After the upload is complete, pass this ID as is to the SourceUploadId parameter of CreateDashboard or UpdateDashboard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dsu_exampleUploadTicketPayload.0123456789abcdef0123456789abcdef0123456789a</para>
        /// </summary>
        [NameInMap("UploadId")]
        [Validation(Required=false)]
        public string UploadId { get; set; }

        /// <summary>
        /// <para>The OSS URL that receives the multipart/form-data POST upload request.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com">https://example-bucket.oss-cn-hangzhou.aliyuncs.com</a></para>
        /// </summary>
        [NameInMap("UploadUrl")]
        [Validation(Required=false)]
        public string UploadUrl { get; set; }

    }

}
