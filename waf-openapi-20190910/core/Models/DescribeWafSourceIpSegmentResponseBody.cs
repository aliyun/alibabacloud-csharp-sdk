// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeWafSourceIpSegmentResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of CIDR blocks of back-to-origin IP addresses used by IPv6 protection clusters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39.XXX.XXX.0/24,……,2408:400a:XXXX:XXXX::/56</para>
        /// </summary>
        [NameInMap("IpV6s")]
        [Validation(Required=false)]
        public string IpV6s { get; set; }

        /// <summary>
        /// <para>The list of CIDR blocks of back-to-origin IP addresses used by IPv4 protection clusters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>47.XXX.XXX.192/26,……,47.XXX.XXX.0/24</para>
        /// </summary>
        [NameInMap("Ips")]
        [Validation(Required=false)]
        public string Ips { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AB2F5E31-EE96-4FD7-9560-45FF****77FF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
