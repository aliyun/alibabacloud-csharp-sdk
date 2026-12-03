// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class DedicatedIpNonePoolListResponseBody : TeaModel {
        /// <summary>
        /// <para>The information about the IP addresses that are not added to the IP pool.</para>
        /// </summary>
        [NameInMap("Ips")]
        [Validation(Required=false)]
        public List<DedicatedIpNonePoolListResponseBodyIps> Ips { get; set; }
        public class DedicatedIpNonePoolListResponseBodyIps : TeaModel {
            /// <summary>
            /// <para>The instance ID of the purchased instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dmipsg15cdc5517xxxxxx696b25f47xxx8627f</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.20.2.246</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ap-southeast-1a</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>53A4BD94-03B9-5D53-B8D7-19F200908C81</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
