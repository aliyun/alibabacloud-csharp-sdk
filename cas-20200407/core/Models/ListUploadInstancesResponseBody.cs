// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class ListUploadInstancesResponseBody : TeaModel {
        /// <summary>
        /// <para>The instances.</para>
        /// </summary>
        [NameInMap("InstanceList")]
        [Validation(Required=false)]
        public List<ListUploadInstancesResponseBodyInstanceList> InstanceList { get; set; }
        public class ListUploadInstancesResponseBodyInstanceList : TeaModel {
            /// <summary>
            /// <para>The key algorithm used for the CSR. Valid values: RSA, ECC, and SM2.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RSA_2048</para>
            /// </summary>
            [NameInMap("Algorithm")]
            [Validation(Required=false)]
            public string Algorithm { get; set; }

            /// <summary>
            /// <para>All domain names.</para>
            /// 
            /// <b>Example:</b>
            /// <para>*.zlketang.com,zlketang.com</para>
            /// </summary>
            [NameInMap("AllDomain")]
            [Validation(Required=false)]
            public string AllDomain { get; set; }

            /// <summary>
            /// <para>The CA brand. Valid values: WoSign, CFCA, DigiCert, GeoTrust, GlobalSign, vTrus, and Alibaba.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DigiCert</para>
            /// </summary>
            [NameInMap("Brand")]
            [Validation(Required=false)]
            public string Brand { get; set; }

            /// <summary>
            /// <para>The ID of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>18541349</para>
            /// </summary>
            [NameInMap("CertificateId")]
            [Validation(Required=false)]
            public long? CertificateId { get; set; }

            /// <summary>
            /// <para>The name of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cert-13216408</para>
            /// </summary>
            [NameInMap("CertificateName")]
            [Validation(Required=false)]
            public string CertificateName { get; set; }

            /// <summary>
            /// <para>The status of the certificate. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>issued</b>: Issued.</description></item>
            /// <item><description><b>revoked</b>: Revoked.</description></item>
            /// <item><description><b>willExpire</b>: Expiring soon.</description></item>
            /// <item><description><b>expired</b>: Expired.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>issued</para>
            /// </summary>
            [NameInMap("CertificateStatus")]
            [Validation(Required=false)]
            public string CertificateStatus { get; set; }

            /// <summary>
            /// <para>The domain name bound to the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test.com</para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>The ID of the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cas_dv-cn-123</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The issuer.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Sectigo Limited</para>
            /// </summary>
            [NameInMap("Issuer")]
            [Validation(Required=false)]
            public string Issuer { get; set; }

            /// <summary>
            /// <para>The key length.</para>
            /// <list type="bullet">
            /// <item><description>For the RSA algorithm, the key length is typically 2048, 3072, or 4096.</description></item>
            /// <item><description>For the ECC and SM2 algorithms, the key length is typically 256.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2048</para>
            /// </summary>
            [NameInMap("KeySize")]
            [Validation(Required=false)]
            public int? KeySize { get; set; }

            /// <summary>
            /// <para>The name of the contact.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Wang Ao</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The end time of the certificate validity period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1800143999000</para>
            /// </summary>
            [NameInMap("NotAfter")]
            [Validation(Required=false)]
            public long? NotAfter { get; set; }

            /// <summary>
            /// <para>The start time of the certificate validity period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1774848538000</para>
            /// </summary>
            [NameInMap("NotBefore")]
            [Validation(Required=false)]
            public long? NotBefore { get; set; }

            /// <summary>
            /// <para>The ID of the resource group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The Subject Alternative Names (SANs) of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2019052465390263.ao.yrt-tech.com,<a href="http://www.2019052465390263.ao.yrt-tech.com">www.2019052465390263.ao.yrt-tech.com</a></para>
            /// </summary>
            [NameInMap("Sans")]
            [Validation(Required=false)]
            public string Sans { get; set; }

            /// <summary>
            /// <para>The instance status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>inactive</b>: Pending use.</description></item>
            /// <item><description><b>pending</b>: Under review. The latest certificate is committed for review.</description></item>
            /// <item><description><b>willExpire</b>: Expiring soon.</description></item>
            /// <item><description><b>expired</b>: Expired.</description></item>
            /// <item><description><b>refund</b>: Refunded.</description></item>
            /// <item><description><b>normal</b>: Normal.</description></item>
            /// <item><description><b>closed</b>: Shutdown and unavailable.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>inactive</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>Specifies whether hosting is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Yes.</description></item>
            /// <item><description>0: No.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TrusteeFlag")]
            [Validation(Required=false)]
            public int? TrusteeFlag { get; set; }

            /// <summary>
            /// <para>The number of cloud services where the certificate is deployed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("UpdatedCount")]
            [Validation(Required=false)]
            public int? UpdatedCount { get; set; }

            /// <summary>
            /// <para>The primary key of the uploaded instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>17893</para>
            /// </summary>
            [NameInMap("UploadInstanceId")]
            [Validation(Required=false)]
            public long? UploadInstanceId { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of entries to return per page. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to start the next query. An empty value indicates that no more results are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1d2db86sca4384811e0b5e8707e68181f</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5D97F21E-2B95-4EA9-8A9B-2759E04A5B4C</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>23</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
