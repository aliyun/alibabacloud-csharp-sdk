// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class UploadUserCertificateResponseBody : TeaModel {
        /// <summary>
        /// <para>The certificate ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("CertId")]
        [Validation(Required=false)]
        public long? CertId { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BDB81BA2-E1F5-4D08-A2DD-4BE2BF44C90E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The instance ID of the certificate to be operated on.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cas-upload-xki1d0</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The primary key of the upload instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>888</para>
        /// </summary>
        [NameInMap("UploadInstanceId")]
        [Validation(Required=false)]
        public long? UploadInstanceId { get; set; }

        /// <summary>
        /// <para>The identifier of the upload instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cas-upload-566ecc695fe349829e29</para>
        /// </summary>
        [NameInMap("UploadInstanceInstanceId")]
        [Validation(Required=false)]
        public string UploadInstanceInstanceId { get; set; }

    }

}
