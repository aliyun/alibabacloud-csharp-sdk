// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class ListDeploymentJobCertResponseBody : TeaModel {
        /// <summary>
        /// <para>The data returned by the API operation.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListDeploymentJobCertResponseBodyData> Data { get; set; }
        public class ListDeploymentJobCertResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The public key algorithm of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RSA</para>
            /// </summary>
            [NameInMap("Algorithm")]
            [Validation(Required=false)]
            public string Algorithm { get; set; }

            /// <summary>
            /// <para>The ID of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>11174100</para>
            /// </summary>
            [NameInMap("CertId")]
            [Validation(Required=false)]
            public long? CertId { get; set; }

            /// <summary>
            /// <para>The certificate instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cas-ivauto-2crxzi</para>
            /// </summary>
            [NameInMap("CertInstanceId")]
            [Validation(Required=false)]
            public string CertInstanceId { get; set; }

            /// <summary>
            /// <para>The name of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cert-11488855</para>
            /// </summary>
            [NameInMap("CertName")]
            [Validation(Required=false)]
            public string CertName { get; set; }

            /// <summary>
            /// <para>The type of the certificate order. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>upload</b>: Uploaded certificate.</description></item>
            /// <item><description><b>buy</b>: Purchased certificate.</description></item>
            /// <item><description><b>free</b>: Free certificate for individual testing (available only on the China site).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>buy</para>
            /// </summary>
            [NameInMap("CertOrderType")]
            [Validation(Required=false)]
            public string CertOrderType { get; set; }

            /// <summary>
            /// <para>The type of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DV</para>
            /// </summary>
            [NameInMap("CertType")]
            [Validation(Required=false)]
            public string CertType { get; set; }

            /// <summary>
            /// <para>The common name of the certificate.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("CommonName")]
            [Validation(Required=false)]
            public string CommonName { get; set; }

            /// <summary>
            /// <para>Specifies whether the certificate is hosted. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Hosted.</description></item>
            /// <item><description><b>false</b>: Not hosted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("IsTrustee")]
            [Validation(Required=false)]
            public bool? IsTrustee { get; set; }

            /// <summary>
            /// <para>The month when the certificate is applied for.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("Month")]
            [Validation(Required=false)]
            public int? Month { get; set; }

            /// <summary>
            /// <para>The end time of the certificate validity period. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1683625266108</para>
            /// </summary>
            [NameInMap("NotAfterTime")]
            [Validation(Required=false)]
            public long? NotAfterTime { get; set; }

            /// <summary>
            /// <para>The start time of the certificate validity period. The value is a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1683625266108</para>
            /// </summary>
            [NameInMap("NotBeforeTime")]
            [Validation(Required=false)]
            public long? NotBeforeTime { get; set; }

            /// <summary>
            /// <para>The ID of the certificate order.</para>
            /// <remarks>
            /// <para>If CertId is returned, this parameter is not returned.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>6127067</para>
            /// </summary>
            [NameInMap("OrderId")]
            [Validation(Required=false)]
            public long? OrderId { get; set; }

            /// <summary>
            /// <para>The ID of the source account for sharing. This parameter is returned only for shared resources, not for self-owned resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("OwnerUserId")]
            [Validation(Required=false)]
            public long? OwnerUserId { get; set; }

            /// <summary>
            /// <para>The Subject Alternative Names (SANs) of the certificate.</para>
            /// </summary>
            [NameInMap("Sans")]
            [Validation(Required=false)]
            public List<string> Sans { get; set; }

            /// <summary>
            /// <para>The status code of the certificate. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>payed</b>: Paid and pending application.</description></item>
            /// <item><description><b>checking</b>: Under review.</description></item>
            /// <item><description><b>checkedFail</b>: Review failed.</description></item>
            /// <item><description><b>revoked</b>: Revoked.</description></item>
            /// <item><description><b>revokeChecking</b>: Revocation under review.</description></item>
            /// <item><description><b>issued</b>: Issued, excluding hosted issued certificates, certificates that are about to expire, expired certificates, and uploaded certificates.</description></item>
            /// <item><description><b>trustee</b>: Issued and hosted certificates.</description></item>
            /// <item><description><b>upload</b>: Uploaded certificates, excluding certificates that are about to expire and expired certificates.</description></item>
            /// <item><description><b>willExpired</b>: About to expire, including certificates issued in the console and uploaded certificates.</description></item>
            /// <item><description><b>expired</b>: Expired, including issued and uploaded certificates.</description></item>
            /// <item><description><b>validity</b>: Valid, including all unexpired and unrevoked certificates.</description></item>
            /// <item><description><b>refund</b>: Refunded.</description></item>
            /// <item><description><b>closed</b>: Closed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>issued</para>
            /// </summary>
            [NameInMap("StatusCode")]
            [Validation(Required=false)]
            public string StatusCode { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. The ID is a unique identifier generated by Alibaba Cloud for the request and can be used to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15C66C7B-671A-4297-9187-2C4477247A74</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
