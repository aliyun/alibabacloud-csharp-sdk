// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class CreateCustomCertificateRequest : TeaModel {
        /// <summary>
        /// <para>The pass-through parameter. Call example:
        /// <c>  {     &quot;apiPassthrough&quot;: {       &quot;extensions&quot;: {         &quot;keyUsage&quot;: {           &quot;digitalSignature&quot;: true,           &quot;keyEncipherment&quot;: true         },         &quot;extendedKeyUsages&quot;: [&quot;serverAuth&quot;, &quot;clientAuth&quot;],         &quot;subjectAlternativeNames&quot;: [           {&quot;type&quot;: &quot;dNSName&quot;, &quot;value&quot;: &quot;www.example.com&quot;},           {&quot;type&quot;: &quot;dNSName&quot;, &quot;value&quot;: &quot;example.com&quot;},           {&quot;type&quot;: &quot;iPAddress&quot;, &quot;value&quot;: &quot;192.168.1.1&quot;}         ],         &quot;criticals&quot;: [&quot;ExtendedKeyUsages&quot;]       }     }   }</c></para>
        /// </summary>
        [NameInMap("ApiPassthrough")]
        [Validation(Required=false)]
        public CreateCustomCertificateRequestApiPassthrough ApiPassthrough { get; set; }
        public class CreateCustomCertificateRequestApiPassthrough : TeaModel {
            /// <summary>
            /// <para>The certificate extensions.</para>
            /// </summary>
            [NameInMap("Extensions")]
            [Validation(Required=false)]
            public CreateCustomCertificateRequestApiPassthroughExtensions Extensions { get; set; }
            public class CreateCustomCertificateRequestApiPassthroughExtensions : TeaModel {
                /// <summary>
                /// <para>Controls the critical flag of the extension. If a parameter is required, the criticals list includes the parameter name.</para>
                /// </summary>
                [NameInMap("Criticals")]
                [Validation(Required=false)]
                public List<string> Criticals { get; set; }

                /// <summary>
                /// <para>The extended key usages. Type: List<String>. The following predefined names and custom OIDs are supported:</para>
                /// </summary>
                [NameInMap("ExtendedKeyUsages")]
                [Validation(Required=false)]
                public List<string> ExtendedKeyUsages { get; set; }

                /// <summary>
                /// <para>The key usage.</para>
                /// </summary>
                [NameInMap("KeyUsage")]
                [Validation(Required=false)]
                public CreateCustomCertificateRequestApiPassthroughExtensionsKeyUsage KeyUsage { get; set; }
                public class CreateCustomCertificateRequestApiPassthroughExtensionsKeyUsage : TeaModel {
                    /// <summary>
                    /// <para>Content commitment (non-repudiation). Originally named NonRepudiation. Allows the certificate key to be used for content commitment.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("ContentCommitment")]
                    [Validation(Required=false)]
                    public bool? ContentCommitment { get; set; }

                    /// <summary>
                    /// <para>Data encryption. Used to encrypt data.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("DataEncipherment")]
                    [Validation(Required=false)]
                    public bool? DataEncipherment { get; set; }

                    /// <summary>
                    /// <para>When KeyAgreement is true, used to mark that the certificate key can only be used for decryption.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("DecipherOnly")]
                    [Validation(Required=false)]
                    public bool? DecipherOnly { get; set; }

                    /// <summary>
                    /// <para>Digital signature. Allows the certificate private key to be used for digital signatures and the certificate public key to be used to verify digital signatures.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("DigitalSignature")]
                    [Validation(Required=false)]
                    public bool? DigitalSignature { get; set; }

                    /// <summary>
                    /// <para>When KeyAgreement is true, used to mark that the certificate key can only be used for encryption.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("EncipherOnly")]
                    [Validation(Required=false)]
                    public bool? EncipherOnly { get; set; }

                    /// <summary>
                    /// <para>Key agreement.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("KeyAgreement")]
                    [Validation(Required=false)]
                    public bool? KeyAgreement { get; set; }

                    /// <summary>
                    /// <para>Secret key encryption. Allows the certificate key to encrypt and protect other keys.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("KeyEncipherment")]
                    [Validation(Required=false)]
                    public bool? KeyEncipherment { get; set; }

                    /// <summary>
                    /// <para>Non-repudiation (equivalent to contentCommitment). Renamed to ContentCommitment in the X.509 standard.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("NonRepudiation")]
                    [Validation(Required=false)]
                    public bool? NonRepudiation { get; set; }

                }

                /// <summary>
                /// <para>The subject alternative names (SANs). Type: List&lt;Extensions.SubjectAlternativeName&gt;. Each item contains type (GeneralNameType enum) and value (string).</para>
                /// </summary>
                [NameInMap("SubjectAlternativeNames")]
                [Validation(Required=false)]
                public List<CreateCustomCertificateRequestApiPassthroughExtensionsSubjectAlternativeNames> SubjectAlternativeNames { get; set; }
                public class CreateCustomCertificateRequestApiPassthroughExtensionsSubjectAlternativeNames : TeaModel {
                    /// <summary>
                    /// <para>Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>otherName: A value starting with # indicates hex-encoded ASN1; otherwise, it is a UTF8String.</description></item>
                    /// <item><description>rfc822Name: Email address.</description></item>
                    /// <item><description>dNSName: Domain name.</description></item>
                    /// <item><description>directoryName: X.500 DN.</description></item>
                    /// <item><description>uniformResourceIdentifier: Uniform Resource Identifier (URI).</description></item>
                    /// <item><description>iPAddress: IP address.</description></item>
                    /// <item><description>registeredID: OID.</description></item>
                    /// </list>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>dNSName</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                    /// <summary>
                    /// <para>The value that conforms to the Type definition.</para>
                    /// <list type="bullet">
                    /// <item><description>otherName: A value starting with # indicates hex-encoded ASN1; otherwise, it is a UTF8String. Special processing for otherName: If the value starts with #, remove # and hex-decode it into an ASN1 structure (ASN1Primitive.fromByteArray). Otherwise, wrap it as DERUTF8String.</description></item>
                    /// <item><description>rfc822Name: Email address, such as <a href="mailto:user@example.com">user@example.com</a>.</description></item>
                    /// <item><description>dNSName: Domain name, such as <a href="http://www.example.com">www.example.com</a>.</description></item>
                    /// <item><description>directoryName: X.500 DN, such as CN=Test,O=Org.</description></item>
                    /// <item><description>uniformResourceIdentifier: URI, such as <a href="https://example.com">https://example.com</a>.</description></item>
                    /// <item><description>iPAddress: IP address, such as 192.168.1.1.</description></item>
                    /// <item><description>registeredID: OID, such as 1.2.3.4.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>rfc822Name:
                    /// example.aliyundoc.com</para>
                    /// <para>dNSName:
                    /// learn.aliyundoc.com</para>
                    /// <para>uniformResourceIdentifier:
                    /// acs:ecs:regionid:15619224785*****:instance/i-bp1bzvz55uz27hf*****</para>
                    /// <para>iPAddress:
                    /// 127.0.0.1</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

            }

            /// <summary>
            /// <para>The serial number of the custom certificate (must be a long integer).</para>
            /// 
            /// <b>Example:</b>
            /// <para>16889526086333</para>
            /// </summary>
            [NameInMap("SerialNumber")]
            [Validation(Required=false)]
            public string SerialNumber { get; set; }

            /// <summary>
            /// <para>The certificate subject name.</para>
            /// </summary>
            [NameInMap("Subject")]
            [Validation(Required=false)]
            public CreateCustomCertificateRequestApiPassthroughSubject Subject { get; set; }
            public class CreateCustomCertificateRequestApiPassthroughSubject : TeaModel {
                /// <summary>
                /// <para>The common name of the certificate subject.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("CommonName")]
                [Validation(Required=false)]
                public string CommonName { get; set; }

                /// <summary>
                /// <para>The country code. Use the two-letter country code defined in ISO 3166-1. For more information, see <a href="https://www.iso.org/obp/ui/#search/code/">ISO</a>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>CN</para>
                /// </summary>
                [NameInMap("Country")]
                [Validation(Required=false)]
                public string Country { get; set; }

                /// <summary>
                /// <para>The subject property of the custom certificate.</para>
                /// </summary>
                [NameInMap("CustomAttributes")]
                [Validation(Required=false)]
                public List<CreateCustomCertificateRequestApiPassthroughSubjectCustomAttributes> CustomAttributes { get; set; }
                public class CreateCustomCertificateRequestApiPassthroughSubjectCustomAttributes : TeaModel {
                    /// <summary>
                    /// <para>The custom attribute key, which must comply with industry standards. Examples:</para>
                    /// <list type="bullet">
                    /// <item><description>2.5.4.6: Country code</description></item>
                    /// <item><description>2.5.4.10: Organization</description></item>
                    /// <item><description>2.5.4.11: Organizational unit name</description></item>
                    /// <item><description>2.5.4.12: Title</description></item>
                    /// <item><description>2.5.4.3: Common name</description></item>
                    /// <item><description>2.5.4.9: Street</description></item>
                    /// <item><description>2.5.4.5: Serial number</description></item>
                    /// <item><description>2.5.4.7: Locality</description></item>
                    /// <item><description>2.5.4.8: State or province</description></item>
                    /// <item><description>1.3.6.1.4.1.37244.1.1: Matter certificate - Node ID</description></item>
                    /// <item><description>1.3.6.1.4.1.37244.1.5: Matter certificate - Fabric ID</description></item>
                    /// <item><description>1.3.6.1.4.1.37244.2.1: Matter certificate Vendor ID (VID)</description></item>
                    /// <item><description>1.3.6.1.4.1.37244.2.2: Matter certificate Product ID (PID)</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2.5.4.3</para>
                    /// </summary>
                    [NameInMap("ObjectIdentifier")]
                    [Validation(Required=false)]
                    public string ObjectIdentifier { get; set; }

                    /// <summary>
                    /// <para>The custom attribute value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Aliyun</para>
                    /// </summary>
                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public string Value { get; set; }

                }

                /// <summary>
                /// <para>The name of the city where the organization is located. Chinese and English characters are supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Hangzhou</para>
                /// </summary>
                [NameInMap("Locality")]
                [Validation(Required=false)]
                public string Locality { get; set; }

                /// <summary>
                /// <para>The organization name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>XXX Company</para>
                /// </summary>
                [NameInMap("Organization")]
                [Validation(Required=false)]
                public string Organization { get; set; }

                /// <summary>
                /// <para>The name of the department or branch under the organization.</para>
                /// 
                /// <b>Example:</b>
                /// <para>XXX Department</para>
                /// </summary>
                [NameInMap("OrganizationUnit")]
                [Validation(Required=false)]
                public string OrganizationUnit { get; set; }

                /// <summary>
                /// <para>&lt;props=&quot;china&quot;&gt;The name of the province, municipality, or autonomous region where the organization associated with the CA certificate is located.
                /// &lt;props=&quot;intl&quot;&gt;The name of the province or state where the organization associated with the CA certificate is located.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhejiang Province</para>
                /// </summary>
                [NameInMap("State")]
                [Validation(Required=false)]
                public string State { get; set; }

            }

        }

        /// <summary>
        /// <para>The CSR content. You can generate a CSR by using the OpenSSL or Keytool tool. For more information, see <a href="https://help.aliyun.com/document_detail/42218.html">How to create a CSR file</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-----BEGIN CERTIFICATE REQUEST-----
        /// MIIBczCCARgCAQAwgYoxFDASBgNVBAMMC2FsaXl1bi50ZXN0MQ0wCwYDVQQ
        /// ...
        /// ...
        /// ...
        /// vbIgMQIhAKHDWD6/WAMbtezAt4bysJ/BZIDz1jPWuUR5GV4TJ/mS
        /// -----END CERTIFICATE REQUEST-----</para>
        /// </summary>
        [NameInMap("Csr")]
        [Validation(Required=false)]
        public string Csr { get; set; }

        /// <summary>
        /// <para>Specifies whether to include the CRL address. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: No.</description></item>
        /// <item><description>1: Yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EnableCrl")]
        [Validation(Required=false)]
        public long? EnableCrl { get; set; }

        /// <summary>
        /// <para>Specifies whether to obtain the certificate immediately. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Issues the certificate asynchronously.</description></item>
        /// <item><description>1: Issues the certificate immediately.</description></item>
        /// <item><description>2: Issues the certificate immediately and returns the CA certificate chain.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("Immediately")]
        [Validation(Required=false)]
        public int? Immediately { get; set; }

        /// <summary>
        /// <para>The CA certificate identifier. This parameter must point to a SUB_ROOT (end-entity) CA. If a ROOT CA is used, the API operation returns OperationDenied.NotSupport.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1ed4068c-6f1b-6deb-8e32-3f8439a851cb</para>
        /// </summary>
        [NameInMap("ParentIdentifier")]
        [Validation(Required=false)]
        public string ParentIdentifier { get; set; }

        /// <summary>
        /// <para>The resource group ID. You can obtain this ID by calling the <a href="https://help.aliyun.com/document_detail/2716559.html">ListResources</a> API operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek****wia</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<CreateCustomCertificateRequestTags> Tags { get; set; }
        public class CreateCustomCertificateRequestTags : TeaModel {
            /// <summary>
            /// <para>The tag key.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testKey</para>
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
        /// <para>The certificate validity period. The validity period cannot exceed the instance validity period. Both relative time and absolute time are supported.</para>
        /// <para>Relative time: The supported units are year, month, and day.</para>
        /// <list type="bullet">
        /// <item><description>Year: y</description></item>
        /// <item><description>Month: m</description></item>
        /// <item><description>Day: d</description></item>
        /// </list>
        /// <para>Absolute time: GMT time is used. Format: <c>yyyy-MM-dd\&quot;T\&quot;HH:mm:ss\&quot;Z\&quot;</c></para>
        /// <list type="bullet">
        /// <item><description>Specify the end time: $NotAfter</description></item>
        /// <item><description>Specify the start time and end time: $NotBefore/$NotAfter</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Relative time:
        /// ● 1y
        /// ● 3m
        /// ● 7d</para>
        /// <para>Absolute time:
        /// ● 2006-01-02T15:04:05Z
        /// ● 2006-01-02T15:04:05Z/2023-03-09T17:48:13Z</para>
        /// </summary>
        [NameInMap("Validity")]
        [Validation(Required=false)]
        public string Validity { get; set; }

        /// <summary>
        /// <para>The user-defined identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>XXX068c-6f1b-6deb-8e32-3f8439a8XXX</para>
        /// </summary>
        [NameInMap("customIdentifier")]
        [Validation(Required=false)]
        public string CustomIdentifier { get; set; }

    }

}
