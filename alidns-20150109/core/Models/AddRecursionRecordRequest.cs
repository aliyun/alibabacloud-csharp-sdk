// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class AddRecursionRecordRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can generate the value on your client, but you must ensure that it is unique among different requests. The token can only contain ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6447728c8578e66aacf062d2df4446dc</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The priority of the MX record. A smaller value indicates a higher priority. Valid values: 1 to 99.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        /// <summary>
        /// <para>The DNS resolution line. Default value: <b>default</b>. For more information, see:</para>
        /// <para>&lt;props=&quot;china&quot;&gt;<a href="https://help.aliyun.com/document_detail/29807.html">DNS resolution lines</a></para>
        /// <para>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/doc-detail/29807.htm">DNS resolution lines</a></para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("RequestSource")]
        [Validation(Required=false)]
        public string RequestSource { get; set; }

        /// <summary>
        /// <para>The host record. The host record is the prefix of the domain name. Common values include www, @, * (wildcard DNS resolution), and mail (commonly used for email).</para>
        /// <para>For example, to resolve @.example.com, set the host record to &quot;@&quot; instead of leaving it empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>www</para>
        /// </summary>
        [NameInMap("Rr")]
        [Validation(Required=false)]
        public string Rr { get; set; }

        /// <summary>
        /// <para>The time-to-live (TTL) of the DNS record in the local cache. Valid values: 5, 30, 60, 3600 (1 hour), 43200 (12 hours), and 86400 (24 hours). Unit: seconds. Default value: 60.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Ttl")]
        [Validation(Required=false)]
        public int? Ttl { get; set; }

        /// <summary>
        /// <para>The type of the DNS record. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>A: IPv4 record. Maps a domain name to an IPv4 address.</description></item>
        /// <item><description>AAAA: IPv6 record. Maps a domain name to an IPv6 address.</description></item>
        /// <item><description>CNAME: Canonical name record. Points a domain name to another domain name.</description></item>
        /// <item><description>MX: Mail exchange record. Points a domain name to a mail server address.</description></item>
        /// <item><description>TXT: Text record. Stores arbitrary human-readable text.</description></item>
        /// <item><description>SRV: Service record. Identifies a server that provides a specific service and is commonly used in directory management for Microsoft systems.</description></item>
        /// <item><description>NS: Name server record. Delegates a subdomain to another DNS service provider for resolution.</description></item>
        /// <item><description>CAA: Certification Authority Authorization record. Restricts the certificate authorities that can issue certificates for a domain name.</description></item>
        /// <item><description>URL: URL forwarding record. Redirects a domain name to another existing website.</description></item>
        /// <item><description>SVCB: Service binding record. Discloses supported protocols and service parameters through DNS records for service discovery.</description></item>
        /// <item><description>HTTPS: HTTPS record. Specifies secure HTTPS connection protocols and the optimal service site address for HTTPS services.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>A</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The IP address of the client.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.0.1</para>
        /// </summary>
        [NameInMap("UserClientIp")]
        [Validation(Required=false)]
        public string UserClientIp { get; set; }

        /// <summary>
        /// <para>The value of the DNS record. Specify the value based on the DNS record type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.1.1.1</para>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public string Value { get; set; }

        /// <summary>
        /// <para>The weight of the DNS record. Valid values: integers from 1 to 100. Default value: 1. You can set different weights for addresses to return them based on the weight ratio in DNS queries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Weight")]
        [Validation(Required=false)]
        public int? Weight { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>173671468000011</para>
        /// </summary>
        [NameInMap("ZoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
