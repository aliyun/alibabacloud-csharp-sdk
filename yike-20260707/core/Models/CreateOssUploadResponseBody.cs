// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Yike20260707.Models
{
    public class CreateOssUploadResponseBody : TeaModel {
        /// <summary>
        /// <para>The name of the OSS object.</para>
        /// </summary>
        [NameInMap("ObjectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para><b>The OSS presigned GET URL.</b> It is valid for 24 hours and uses the public endpoint. If signature generation fails, null is returned, which does not affect direct upload using the credentials.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://yike-shared-pre-2.oss-cn-shanghai.aliyuncs.com/yike-v1/ge2tqn-o5zv6m/2026/11/18/13/upload/media/hkyo9v003.mp4?Expires=1795095160&OSSAccessKeyId=STS.Nxxxxxxxxxxxxxxxxxxxxxxxx&Signature=xxxxxxxxxxx%3D">https://yike-shared-pre-2.oss-cn-shanghai.aliyuncs.com/yike-v1/ge2tqn-o5zv6m/2026/11/18/13/upload/media/hkyo9v003.mp4?Expires=1795095160&amp;OSSAccessKeyId=STS.Nxxxxxxxxxxxxxxxxxxxxxxxx&amp;Signature=xxxxxxxxxxx%3D</a></para>
        /// </summary>
        [NameInMap("OssUrl")]
        [Validation(Required=false)]
        public string OssUrl { get; set; }

        /// <summary>
        /// <para><b>The request ID.</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>F99F2AE5-***-BBD18F101455</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The upload credentials. Some fields may be empty depending on the CredentialType.</para>
        /// </summary>
        [NameInMap("UploadCredentials")]
        [Validation(Required=false)]
        public CreateOssUploadResponseBodyUploadCredentials UploadCredentials { get; set; }
        public class CreateOssUploadResponseBodyUploadCredentials : TeaModel {
            /// <summary>
            /// <para>The Security Token Service (STS) temporary AccessKey ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>STS.Nxxxxxxxxxxxxxxxxxxxxxxxx</para>
            /// </summary>
            [NameInMap("AccessKeyId")]
            [Validation(Required=false)]
            public string AccessKeyId { get; set; }

            /// <summary>
            /// <para>The STS temporary AccessKey secret.</para>
            /// 
            /// <b>Example:</b>
            /// <para>KZo1********</para>
            /// </summary>
            [NameInMap("AccessKeySecret")]
            [Validation(Required=false)]
            public string AccessKeySecret { get; set; }

            /// <summary>
            /// <para>The name of the OSS bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>yike-shared-cn-shanghai-1</para>
            /// </summary>
            [NameInMap("Bucket")]
            [Validation(Required=false)]
            public string Bucket { get; set; }

            /// <summary>
            /// <para>The expiration time of the credentials. The time is in UTC and follows the ISO 8601 standard. The actual return value prevails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-20T01:32:40Z</para>
            /// </summary>
            [NameInMap("Expiration")]
            [Validation(Required=false)]
            public string Expiration { get; set; }

            /// <summary>
            /// <para>The PostObject policy, which is Base64-encoded. This field is returned when CredentialType is set to POST_POLICY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJleHBpcmF0aW9uIjoiMjAxMy0xMi0wMVQxMjowMDowMFoiLCJjb25kaXRpb25zIjpbWyJjb250ZW50LWxlbmd0aC1yYW5nZSIsIDAsIDEwNDg1NzYwXSx7ImJ1Y2tldCI6ImFoYWhhIn0sIHsiQSI6ICJhIn0seyJrZXkiOiAiQUJDIn1dfQ==</para>
            /// </summary>
            [NameInMap("Policy")]
            [Validation(Required=false)]
            public string Policy { get; set; }

            /// <summary>
            /// <para>The AccessKey ID used for the signature. This field is returned when CredentialType is set to POST_POLICY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>44CF9590006BF252****</para>
            /// </summary>
            [NameInMap("PostAccessKeyId")]
            [Validation(Required=false)]
            public string PostAccessKeyId { get; set; }

            /// <summary>
            /// <para>The target endpoint for the POST request. This field is returned when CredentialType is set to POST_POLICY.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://examplebucket.oss-cn-hangzhou.aliyuncs.com">https://examplebucket.oss-cn-hangzhou.aliyuncs.com</a></para>
            /// </summary>
            [NameInMap("PostEndpoint")]
            [Validation(Required=false)]
            public string PostEndpoint { get; set; }

            /// <summary>
            /// <para>The OSS region, such as cn-shanghai.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The STS security token.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CAIS********</para>
            /// </summary>
            [NameInMap("SecurityToken")]
            [Validation(Required=false)]
            public string SecurityToken { get; set; }

            /// <summary>
            /// <para>The PostObject signature. This field is returned when CredentialType is set to POST_POLICY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>kZoYNv66bsmc10+dcGKw5x2P****</para>
            /// </summary>
            [NameInMap("Signature")]
            [Validation(Required=false)]
            public string Signature { get; set; }

            /// <summary>
            /// <para>The presigned PUT URL. This field is returned when CredentialType is set to PRESIGNED_URL.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://exampleobject.oss-cn-hangzhou.aliyuncs.com/exampleobject.txt?x-oss-date=20241112T083238Z&x-oss-expires=3599&x-oss-signature-version=OSS4-HMAC-SHA256&x-oss-credential=LTAI****************%2F20241112%2Fcn-hangzhou%2Foss%2Faliyun_v4_request&x-oss-signature=ed5a">https://exampleobject.oss-cn-hangzhou.aliyuncs.com/exampleobject.txt?x-oss-date=20241112T083238Z&amp;x-oss-expires=3599&amp;x-oss-signature-version=OSS4-HMAC-SHA256&amp;x-oss-credential=LTAI****************%2F20241112%2Fcn-hangzhou%2Foss%2Faliyun_v4_request&amp;x-oss-signature=ed5a</a>******************************************************</para>
            /// </summary>
            [NameInMap("SignedUrl")]
            [Validation(Required=false)]
            public string SignedUrl { get; set; }

        }

    }

}
