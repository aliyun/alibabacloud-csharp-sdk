// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class CreateClientCertificateRequest : TeaModel {
        /// <summary>
        /// <para>The expiration time of the client certificate. The value is a UNIX timestamp. Unit: seconds.</para>
        /// <remarks>
        /// <para>The <b>BeforeTime</b> and <b>AfterTime</b> parameters must be both empty or both specified.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1665819958</para>
        /// </summary>
        [NameInMap("AfterTime")]
        [Validation(Required=false)]
        public long? AfterTime { get; set; }

        /// <summary>
        /// <para>The key algorithm of the client certificate. The key algorithm is in the <c>&lt;Encryption algorithm&gt;_&lt;Key length&gt;</c> format. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RSA_1024</b>: Corresponds to the Sha256WithRSA signature algorithm.</description></item>
        /// <item><description><b>RSA_2048</b>: Corresponds to the Sha256WithRSA signature algorithm.</description></item>
        /// <item><description><b>RSA_4096</b>: Corresponds to the Sha256WithRSA signature algorithm.</description></item>
        /// <item><description><b>ECC_256</b>: Corresponds to the Sha256WithECDSA signature algorithm.</description></item>
        /// <item><description><b>ECC_384</b>: Corresponds to the Sha256WithECDSA signature algorithm.</description></item>
        /// <item><description><b>ECC_512</b>: Corresponds to the Sha256WithECDSA signature algorithm.</description></item>
        /// <item><description><b>SM2_256</b>: Corresponds to the SM3WithSM2 signature algorithm.</description></item>
        /// </list>
        /// <para>The encryption algorithm of the client certificate must be the same as that of the subordinate CA certificate, but the key length can be different. For example, if the key algorithm of the subordinate CA certificate is RSA_2048, the key algorithm of the client certificate must be RSA_1024, RSA_2048, or RSA_4096.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/465954.html">DescribeCACertificate</a> to query the key algorithm of the subordinate CA certificate.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>RSA_2048</para>
        /// </summary>
        [NameInMap("Algorithm")]
        [Validation(Required=false)]
        public string Algorithm { get; set; }

        /// <summary>
        /// <para>The name of the issued certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cert-name</para>
        /// </summary>
        [NameInMap("AliasName")]
        [Validation(Required=false)]
        public string AliasName { get; set; }

        /// <summary>
        /// <para>The asynchronous processing flag. If you set this parameter to true, the backend service applies for the certificate asynchronously. After the request is submitted, you can call the ListClientCertificate operation to obtain the latest certificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("AsynchronousFlag")]
        [Validation(Required=false)]
        public bool? AsynchronousFlag { get; set; }

        /// <summary>
        /// <para>The issuance time of the client certificate. The value is a UNIX timestamp. The default value is the time when you call this operation. Unit: seconds.</para>
        /// <remarks>
        /// <para>The <b>BeforeTime</b> and <b>AfterTime</b> parameters must be both empty or both specified.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1634283958</para>
        /// </summary>
        [NameInMap("BeforeTime")]
        [Validation(Required=false)]
        public long? BeforeTime { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>create-client-cert-20261110-3a8f6c1d</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The name of the certificate subject. The subject of a client authentication certificate is typically a natural person, company, organization, or application. Enter the common name of the subject. Examples: Zhang San, Alibaba, Alibaba Cloud Cryptography Platform, and Tmall Genie.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun</para>
        /// </summary>
        [NameInMap("CommonName")]
        [Validation(Required=false)]
        public string CommonName { get; set; }

        /// <summary>
        /// <para>The country or region. Default value: CN.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CN</para>
        /// </summary>
        [NameInMap("Country")]
        [Validation(Required=false)]
        public string Country { get; set; }

        /// <summary>
        /// <para>The custom identifier, which serves as a unique key.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>6bb538d538c70c01f81jh2</b></b></para>
        /// </summary>
        [NameInMap("CustomIdentifier")]
        [Validation(Required=false)]
        public string CustomIdentifier { get; set; }

        /// <summary>
        /// <para>The validity period of the client certificate. Unit: days.
        /// The <b>Days</b>, <b>BeforeTime</b>, and <b>AfterTime</b> parameters cannot be left empty at the same time. The <b>BeforeTime</b> and <b>AfterTime</b> parameters must be both empty or both specified. The configuration instructions are as follows:</para>
        /// <list type="bullet">
        /// <item><description>If you specify the <b>Days</b> parameter, you can choose to specify both the <b>BeforeTime</b> and <b>AfterTime</b> parameters or leave them empty.</description></item>
        /// <item><description>If you do not specify the <b>Days</b> parameter, you must specify both the <b>BeforeTime</b> and <b>AfterTime</b> parameters.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you specify the <b>Days</b>, <b>BeforeTime</b>, and <b>AfterTime</b> parameters at the same time, the validity period of the client certificate is subject to the value of the <b>Days</b> parameter.</description></item>
        /// </list>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>The validity period of the client certificate cannot exceed the validity period of the subordinate CA certificate. You can call <a href="https://help.aliyun.com/document_detail/465954.html">DescribeCACertificate</a> to view the validity period of the subordinate CA certificate.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>365</para>
        /// </summary>
        [NameInMap("Days")]
        [Validation(Required=false)]
        public int? Days { get; set; }

        /// <summary>
        /// <para>Specifies whether to include the Certificate Revocation List (CRL) URL. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: No.</description></item>
        /// <item><description><b>1</b>: Yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EnableCrl")]
        [Validation(Required=false)]
        public long? EnableCrl { get; set; }

        /// <summary>
        /// <para>Specifies whether to immediately return the digital certificate. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: Does not return the certificate. This is the default value.</description></item>
        /// <item><description><b>1</b>: Returns the certificate.</description></item>
        /// <item><description><b>2</b>: Returns the certificate and its certificate chain.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Immediately")]
        [Validation(Required=false)]
        public int? Immediately { get; set; }

        /// <summary>
        /// <para>The name of the city where the organization is located. Chinese and English characters are supported. The default value is the name of the city where the organization of the subordinate CA certificate that issues the certificate is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou</para>
        /// </summary>
        [NameInMap("Locality")]
        [Validation(Required=false)]
        public string Locality { get; set; }

        /// <summary>
        /// <para>The purchase duration of the certificate. Unit: months.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Months")]
        [Validation(Required=false)]
        public int? Months { get; set; }

        /// <summary>
        /// <para>The name of the organization. Default value: Alibaba Inc.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("Organization")]
        [Validation(Required=false)]
        public string Organization { get; set; }

        /// <summary>
        /// <para>The name of the organizational unit. Default value: Aliyun CDN.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IT</para>
        /// </summary>
        [NameInMap("OrganizationUnit")]
        [Validation(Required=false)]
        public string OrganizationUnit { get; set; }

        /// <summary>
        /// <para>The unique identifier of the subordinate CA certificate that issues the certificate. The private CA instance (PrivateCaInstanceId) bound to the subordinate CA must be valid and not expired.</para>
        /// <remarks>
        /// <para>You can call [DescribeCACertificateList] to query the unique identifier of the subordinate CA certificate.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>273ae6bb538d538c70c01f81jh2****</para>
        /// </summary>
        [NameInMap("ParentIdentifier")]
        [Validation(Required=false)]
        public string ParentIdentifier { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek****wia</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The type of the Subject Alternative Name (SAN) extension supported by the client certificate. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Email address.</description></item>
        /// <item><description><b>6</b>: Uniform Resource Identifier (URI).</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SanType")]
        [Validation(Required=false)]
        public int? SanType { get; set; }

        /// <summary>
        /// <para>The specific extension information of the client certificate. You can specify multiple extensions. Separate multiple extensions with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:somebody@example.com">somebody@example.com</a></para>
        /// </summary>
        [NameInMap("SanValue")]
        [Validation(Required=false)]
        public string SanValue { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The name of the province, municipality, or autonomous region where the organization is located. Chinese and English characters are supported. The default value is the name of the province, municipality, or autonomous region where the organization of the subordinate CA certificate that issues the certificate is located.
        /// &lt;props=&quot;intl&quot;&gt;The name of the province or state where the organization is located. Chinese and English characters are supported. The default value is the name of the province or state where the organization of the subordinate CA certificate that issues the certificate is located.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zhejiang</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<CreateClientCertificateRequestTags> Tags { get; set; }
        public class CreateClientCertificateRequestTags : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>account</para>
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
        /// <para>The purchase duration of the certificate. Unit: years.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Years")]
        [Validation(Required=false)]
        public int? Years { get; set; }

    }

}
