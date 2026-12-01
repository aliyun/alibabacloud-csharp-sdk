// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamDiscoveredIpAddressesRequest : TeaModel {
        /// <summary>
        /// <para>The CIDR block to search for used IP addresses in a VPC or vSwitch. To query a specific IP address, use a /32 prefix length.</para>
        /// <remarks>
        /// <para>Only IPv4 CIDR blocks are supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.1.0/24</para>
        /// </summary>
        [NameInMap("Cidr")]
        [Validation(Required=false)]
        public string Cidr { get; set; }

        /// <summary>
        /// <para>The IP protocol version. Valid value:</para>
        /// <list type="bullet">
        /// <item><description><b>IPv4</b></description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>IPv4</para>
        /// </summary>
        [NameInMap("IpVersion")]
        [Validation(Required=false)]
        public string IpVersion { get; set; }

        /// <summary>
        /// <para>The ID of the resource discovery instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-res-disco-jt5f2af2u6nk2z321****</para>
        /// </summary>
        [NameInMap("IpamResourceDiscoveryId")]
        [Validation(Required=false)]
        public string IpamResourceDiscoveryId { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page. Valid values: 1 to 200. Default value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to retrieve the next page of results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Do not specify this parameter for your first request.</para>
        /// </description></item>
        /// <item><description><para>If a next page exists, set this parameter to the value of <b>NextToken</b> returned in the previous response.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The ID of the region where the resource discovery instance is hosted.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of a discovered VSwitch.</para>
        /// <remarks>
        /// <para>You must specify at least one of VpcId and VSwitchId.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1bmwg5u07e1l3q0is4w</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The ID of a discovered VPC.</para>
        /// <remarks>
        /// <para>You must specify at least one of VpcId and VSwitchId.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1fjfnrg3av6zb9e****</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
