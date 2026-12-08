// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class DescribeOfficeSiteIpv6InfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The IPv6 gateway and Internet bandwidth configurations of the office network.</para>
        /// </summary>
        [NameInMap("Ipv6Info")]
        [Validation(Required=false)]
        public DescribeOfficeSiteIpv6InfoResponseBodyIpv6Info Ipv6Info { get; set; }
        public class DescribeOfficeSiteIpv6InfoResponseBodyIpv6Info : TeaModel {
            /// <summary>
            /// <para>The IPv6 Internet bandwidth configured for the office network.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("Bandwidth")]
            [Validation(Required=false)]
            public int? Bandwidth { get; set; }

            /// <summary>
            /// <para>The billing method for the IPv6 Internet bandwidth.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PayByBandwidth</para>
            /// </summary>
            [NameInMap("InternetChargeType")]
            [Validation(Required=false)]
            public string InternetChargeType { get; set; }

            /// <summary>
            /// <para>The ID of the IPv6 gateway associated with the office network.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipv6gw-hp3rwmtmfhgis****</para>
            /// </summary>
            [NameInMap("Ipv6GatewayId")]
            [Validation(Required=false)]
            public string Ipv6GatewayId { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A87DBB05-653A-5E4B-B72B-5F4A1E07****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
