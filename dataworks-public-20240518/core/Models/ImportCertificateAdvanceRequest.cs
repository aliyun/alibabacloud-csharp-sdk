// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ImportCertificateAdvanceRequest : TeaModel {
        /// <summary>
        /// <para>The OSS object URL in the HTTP request. When you use the SDK for Java to import a local certificate, pass the file stream to <c>ImportCertificateAdvanceRequest.setCertificateFileObject</c> and then call <c>importCertificateAdvance</c>. The SDK applies for an upload location, uploads the certificate to the OSS location specified by the platform, and automatically populates <c>CertificateFile</c>. You do not need to prepare a bucket or a public URL. The following example value shows only the format of the object URL after the upload.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-upload-bucket.oss-cn-shanghai.aliyuncs.com/certificate_01">https://example-upload-bucket.oss-cn-shanghai.aliyuncs.com/certificate_01</a></para>
        /// </summary>
        [NameInMap("CertificateFile")]
        [Validation(Required=false)]
        public Stream CertificateFileObject { get; set; }

        /// <summary>
        /// <para>The description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is a file</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the certificate file. The name must be unique within a project.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca1.crt</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the project to which the certificate file belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>106560</para>
        /// </summary>
        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public long? ProjectId { get; set; }

    }

}
