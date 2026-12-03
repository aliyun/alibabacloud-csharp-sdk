// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class DescribeCertificateStateResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the certificate.</para>
        /// <remarks>
        /// <para>This parameter is returned when the certificate is issued.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>111111</para>
        /// </summary>
        [NameInMap("CertId")]
        [Validation(Required=false)]
        public string CertId { get; set; }

        /// <summary>
        /// <para>The content of the certificate in PEM format. For more information about the PEM format and how to transform the certificate format (Convert the format of a certificate), refer to <a href="https://help.aliyun.com/document_detail/42214.html">What are the formats of mainstream digital certificates?</a>.</para>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>certificate</b> (which indicates that the certificate is issued).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN CERTIFICATE----- …… -----END CERTIFICATE-----</para>
        /// </summary>
        [NameInMap("Certificate")]
        [Validation(Required=false)]
        public string Certificate { get; set; }

        /// <summary>
        /// <para>The content that you must write to the newly created file when file verification is used for domain name verification.</para>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>domain_verify</b> (which indicates the domain name verification stage) and <b>ValidateType</b> is set to <b>FILE</b> (which indicates file verification).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://example.com/.well-known/pki-validation/fileauth.txt">http://example.com/.well-known/pki-validation/fileauth.txt</a></para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The domain name to be verified when file verification is used for domain name verification. You must connect to the server corresponding to the domain name and create a specified file (that is, <b>Uri</b>) on the server.</para>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>domain_verify</b> (which indicates the domain name verification stage) and <b>ValidateType</b> is set to <b>FILE</b> (which indicates file verification).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The content of the certificate private key in PEM format. For more information about the PEM format and how to transform the certificate format (Convert the format of a certificate), refer to <a href="https://help.aliyun.com/document_detail/42214.html">What are the formats of mainstream digital certificates?</a>.</para>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>certificate</b> (which indicates that the certificate is issued).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN RSA PRIVATE KEY-----…… -----END RSA PRIVATE KEY-----</para>
        /// </summary>
        [NameInMap("PrivateKey")]
        [Validation(Required=false)]
        public string PrivateKey { get; set; }

        /// <summary>
        /// <para>The host record that you must configure when DNS verification is used for domain name verification.</para>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>domain_verify</b> (which indicates the domain name verification stage) and <b>ValidateType</b> is set to <b>DNS</b> (which indicates DNS verification).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>_dnsauth</para>
        /// </summary>
        [NameInMap("RecordDomain")]
        [Validation(Required=false)]
        public string RecordDomain { get; set; }

        /// <summary>
        /// <para>The type of the DNS record that you must add when DNS verification is used for domain name verification. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>TXT</b>: indicates a text record.</description></item>
        /// <item><description><b>CNAME</b>: indicates a canonical name (CNAME) record.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>domain_verify</b> (which indicates the domain name verification stage) and <b>ValidateType</b> is set to <b>DNS</b> (which indicates DNS verification).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>TXT</para>
        /// </summary>
        [NameInMap("RecordType")]
        [Validation(Required=false)]
        public string RecordType { get; set; }

        /// <summary>
        /// <para>The value of the DNS record that you must add when DNS verification is used for domain name verification.</para>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>domain_verify</b> (which indicates the domain name verification stage) and <b>ValidateType</b> is set to <b>DNS</b> (which indicates DNS verification).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20200420000000223erigacv46uhaubchcm0o7spxi7i2isvjq59mlx9lucnkqcy</para>
        /// </summary>
        [NameInMap("RecordValue")]
        [Validation(Required=false)]
        public string RecordValue { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>082FAB35-6AB9-4FD5-8750-D36673548E76</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the certificate application order. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>domain_verify</b>: <b>Pending verification</b>. This value indicates that you have not completed domain name verification after submitting the certificate application.</para>
        /// <remarks>
        /// <para>After you submit a certificate application, you must manually complete domain name ownership verification before the application can enter the review process. If you have not completed the domain name verification, you can refer to the response data of this operation to complete the verification.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para><b>process</b>: <b>Under review</b>. This value indicates that the certificate application is under review by the CA.</para>
        /// </description></item>
        /// <item><description><para><b>verify_fail</b>: <b>Review failed</b>. This value indicates that the certificate application failed the review.</para>
        /// <remarks>
        /// <para>The review may fail because the certificate application information you submitted is incorrect. We recommend that you call the <a href="https://help.aliyun.com/document_detail/455294.html">DeleteCertificateRequest</a> operation to delete the order that failed the review (deleted orders do not consume the quota of the certificate resource plan) and resubmit the certificate application.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para><b>certificate</b>: <b>Issued</b>. This value indicates that the certificate is issued.</para>
        /// </description></item>
        /// <item><description><para><b>payed</b>: <b>Pending application</b>. This value indicates that the certificate is pending application.</para>
        /// </description></item>
        /// <item><description><para><b>unknow</b>: <b>Unknown status</b>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>domain_verify</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The file that you must create on the domain name server when file verification is used for domain name verification. <b>Uri</b> includes the file path and name.</para>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>domain_verify</b> (which indicates the domain name verification stage) and <b>ValidateType</b> is set to <b>FILE</b> (which indicates file verification).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>/.well-known/pki-validation/fileauth.txt</para>
        /// </summary>
        [NameInMap("Uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

        /// <summary>
        /// <para>The domain name verification method selected when the certificate application is submitted. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>DNS</b>: indicates DNS verification. This method verifies domain name ownership by adding a specified DNS record for the domain name on the DNS management platform of the domain name.</description></item>
        /// <item><description><b>FILE</b>: indicates file verification. This method verifies domain name ownership by creating a specified file on the domain name server.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is returned only when <b>Type</b> is set to <b>domain_verify</b> (which indicates the domain name verification stage).</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>FILE</para>
        /// </summary>
        [NameInMap("ValidateType")]
        [Validation(Required=false)]
        public string ValidateType { get; set; }

    }

}
