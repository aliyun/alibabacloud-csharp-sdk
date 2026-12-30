// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EPG20260715.Models
{
    public class ListEgressProxyIpPoolsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of egress proxy IP pools.</para>
        /// </summary>
        [NameInMap("EgressProxyIpPools")]
        [Validation(Required=false)]
        public List<ListEgressProxyIpPoolsResponseBodyEgressProxyIpPools> EgressProxyIpPools { get; set; }
        public class ListEgressProxyIpPoolsResponseBodyEgressProxyIpPools : TeaModel {
            /// <summary>
            /// <para>The address type of the egress proxy IP pool. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Intranet</b>: Private network address. Only private network IPv4 addresses (PrivateIpv4Address) in a vSwitch can be added.</para>
            /// </description></item>
            /// <item><description><para><b>Internet</b>: Public IP address. Only elastic IP addresses (EipAllocationId) can be added.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Intranet</para>
            /// </summary>
            [NameInMap("AddressType")]
            [Validation(Required=false)]
            public string AddressType { get; set; }

            /// <summary>
            /// <para>The time when the egress proxy IP pool was created. The time is displayed in UTC in the <c>YYYY-MM-DDThh:mm:ssZ</c> format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2022-07-02T02:49:05Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The description of the egress proxy IP pool. The description must be 2 to 256 characters in length and can contain letters and Chinese characters. It can also contain digits, commas (,), periods (.), semicolons (;), forward slashes (/), at signs (@), underscores (_), and hyphens (-).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testEpg</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the egress proxy gateway to which the egress proxy IP pool belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>epg-gw80bb6a94f835db****</para>
            /// </summary>
            [NameInMap("EgressProxyGatewayId")]
            [Validation(Required=false)]
            public string EgressProxyGatewayId { get; set; }

            /// <summary>
            /// <para>The ID of the egress proxy IP pool.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eppool-gw80d96a96ca0b00****</para>
            /// </summary>
            [NameInMap("EgressProxyIpPoolId")]
            [Validation(Required=false)]
            public string EgressProxyIpPoolId { get; set; }

            /// <summary>
            /// <para>The name of the egress proxy IP pool. The name must be 2 to 128 characters in length, and must start with a letter or a Chinese character. It can contain digits, periods (.), underscores (_), and hyphens (-).</para>
            /// 
            /// <b>Example:</b>
            /// <para>testEpg</para>
            /// </summary>
            [NameInMap("EgressProxyIpPoolName")]
            [Validation(Required=false)]
            public string EgressProxyIpPoolName { get; set; }

            /// <summary>
            /// <para>The hash factor used for consistent hashing scheduling. This parameter is returned only when the Scheduler parameter is set to ConsistentHash. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>SourceIP</b>: Source IP address.</para>
            /// </description></item>
            /// <item><description><para><b>FiveTuple</b>: 5-tuple.</para>
            /// </description></item>
            /// <item><description><para><b>HttpHeader</b>: HTTP request header.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SourceIP</para>
            /// </summary>
            [NameInMap("HashFactor")]
            [Validation(Required=false)]
            public string HashFactor { get; set; }

            /// <summary>
            /// <para>The name of the custom hash request header. This parameter is returned only when the HashFactor parameter is set to HttpHeader.</para>
            /// 
            /// <b>Example:</b>
            /// <para>X-Forwarded-For</para>
            /// </summary>
            [NameInMap("HashHeaderName")]
            [Validation(Required=false)]
            public string HashHeaderName { get; set; }

            /// <summary>
            /// <para>The scheduling algorithm for egress IP addresses, which determines how an egress IP address is selected from the IP pool. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Random</b>: Random scheduling.</para>
            /// </description></item>
            /// <item><description><para><b>ConsistentHash</b>: Consistent hashing. If this value is used, the HashFactor parameter is also returned.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Random</para>
            /// </summary>
            [NameInMap("Scheduler")]
            [Validation(Required=false)]
            public string Scheduler { get; set; }

            /// <summary>
            /// <para>The status of the egress proxy IP pool. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Provisioning</b>: The IP pool is being created.</para>
            /// </description></item>
            /// <item><description><para><b>Available</b>: The IP pool is available.</para>
            /// </description></item>
            /// <item><description><para><b>Configuring</b>: The IP pool is being modified.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Available</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The list of tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListEgressProxyIpPoolsResponseBodyEgressProxyIpPoolsTags> Tags { get; set; }
            public class ListEgressProxyIpPoolsResponseBodyEgressProxyIpPoolsTags : TeaModel {
                /// <summary>
                /// <para>The tag key. The key can be up to 128 characters in length, and cannot start with <c>aliyun</c> or <c>acs:</c>. It cannot contain <c>http://</c> or <c>https://</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testKey</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value. The value can be up to 256 characters in length, and cannot contain <c>http://</c> or <c>https://</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>testValue</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

        }

        /// <summary>
        /// <para>The maximum number of entries returned per page in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If NextToken is empty, no next query is required.</description></item>
        /// <item><description>If NextToken has a value, the value is the token for the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f8****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>C79118A9-CA6D-5359-B53E-111BE8A03DCF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of egress proxy IP pools that meet the conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
