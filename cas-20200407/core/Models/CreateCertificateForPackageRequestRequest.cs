// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class CreateCertificateForPackageRequestRequest : TeaModel {
        /// <summary>
        /// <para>The name of the company that applies for the certificate.</para>
        /// <remarks>
        /// <para>This parameter applies only to OV certificates. When you apply for an OV certificate, you must first add the company information in the <b>Information Management</b> module of the <a href="https://yundun.console.aliyun.com/?p=cas#/">Certificate Management Service console</a>. For more information, see <a href="https://help.aliyun.com/document_detail/198289.html">Manage company information</a>. When you apply for a DV certificate, you do not need to add company information.</para>
        /// </remarks>
        /// <para>When you apply for an OV certificate, if you specify the company name here, the corresponding company information in the <b>Information Management</b> module is used. If you do not specify this parameter, the latest company information added in the <b>Information Management</b> module is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Example Company</para>
        /// </summary>
        [NameInMap("CompanyName")]
        [Validation(Required=false)]
        public string CompanyName { get; set; }

        /// <summary>
        /// <para>The content of the certificate signing request (CSR) file that you manually generated for the domain name by using OpenSSL or Keytool. The key type of the CSR file must be RSA or ECC, and the key length of the RSA algorithm must be greater than or equal to 2048 bits. For more information about how to create a CSR file, see <a href="https://help.aliyun.com/document_detail/313297.html">Create a CSR</a>. If you do not specify this parameter, Certificate Management Service automatically creates a CSR for you.</para>
        /// <para>A CSR is a certificate signing request file that contains your server and company information. When you apply for a certificate, you must submit the CSR file to the certificate authority (CA) for review. After the CA signs the CSR file by using the private key of the root certificate, a certificate public key file (the SSL certificate issued to you) is generated.</para>
        /// <remarks>
        /// <para>Notice:  </para>
        /// </remarks>
        /// <para>The <b>CN</b> field in the CSR indicates the domain name bound to the certificate. This field is required when you specify the CSR parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN CERTIFICATE REQUEST----- ...... -----END CERTIFICATE REQUEST-----</para>
        /// </summary>
        [NameInMap("Csr")]
        [Validation(Required=false)]
        public string Csr { get; set; }

        /// <summary>
        /// <para>The domain name to be bound to the certificate. Requirements:</para>
        /// <list type="bullet">
        /// <item><description>You can specify a single domain name or a wildcard domain name, such as <c>*.aliyundoc.com</c>.</description></item>
        /// <item><description>You can specify multiple domain names. Separate multiple domain names with commas (,). You can specify up to five domain names.</description></item>
        /// <item><description>If you specify multiple domain names, all the domain names must be single domain names or wildcard domain names. You cannot specify both single domain names and wildcard domain names at the same time.</description></item>
        /// </list>
        /// <remarks>
        /// <para>Notice:  </para>
        /// </remarks>
        /// <para>If you bind multiple domain names to the certificate, this parameter is required. This parameter and the <b>Csr</b> parameter cannot be left empty at the same time. If you specify both this parameter and the <b>Csr</b> parameter, the value of the <b>CN</b> field in the <b>Csr</b> parameter is used as the domain name bound to the certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyundoc.com</para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The email address of the contact for the application. After the CA receives your certificate application, the CA sends a certificate application verification email to this email address. You must log on to the email account, check the email, and complete the verification as prompted in the email.</para>
        /// <para>If you do not specify this parameter, the latest contact information added in the <b>Information Management</b> module is used. For more information about how to add a contact in the <b>Information Management</b> module, see <a href="https://help.aliyun.com/document_detail/198262.html">Manage contacts</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:username@example.com">username@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The mobile phone number of the contact for the application. The CA staff may contact you at this phone number to verify your certificate application information.</para>
        /// <para>If you do not specify this parameter, the latest contact information added in the <b>Information Management</b> module is used. For more information about how to add a contact in the <b>Information Management</b> module, see <a href="https://help.aliyun.com/document_detail/198262.html">Manage contacts</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1390000****</para>
        /// </summary>
        [NameInMap("Phone")]
        [Validation(Required=false)]
        public string Phone { get; set; }

        /// <summary>
        /// <para>The specifications of the certificate for which you want to apply. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>digicert-free-1-free</b> (default): a 3-month personal test certificate (free edition). Available only on the China site.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-free-1-free</b>: a 12-month personal test certificate (pro). Available only on the China site.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-dv-1-starter</b>: a DigiCert DV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-ov-1-personal</b>: a DigiCert OV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>symantec-ov-w-personal</b>: a DigiCert OV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-dv-1-starter</b>: a GeoTrust DV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-dv-w-starter</b>: a GeoTrust DV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-ov-1-personal</b>: a GeoTrust OV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>geotrust-ov-w-personal</b>: a GeoTrust OV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-dv-1-personal</b>: a GlobalSign DV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-dv-w-advanced</b>: a GlobalSign DV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-ov-1-personal</b>: a GlobalSign OV single-domain certificate.</para>
        /// </description></item>
        /// <item><description><para><b>globalsign-ov-w-advanced</b>: a GlobalSign OV wildcard certificate.</para>
        /// </description></item>
        /// <item><description><para><b>cfca-ov-1-personal</b>: a CFCA OV single-domain certificate (available only on the China site).</para>
        /// </description></item>
        /// <item><description><para><b>cfca-ev-w-advanced</b>: a CFCA OV wildcard certificate (available only on the China site).</para>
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
        public List<CreateCertificateForPackageRequestRequestTags> Tags { get; set; }
        public class CreateCertificateForPackageRequestRequestTags : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>runtime</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. You can query multiple tag values.</para>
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
        /// <para>If you do not specify this parameter, the latest contact information added in the <b>Information Management</b> module is used. For more information about how to add a contact in the <b>Information Management</b> module, see <a href="https://help.aliyun.com/document_detail/198262.html">Manage contacts</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Tom</para>
        /// </summary>
        [NameInMap("Username")]
        [Validation(Required=false)]
        public string Username { get; set; }

        /// <summary>
        /// <para>The verification method for domain name ownership. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>DNS</b>: DNS verification. You can verify the ownership of the domain name by adding a TXT record for the domain name on the DNS management platform. You must have the management permissions on DNS resolution to complete the verification.</para>
        /// </description></item>
        /// <item><description><para><b>FILE</b>: file verification. You can verify the ownership of the domain name by creating a specified file on the domain name server. You must have the administrator permissions on the domain name server to complete the verification.</para>
        /// </description></item>
        /// </list>
        /// <para>For more information about the two verification methods, see <a href="https://help.aliyun.com/document_detail/48016.html">How do I configure domain name authorization verification?</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DNS</para>
        /// </summary>
        [NameInMap("ValidateType")]
        [Validation(Required=false)]
        public string ValidateType { get; set; }

    }

}
