// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribePdnsUdpIpSegmentsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of IP address segments.</para>
        /// </summary>
        [NameInMap("IpSegments")]
        [Validation(Required=false)]
        public List<DescribePdnsUdpIpSegmentsResponseBodyIpSegments> IpSegments { get; set; }
        public class DescribePdnsUdpIpSegmentsResponseBodyIpSegments : TeaModel {
            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-04-30 19:08:23</para>
            /// </summary>
            [NameInMap("CreateDate")]
            [Validation(Required=false)]
            public string CreateDate { get; set; }

            /// <summary>
            /// <para>The creation UNIX timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1718092411000</para>
            /// </summary>
            [NameInMap("CreateTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The record ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>210910498000011</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>39.165.97.159</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The subnet mask.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MD5</para>
            /// </summary>
            [NameInMap("Mask")]
            [Validation(Required=false)]
            public long? Mask { get; set; }

            /// <summary>
            /// <para>The name of the IP address segment.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ali</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The SecretKey for the UDP access IP address segment configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5cpxVpnSA-whK0lZzdfVJg</para>
            /// </summary>
            [NameInMap("SecretKey")]
            [Validation(Required=false)]
            public string SecretKey { get; set; }

            /// <summary>
            /// <para>The status of the IP address segment. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>active</b>: active.</description></item>
            /// <item><description><b>inuse</b>: in use.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>finacialLocked</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-05-30 20:08:23</para>
            /// </summary>
            [NameInMap("UpdateDate")]
            [Validation(Required=false)]
            public string UpdateDate { get; set; }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536E9CAD-DB30-4647-AC87-AA5CC38C5382</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

        /// <summary>
        /// <para>The total number of pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalPages")]
        [Validation(Required=false)]
        public string TotalPages { get; set; }

    }

}
