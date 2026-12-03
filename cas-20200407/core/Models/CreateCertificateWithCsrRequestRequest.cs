// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class CreateCertificateWithCsrRequestRequest : TeaModel {
        /// <summary>
        /// <para>The content of the existing CSR file.<br>The key type of the CSR file must be RSA or ECC. If the RSA algorithm is used, the key length must be greater than or equal to 2048 bits. For more information about how to create a CSR file, see <a href="https://help.aliyun.com/document_detail/42218.html">How to create a CSR file</a>.  &lt;props=&quot;china&quot;&gt;You can also create a CSR in the <a href="https://yundunnext.console.aliyun.com/?&p=cas">Certificate Management Service console</a>. For more information, see <a href="https://help.aliyun.com/document_detail/313297.html">Create a CSR</a>.<br>A CSR is digital certificate signing request file that contains your server and company information. When you apply for digital certificate, you must submit the CSR file to the CA for review. After the CA signs the CSR file with the private key of the root certificate, digital certificate public key file (the SSL certificate issued to you) is generated.</para>
        /// <remarks>
        /// <para>The <b>CN</b> field in the CSR specifies the domain name bound to the certificate.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN CERTIFICATE REQUEST----- ...... -----END CERTIFICATE REQUEST-----</para>
        /// </summary>
        [NameInMap("Csr")]
        [Validation(Required=false)]
        public string Csr { get; set; }

        /// <summary>
        /// <para>The email address of the contact for the application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:username@example.com">username@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The mobile phone number of the contact for the application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1390000****</para>
        /// </summary>
        [NameInMap("Phone")]
        [Validation(Required=false)]
        public string Phone { get; set; }

        /// <summary>
        /// <para>The certificate specification for which you want to apply. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>digicert-free-1-free</b> (default): a 3-month free DV certificate for individual testing. Available only on the China site.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-free-1-free</b>: a 12-month pro DV certificate for individual testing. Available only on the China site.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-dv-1-starter</b>: a DigiCert DV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-dv-1-starter</b>: a GeoTrust DV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-dv-w-starter</b>: a GeoTrust DV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-dv-1-personal</b>: a GlobalSign DV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-dv-w-advanced</b>: a GlobalSign DV wildcard certificate.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>digicert-free-1-free</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<CreateCertificateWithCsrRequestRequestTags> Tags { get; set; }
        public class CreateCertificateWithCsrRequestRequestTags : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>database</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The name of the contact for the application.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Tom</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

        /// <summary>
        /// <para>The validation method for domain name ownership. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>DNS</b>: DNS validation. You can validate the ownership of the domain name by adding a TXT DNS record for the domain name on the DNS management platform. You must have the management permissions on DNS resolution to complete the validation.</description></item>
        /// <item><description><b>FILE</b>: file validation. You can validate the ownership of the domain name by creating a specified file on the domain name server. You must have the administrator permissions on the domain name server to complete the validation.</description></item>
        /// </list>
        /// <para>For more information about the two validation methods, see <a href="https://help.aliyun.com/document_detail/48016.html">How do I configure domain name ownership validation?</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DNS</para>
        /// </summary>
        [NameInMap("ValidateType")]
        [Validation(Required=false)]
        public string ValidateType { get; set; }

    }

}
