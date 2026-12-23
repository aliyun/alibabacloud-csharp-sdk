// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class CreateLoopieArtifactUploadTokenResponseBody : TeaModel {
        /// <summary>
        /// <para>The AccessKey ID of the upload credential, which corresponds to the OSSAccessKeyId form field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STS.****</para>
        /// </summary>
        [NameInMap("accessId")]
        [Validation(Required=false)]
        public string AccessId { get; set; }

        /// <summary>
        /// <para>The Loopie artifact directory. After the upload, concatenate the file name to this directory to obtain the artifact file path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>upload/</para>
        /// </summary>
        [NameInMap("artifactPath")]
        [Validation(Required=false)]
        public string ArtifactPath { get; set; }

        /// <summary>
        /// <para>The OSS object key prefix. Concatenate the file name to this prefix to form the key of the upload form.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example/upload/</para>
        /// </summary>
        [NameInMap("dir")]
        [Validation(Required=false)]
        public string Dir { get; set; }

        /// <summary>
        /// <para>The expiration time of the upload credential. The value is a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796115900</para>
        /// </summary>
        [NameInMap("expire")]
        [Validation(Required=false)]
        public long? Expire { get; set; }

        /// <summary>
        /// <para>The form submission URL of OSS PostObject.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-beijing.aliyuncs.com">https://example-bucket.oss-cn-beijing.aliyuncs.com</a></para>
        /// </summary>
        [NameInMap("host")]
        [Validation(Required=false)]
        public string Host { get; set; }

        /// <summary>
        /// <para>The maximum size of a single uploaded file, in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>104857600</para>
        /// </summary>
        [NameInMap("maxSize")]
        [Validation(Required=false)]
        public long? MaxSize { get; set; }

        /// <summary>
        /// <para>The Base64-encoded upload policy, which corresponds to the policy form field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJleHBpcmF0aW9uIjoi****</para>
        /// </summary>
        [NameInMap("policy")]
        [Validation(Required=false)]
        public string Policy { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The Security Token Service (STS) temporary security token. If this field is returned, specify it in the x-oss-security-token form field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CAISdemo****</para>
        /// </summary>
        [NameInMap("securityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The signature of the upload policy, which corresponds to the signature form field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demoSign****</para>
        /// </summary>
        [NameInMap("signature")]
        [Validation(Required=false)]
        public string Signature { get; set; }

        /// <summary>
        /// <para>The HTTP status code returned by OSS upon a successful upload, which corresponds to the success_action_status form field.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("successActionStatus")]
        [Validation(Required=false)]
        public string SuccessActionStatus { get; set; }

    }

}
