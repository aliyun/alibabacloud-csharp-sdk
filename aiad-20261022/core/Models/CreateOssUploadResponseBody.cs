// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class CreateOssUploadResponseBody : TeaModel {
        /// <summary>
        /// <para>The temporary AccessKey ID for this upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STS.ABC1****9XYZ</para>
        /// </summary>
        [NameInMap("AccessKeyId")]
        [Validation(Required=false)]
        public string AccessKeyId { get; set; }

        /// <summary>
        /// <para>The temporary AccessKey secret for this upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a6Ft****s8Qp</para>
        /// </summary>
        [NameInMap("AccessKeySecret")]
        [Validation(Required=false)]
        public string AccessKeySecret { get; set; }

        /// <summary>
        /// <para>The destination bucket for this upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>creative-assets-7c82a9</para>
        /// </summary>
        [NameInMap("Bucket")]
        [Validation(Required=false)]
        public string Bucket { get; set; }

        /// <summary>
        /// <para>The destination OSS endpoint for this upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://oss-cn-shanghai.aliyuncs.com">https://oss-cn-shanghai.aliyuncs.com</a></para>
        /// </summary>
        [NameInMap("Endpoint")]
        [Validation(Required=false)]
        public string Endpoint { get; set; }

        /// <summary>
        /// <para>The expiration time of the temporary upload credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2030-01-07T04:00:00Z</para>
        /// </summary>
        [NameInMap("Expiration")]
        [Validation(Required=false)]
        public string Expiration { get; set; }

        /// <summary>
        /// <para>The destination object key for this upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>assets/2030/01/07/08/image/d493ec9b612371f1b3e6bb9d5492a201.png</para>
        /// </summary>
        [NameInMap("ObjectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>The temporary URL for preview. This value may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://cdn.example.com/assets/2030/01/07/08/image/d493ec9b612371f1b3e6bb9d5492a201.png">https://cdn.example.com/assets/2030/01/07/08/image/d493ec9b612371f1b3e6bb9d5492a201.png</a></para>
        /// </summary>
        [NameInMap("PreviewUrl")]
        [Validation(Required=false)]
        public string PreviewUrl { get; set; }

        /// <summary>
        /// <para>The region associated with the temporary credentials. This value may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("Region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C7B3E87C-586C-5EB7-AEA8-5A5DFFD7F359</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The security token that is used together with the temporary access key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CAIS****9w==</para>
        /// </summary>
        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful. The value is true if the request is successful.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The ID of the upload record. You can use this ID to confirm the upload or reference the file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>upl_5811457b1f3949239c7183159b67a2ec</para>
        /// </summary>
        [NameInMap("UploadRecordId")]
        [Validation(Required=false)]
        public string UploadRecordId { get; set; }

    }

}
