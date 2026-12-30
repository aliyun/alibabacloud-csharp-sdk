// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class CreateSubCACertificateRequest : TeaModel {
        /// <summary>
        /// <para>The key algorithm type of the subordinate CA certificate. The key algorithm is represented in the <Encryption algorithm>_<Key length> format. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RSA_1024</b>: corresponds to the Sha256WithRSA signature algorithm.</description></item>
        /// <item><description><b>RSA_2048</b>: corresponds to the Sha256WithRSA signature algorithm.</description></item>
        /// <item><description><b>RSA_4096</b>: corresponds to the Sha256WithRSA signature algorithm.</description></item>
        /// <item><description><b>ECC_256</b>: corresponds to the Sha256WithECDSA signature algorithm.</description></item>
        /// <item><description><b>SM2_256</b>: corresponds to the SM3WithSM2 signature algorithm.</description></item>
        /// </list>
        /// <para>The encryption algorithm of the subordinate CA certificate must be the same as that of the root CA certificate, but the key length can be different. For example, if the key algorithm of the root CA certificate is <b>RSA_2048</b>, the key algorithm of the subordinate CA certificate must be <b>RSA_1024</b>, <b>RSA_2048</b>, or <b>RSA_4096</b>.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/465954.html">DescribeCACertificate</a> to query the key algorithm of the root CA certificate.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RSA_2048</para>
        /// </summary>
        [NameInMap("Algorithm")]
        [Validation(Required=false)]
        public string Algorithm { get; set; }

        /// <summary>
        /// <para>The maximum validity period of the issued certificate, which is specified by the certMaxTime parameter of the CA. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("CertMaxTime")]
        [Validation(Required=false)]
        public int? CertMaxTime { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can use the client to generate the value, but you must ensure that it is unique among different requests. The token can contain a maximum of 64 ASCII characters and cannot contain non-ASCII characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>create-sub-ca-20261110-6e2b9f4a</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The common name or abbreviation of the organization. Chinese and English characters are supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Aliyun</para>
        /// </summary>
        [NameInMap("CommonName")]
        [Validation(Required=false)]
        public string CommonName { get; set; }

        /// <summary>
        /// <para>The code of the country or region where the organization is located, represented by a two-letter or three-letter uppercase English abbreviation. For example, <b>CN</b> indicates China, and <b>US</b> indicates the United States.</para>
        /// <para>For more information about country codes, see the <b>International codes</b> section in <a href="https://help.aliyun.com/document_detail/198289.html">Manage company information</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CN</para>
        /// </summary>
        [NameInMap("CountryCode")]
        [Validation(Required=false)]
        public string CountryCode { get; set; }

        /// <summary>
        /// <para>The validity period of the CRL. Valid values: 1 to 365. Unit: days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("CrlDay")]
        [Validation(Required=false)]
        public int? CrlDay { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the Certificate Revocation List (CRL) service. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>false: No.</description></item>
        /// <item><description>true: Yes.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableCrl")]
        [Validation(Required=false)]
        public bool? EnableCrl { get; set; }

        /// <summary>
        /// <para>The extended key usages.</para>
        /// </summary>
        [NameInMap("ExtendedKeyUsages")]
        [Validation(Required=false)]
        public List<string> ExtendedKeyUsages { get; set; }

        /// <summary>
        /// <para>The name of the city where the organization is located. Chinese and English characters are supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou</para>
        /// </summary>
        [NameInMap("Locality")]
        [Validation(Required=false)]
        public string Locality { get; set; }

        /// <summary>
        /// <para>The name of the organization (corresponding to your enterprise or institution) associated with the subordinate CA certificate. Chinese and English characters are supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba</para>
        /// </summary>
        [NameInMap("Organization")]
        [Validation(Required=false)]
        public string Organization { get; set; }

        /// <summary>
        /// <para>The name of the department or branch under the organization. Chinese and English characters are supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Security</para>
        /// </summary>
        [NameInMap("OrganizationUnit")]
        [Validation(Required=false)]
        public string OrganizationUnit { get; set; }

        /// <summary>
        /// <para>The unique identifier of the root CA certificate.</para>
        /// <remarks>
        /// <para>You can call <a href="https://help.aliyun.com/document_detail/465957.html">DescribeCACertificateList</a> to query the unique identifiers of all CA certificates.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1a83bcbb89e562885e40aa0108f5****</para>
        /// </summary>
        [NameInMap("ParentIdentifier")]
        [Validation(Required=false)]
        public string ParentIdentifier { get; set; }

        /// <summary>
        /// <para>The path length constraint of the certificate. Default value: 0.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("PathLenConstraint")]
        [Validation(Required=false)]
        public int? PathLenConstraint { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-ae****vty</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The name of the province, municipality, or autonomous region where the organization is located. Chinese and English characters are supported.
        /// &lt;props=&quot;intl&quot;&gt;The name of the province or state where the organization is located. Chinese and English characters are supported.</para>
        /// <para>This parameter is required.</para>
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
        public List<CreateSubCACertificateRequestTags> Tags { get; set; }
        public class CreateSubCACertificateRequestTags : TeaModel {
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
            /// <para>test</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The validity period of the subordinate CA certificate. Unit: years.</para>
        /// <para>Set this parameter to a value from 5 to 10.</para>
        /// <remarks>
        /// <para>The validity period of the subordinate CA certificate cannot exceed the validity period of the root CA certificate. You can call <a href="https://help.aliyun.com/document_detail/465954.html">DescribeCACertificate</a> to query the validity period of the root CA certificate.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Years")]
        [Validation(Required=false)]
        public int? Years { get; set; }

    }

}
