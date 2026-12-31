// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.VpcIpam20230228.Models
{
    public class ListIpamPoolsRequest : TeaModel {
        /// <summary>
        /// <para>The IP version. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>IPv4</b>: IPv4.</para>
        /// </description></item>
        /// <item><description><para><b>IPv6</b>: IPv6.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>IPv4</para>
        /// </summary>
        [NameInMap("IpVersion")]
        [Validation(Required=false)]
        public string IpVersion { get; set; }

        /// <summary>
        /// <para>The instance IDs of the IPAM pools. Valid values of N: 1 to 100. You can query up to 100 IPAM pools at a time.</para>
        /// </summary>
        [NameInMap("IpamPoolIds")]
        [Validation(Required=false)]
        public List<string> IpamPoolIds { get; set; }

        /// <summary>
        /// <para>The name of the IPAM pool.</para>
        /// <para>The name must be 1 to 128 characters in length and cannot start with <c>http://</c> or <c>https://</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("IpamPoolName")]
        [Validation(Required=false)]
        public string IpamPoolName { get; set; }

        /// <summary>
        /// <para>The instance ID of the IPAM scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-scope-glfmcyldpm8lsy****</para>
        /// </summary>
        [NameInMap("IpamScopeId")]
        [Validation(Required=false)]
        public string IpamScopeId { get; set; }

        /// <summary>
        /// <para>The ISP type of the IPv6 CIDR block. This parameter takes effect only for public IPv6 pools. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>BGP</b> (default): Alibaba Cloud BGP IPv6.</description></item>
        /// <item><description><b>ChinaMobile</b>: China Mobile (single line).</description></item>
        /// <item><description><b>ChinaUnicom</b>: China Unicom (single line).</description></item>
        /// <item><description><b>ChinaTelecom</b>: China Telecom (single line).</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you are added to the whitelist for single-line bandwidth, you can set this parameter to <b>ChinaTelecom</b>, <b>ChinaUnicom</b>, or <b>ChinaMobile</b>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>BGP</para>
        /// </summary>
        [NameInMap("Ipv6Isp")]
        [Validation(Required=false)]
        public string Ipv6Isp { get; set; }

        /// <summary>
        /// <para>The network border group of the IPv6 CIDR block. This parameter takes effect only for public IPv6 pools.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("Ipv6NetworkBorderGroup")]
        [Validation(Required=false)]
        public string Ipv6NetworkBorderGroup { get; set; }

        /// <summary>
        /// <para>Specifies whether the IPAM pool is shared.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsShared")]
        [Validation(Required=false)]
        public bool? IsShared { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return for a paginated query. Valid values: 1 to 100. Default value: 10.</para>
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
        /// <item><description>If this is the first query or no next query is required, you do not need to specify this parameter.</description></item>
        /// <item><description>If a next query is required, set the value to the NextToken value returned from the previous API call.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The region where the IPAM pool takes effect.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("PoolRegionId")]
        [Validation(Required=false)]
        public string PoolRegionId { get; set; }

        /// <summary>
        /// <para>The ID of the hosted region for IPAM. You can call the <a href="https://help.aliyun.com/document_detail/36063.html">DescribeRegions</a> operation to query region IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the IPAM pool belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-aek2sermdd6****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The instance ID of the source IPAM pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ipam-pool-lfnwi4jok1ss0g****</para>
        /// </summary>
        [NameInMap("SourceIpamPoolId")]
        [Validation(Required=false)]
        public string SourceIpamPoolId { get; set; }

        /// <summary>
        /// <para>The tag list.</para>
        /// </summary>
        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<ListIpamPoolsRequestTags> Tags { get; set; }
        public class ListIpamPoolsRequestTags : TeaModel {
            /// <summary>
            /// <para>The tag key. You can specify up to 20 tag keys. The tag key cannot be an empty string.</para>
            /// <para>A tag key can be up to 64 characters in length. It must start with a letter or a Chinese character and can contain digits, periods (.), underscores (_), and hyphens (-). It cannot start with <c>aliyun</c> or <c>acs:</c> and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FinanceDept</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. You can specify up to 20 tag values. The tag value can be an empty string.</para>
            /// <para>A tag value can be up to 128 characters in length and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FinanceJoshua</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

    }

}
