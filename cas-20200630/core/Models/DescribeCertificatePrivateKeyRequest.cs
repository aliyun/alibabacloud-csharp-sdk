// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class DescribeCertificatePrivateKeyRequest : TeaModel {
        /// <summary>
        /// <para>The password used to encrypt the private key. It can contain uppercase letters, lowercase letters, digits, and special characters such as <c>,</c>, <c>.</c>, <c>+</c>, <c>-</c>, <c>_</c>, and <c>#</c>. The maximum length is 32 bytes.</para>
        /// <remarks>
        /// <para>Warning:  Remember the password that you specify. You will need this password to decrypt the private key in encrypted format. If you forget the password, you cannot decrypt the private key obtained in this call, and you must call this operation again.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>!Demo@WS3ed</para>
        /// </summary>
        [NameInMap("EncryptedCode")]
        [Validation(Required=false)]
        public string EncryptedCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the client certificate or server certificate whose private key you want to retrieve.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/465990.html">ListClientCertificate</a> operation to query the unique identifiers of all client and server certificates.</para>
        /// </remarks>
        /// <para>END_ENTITY certificates are not supported by this operation. If you pass the identifier of an END_ENTITY certificate, NotFound is returned.
        /// The private keys of some CLIENT or SERVER certificates cannot be exported due to isolation policies. In this case, OperationDenied.NotSupport is returned. We recommend that you filter out END_ENTITY certificates based on the CertificateType parameter in the response of the ListClientCertificate operation before you call this operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>bc37133bb7ed68c7938d928fd26d****</para>
        /// </summary>
        [NameInMap("Identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the certificate belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

    }

}
