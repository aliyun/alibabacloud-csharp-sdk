// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200630.Models
{
    public class GetCAInstanceStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The status details of the private CA instance.</para>
        /// </summary>
        [NameInMap("InstanceStatusList")]
        [Validation(Required=false)]
        public List<GetCAInstanceStatusResponseBodyInstanceStatusList> InstanceStatusList { get; set; }
        public class GetCAInstanceStatusResponseBodyInstanceStatusList : TeaModel {
            /// <summary>
            /// <para>The expiration date of the private CA certificate. The value is a UNIX timestamp in milliseconds.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the <b>Status</b> is <b>USED</b> (the private CA instance is enabled) or <b>REVOKE</b> (the private CA instance is revoked).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1792944000000</para>
            /// </summary>
            [NameInMap("AfterTime")]
            [Validation(Required=false)]
            public long? AfterTime { get; set; }

            /// <summary>
            /// <para>The issuance date of the private CA certificate. The value is a UNIX timestamp in milliseconds.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the <b>Status</b> is <b>USED</b> (the private CA instance is enabled) or <b>REVOKE</b> (the private CA instance is revoked).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1635177600000</para>
            /// </summary>
            [NameInMap("BeforeTime")]
            [Validation(Required=false)]
            public long? BeforeTime { get; set; }

            /// <summary>
            /// <para>The number of certificates that have been issued by the private CA instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("CertIssuedCount")]
            [Validation(Required=false)]
            public int? CertIssuedCount { get; set; }

            /// <summary>
            /// <para>The total number of certificates that the private CA instance can issue.</para>
            /// <para>For a private root CA instance whose <b>Type</b> is <b>ROOT</b>, this parameter indicates the number of subordinate CA certificates that can be issued.
            /// For a private subordinate CA instance whose <b>Type</b> is <b>SUB_ROOT</b>, this parameter indicates the total number of client certificates and server certificates that can be issued.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("CertTotalCount")]
            [Validation(Required=false)]
            public int? CertTotalCount { get; set; }

            /// <summary>
            /// <para>The unique identifier of the private CA certificate.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the <b>Status</b> is <b>USED</b> (the private CA instance is enabled) or <b>REVOKE</b> (the private CA instance is revoked).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>a7bb2dd212a2112128cd5cc9b753****</para>
            /// </summary>
            [NameInMap("Identifier")]
            [Validation(Required=false)]
            public string Identifier { get; set; }

            /// <summary>
            /// <para>The ID of the private CA instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cas-member-0hmi****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The Alibaba Cloud account ID of the CA owner. This parameter is returned only when the CA is shared by another account to the current account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("OwnerUserId")]
            [Validation(Required=false)]
            public long? OwnerUserId { get; set; }

            /// <summary>
            /// <para>The status of the private CA instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>BUY</b>: Purchased but not enabled.</description></item>
            /// <item><description><b>USED</b>: Enabled.</description></item>
            /// <item><description><b>REFUND</b>: Refunded.</description></item>
            /// <item><description><b>REVOKE</b>: Revoked.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>USED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The type of the private CA instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ROOT</b>: Root CA instance.</description></item>
            /// <item><description><b>SUB_ROOT</b>: Subordinate CA instance.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ROOT</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The expiration date of the private CA instance. The value is a UNIX timestamp in milliseconds.</para>
            /// <remarks>
            /// <para>This parameter corresponds to the subscription duration that you selected when you purchased the private CA instance, which is the validity period of the Private Certificate Authority.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1637251200000</para>
            /// </summary>
            [NameInMap("UseExpireTime")]
            [Validation(Required=false)]
            public long? UseExpireTime { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25589516-2A56-5159-AB88-4A1D9824E183</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
