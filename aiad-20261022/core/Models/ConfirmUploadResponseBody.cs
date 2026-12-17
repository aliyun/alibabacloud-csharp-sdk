// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ConfirmUploadResponseBody : TeaModel {
        /// <summary>
        /// <para>The destination bucket for the current upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>creative-assets-7c82a9</para>
        /// </summary>
        [NameInMap("Bucket")]
        [Validation(Required=false)]
        public string Bucket { get; set; }

        /// <summary>
        /// <para>The destination OSS endpoint for the current upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://oss-cn-shanghai.aliyuncs.com">https://oss-cn-shanghai.aliyuncs.com</a></para>
        /// </summary>
        [NameInMap("Endpoint")]
        [Validation(Required=false)]
        public string Endpoint { get; set; }

        /// <summary>
        /// <para>The file size, in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>245760</para>
        /// </summary>
        [NameInMap("FileSize")]
        [Validation(Required=false)]
        public long? FileSize { get; set; }

        /// <summary>
        /// <para>The media asset business ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d493ec9b612371f1b3e6bb9d5492a201</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The destination object key for the current upload.</para>
        /// 
        /// <b>Example:</b>
        /// <para>assets/2030/01/07/08/image/d493ec9b612371f1b3e6bb9d5492a201.png</para>
        /// </summary>
        [NameInMap("ObjectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1F48455F-482B-5E6A-94DD-C633F3BB6629</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The current status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>REGISTERED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. A value of <c>true</c> indicates that the request is successful.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The upload record ID, which can be used to confirm the upload or reference the file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>upl_5811457b1f3949239c7183159b67a2ec</para>
        /// </summary>
        [NameInMap("UploadRecordId")]
        [Validation(Required=false)]
        public string UploadRecordId { get; set; }

    }

}
