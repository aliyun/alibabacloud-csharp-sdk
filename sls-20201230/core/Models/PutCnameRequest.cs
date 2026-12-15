// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class PutCnameRequest : TeaModel {
        /// <summary>
        /// <para>The HTTPS certificate configuration object. If this parameter is not passed, no certificate is managed for new bindings, and the original certificate configuration is retained for existing domain names.</para>
        /// </summary>
        [NameInMap("certificateConfiguration")]
        [Validation(Required=false)]
        public PutCnameRequestCertificateConfiguration CertificateConfiguration { get; set; }
        public class PutCnameRequestCertificateConfiguration : TeaModel {
            /// <summary>
            /// <para>The unique identifier of the certificate in Alibaba Cloud Certificate Management Service. The certificate must belong to the Alibaba Cloud account where the target project resides. This parameter is mutually exclusive with <c>publicKey</c> and <c>privateKey</c>, and cannot be passed together with <c>deleteCertificate: true</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345678-cn-hangzhou</para>
            /// </summary>
            [NameInMap("certIdentifier")]
            [Validation(Required=false)]
            public string CertIdentifier { get; set; }

            /// <summary>
            /// <para>Specifies whether to clear the managed certificate for the current domain name and disable HTTPS. Default value: <c>false</c>. If this parameter is set to <c>true</c>, you cannot pass <c>certIdentifier</c>, <c>publicKey</c>, or <c>privateKey</c> at the same time. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>true</c>: Clears the managed certificate.</description></item>
            /// <item><description><c>false</c>: Does not clear the managed certificate.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("deleteCertificate")]
            [Validation(Required=false)]
            public bool? DeleteCertificate { get; set; }

            /// <summary>
            /// <para>The PEM-encoded, password-free private key. The size must not exceed 20 KB. This parameter must be passed in pairs with <c>publicKey</c> and is mutually exclusive with <c>certIdentifier</c> and <c>deleteCertificate: true</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>-----BEGIN PRIVATE KEY-----\nMIIE...\n-----END PRIVATE KEY-----</para>
            /// </summary>
            [NameInMap("privateKey")]
            [Validation(Required=false)]
            public string PrivateKey { get; set; }

            /// <summary>
            /// <para>The PEM-encoded public key certificate, which supports certificate chains. The size must not exceed 20 KB. This parameter must be passed in pairs with <c>privateKey</c> and is mutually exclusive with <c>certIdentifier</c> and <c>deleteCertificate: true</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>-----BEGIN CERTIFICATE-----\nMIIE...\n-----END CERTIFICATE-----</para>
            /// </summary>
            [NameInMap("publicKey")]
            [Validation(Required=false)]
            public string PublicKey { get; set; }

        }

        /// <summary>
        /// <para>The custom domain name to be bound or whose certificate configuration is to be updated. Only standard lowercase ASCII domain names are supported. Uppercase letters and trailing dots (<c>.</c>) are not supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>logs.example.com</para>
        /// </summary>
        [NameInMap("domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

    }

}
