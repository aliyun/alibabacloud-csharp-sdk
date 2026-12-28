// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class ModifyCenRouteMapRequest : TeaModel {
        /// <summary>
        /// <para>The match mode of the AS path list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Include</b>: fuzzy match. A route matches the condition if the AS path in the match condition overlaps with the AS path of the evaluated route. </para>
        /// </description></item>
        /// <item><description><para><b>Complete</b>: exact match. A route matches the condition only if the AS path in the match condition is exactly the same as the AS path of the evaluated route.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Include</para>
        /// </summary>
        [NameInMap("AsPathMatchMode")]
        [Validation(Required=false)]
        public string AsPathMatchMode { get; set; }

        /// <summary>
        /// <para>The Cloud Enterprise Network (CEN) instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cen-7qthudw0ll6jmc****</para>
        /// </summary>
        [NameInMap("CenId")]
        [Validation(Required=false)]
        public string CenId { get; set; }

        /// <summary>
        /// <para>The ID of the region where the route map is applied.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/132080.html">DescribeChildInstanceRegions</a> operation to query region IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("CenRegionId")]
        [Validation(Required=false)]
        public string CenRegionId { get; set; }

        /// <summary>
        /// <para>The match mode of the prefix list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>Include</b>: fuzzy match. A route matches the condition if the route prefix in the match condition contains the route prefix of the evaluated route.</description></item>
        /// </list>
        /// <para> For example, if the match condition specifies 10.10.0.0/16, a route with the prefix 10.10.1.0/24 matches the condition.</para>
        /// <list type="bullet">
        /// <item><description><b>Complete</b>: exact match. A route matches the condition only if the route prefix in the match condition is exactly the same as the route prefix of the evaluated route.</description></item>
        /// </list>
        /// <para> For example, if the match condition specifies 10.10.0.0/16, only a route with the prefix 10.10.0.0/16 matches the condition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Include</para>
        /// </summary>
        [NameInMap("CidrMatchMode")]
        [Validation(Required=false)]
        public string CidrMatchMode { get; set; }

        /// <summary>
        /// <para>The match mode of the community. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Include</b>: fuzzy match. A route matches the condition if the community in the match condition overlaps with the community of the evaluated route. </para>
        /// </description></item>
        /// <item><description><para><b>Complete</b>: exact match. A route matches the condition only if the community in the match condition is exactly the same as the community of the evaluated route.</para>
        /// </description></item>
        /// <item><description><para><b>Contain</b>: inclusive match. A route matches the condition only if the community of the evaluated route contains all communities specified in the match condition.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Include</para>
        /// </summary>
        [NameInMap("CommunityMatchMode")]
        [Validation(Required=false)]
        public string CommunityMatchMode { get; set; }

        /// <summary>
        /// <para>The action that is performed on the community of a route that meets the match conditions. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Additive</b>: adds a community to the route.</para>
        /// </description></item>
        /// <item><description><para><b>Replace</b>: replaces the existing community of the route.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Additive</para>
        /// </summary>
        [NameInMap("CommunityOperateMode")]
        [Validation(Required=false)]
        public string CommunityOperateMode { get; set; }

        /// <summary>
        /// <para>The description of the route map.</para>
        /// <para>The description can be empty or 1 to 256 characters in length. It cannot start with <c>http://</c> or <c>https://</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desctest</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The types of the destination instances to be matched. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>VPC</b>: VPC</para>
        /// </description></item>
        /// <item><description><para><b>VBR</b>: VBR</para>
        /// </description></item>
        /// <item><description><para><b>CCN</b>: CCN</para>
        /// </description></item>
        /// <item><description><para><b>VPN</b>: IPsec-VPN connection</para>
        /// <remarks>
        /// <para>If an IPsec-VPN connection or SSL server is associated with a VPN gateway, and the VPN gateway is connected to a transit router through its associated VPC, this parameter does not take effect. This parameter takes effect only when an IPsec-VPN connection is directly associated with a transit router.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>The destination instance type list takes effect only when the transmission direction of the route map is set to outbound from the regional gateway and the destination instances are deployed in the local region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;VPC&quot;]</para>
        /// </summary>
        [NameInMap("DestinationChildInstanceTypes")]
        [Validation(Required=false)]
        public List<string> DestinationChildInstanceTypes { get; set; }

        /// <summary>
        /// <para>The prefix list to be matched.</para>
        /// <para>The CIDR blocks in the prefix list must be in CIDR format. You can enter up to 64 CIDR blocks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;10.10.10.0/24&quot;]</para>
        /// </summary>
        [NameInMap("DestinationCidrBlocks")]
        [Validation(Required=false)]
        public List<string> DestinationCidrBlocks { get; set; }

        /// <summary>
        /// <para>The IDs of the destination instances to be matched. You can enter the IDs of the following types of instances:</para>
        /// <list type="bullet">
        /// <item><description>Virtual private cloud (VPC)</description></item>
        /// <item><description>Virtual border router (VBR)</description></item>
        /// <item><description>Cloud Connect Network (CCN)</description></item>
        /// <item><description>Smart Access Gateway (SAG)</description></item>
        /// <item><description>IPsec-VPN connection</description></item>
        /// </list>
        /// <para>You can enter up to 64 instance IDs.</para>
        /// <remarks>
        /// <para>The destination instance ID list takes effect only when the transmission direction of the route map is set to outbound from the regional gateway and the destination instances are deployed in the local region.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vpc-avcdsg34ds****&quot;]</para>
        /// </summary>
        [NameInMap("DestinationInstanceIds")]
        [Validation(Required=false)]
        public List<string> DestinationInstanceIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the reverse match mode for the destination instance ID list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b> (default): disables the reverse match mode. A route matches the condition if its destination instance ID is in the <b>DestinationInstanceIds.N</b> list.</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: enables the reverse match mode. A route matches the condition if its destination instance ID is not in the <b>DestinationInstanceIds.N</b> list.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DestinationInstanceIdsReverseMatch")]
        [Validation(Required=false)]
        public bool? DestinationInstanceIdsReverseMatch { get; set; }

        /// <summary>
        /// <para>The IDs of the destination regions to be matched. You can enter up to 64 region IDs.</para>
        /// </summary>
        [NameInMap("DestinationRegionIds")]
        [Validation(Required=false)]
        public List<string> DestinationRegionIds { get; set; }

        /// <summary>
        /// <para>The IDs of the destination route tables to be matched. You can enter up to 64 route table IDs.</para>
        /// <remarks>
        /// <para>The destination route table ID list takes effect only when the transmission direction of the route map is set to outbound from the regional gateway and the destination route tables belong to network instances in the local region.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vtb-adfg53c322v****&quot;]</para>
        /// </summary>
        [NameInMap("DestinationRouteTableIds")]
        [Validation(Required=false)]
        public List<string> DestinationRouteTableIds { get; set; }

        /// <summary>
        /// <para>The action that is performed when a route meets all match conditions. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Permit</b>: Permits the matched route.</para>
        /// </description></item>
        /// <item><description><para><b>Deny</b>: Denies the matched route.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Permit</para>
        /// </summary>
        [NameInMap("MapResult")]
        [Validation(Required=false)]
        public string MapResult { get; set; }

        /// <summary>
        /// <para>The IP address family of the route to be matched. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>IPv4</b>: matches only IPv4 routes.</description></item>
        /// <item><description><b>IPv6</b>: matches only IPv6 routes.</description></item>
        /// </list>
        /// <para>If this parameter is left empty, all types of routes are matched.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IPv4</para>
        /// </summary>
        [NameInMap("MatchAddressType")]
        [Validation(Required=false)]
        public string MatchAddressType { get; set; }

        /// <summary>
        /// <para>The AS path list to be matched.</para>
        /// <remarks>
        /// <para>Only AS SEQUENCE is supported. AS SET, AS CONFED SEQUENCE, and AS CONFED SET are not supported. You can specify only a list of AS numbers. Sets and sublists are not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[65501]</para>
        /// </summary>
        [NameInMap("MatchAsns")]
        [Validation(Required=false)]
        public List<int?> MatchAsns { get; set; }

        /// <summary>
        /// <para>The community set to be matched.</para>
        /// <para>Each community must be in the <c>n:m</c> format, where <c>n</c> and <c>m</c> are integers from <b>1</b> to <b>65535</b>. Communities must comply with RFC 1997. Large communities defined in RFC 8092 are not supported.</para>
        /// <para>You can enter up to 64 communities.</para>
        /// <remarks>
        /// <para>Incorrect community configurations may prevent routes from being advertised to the on-premises data center.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;65501:1&quot;]</para>
        /// </summary>
        [NameInMap("MatchCommunitySet")]
        [Validation(Required=false)]
        public List<string> MatchCommunitySet { get; set; }

        /// <summary>
        /// <para>Policy priority of the next route map to be associated.</para>
        /// <list type="bullet">
        /// <item><description>You can set policy priority of the associated route map only when <b>MapResult</b> is set to <b>Permit</b>. Only permitted routes are evaluated against the next associated route map.</description></item>
        /// <item><description>The next route map to be associated must be applied in the same region and transmission direction as the current route map.</description></item>
        /// <item><description>Policy priority of the next associated route map must be lower (policy priority value must be greater) than that of the current route map.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("NextPriority")]
        [Validation(Required=false)]
        public int? NextPriority { get; set; }

        /// <summary>
        /// <para>The community set to be operated on.</para>
        /// <para>Each community must be in the <c>n:m</c> format, where <c>n</c> and <c>m</c> are integers from <b>1</b> to <b>65535</b>. Communities must comply with RFC 1997. Large communities defined in RFC 8092 are not supported.</para>
        /// <para>You can enter up to 32 communities.</para>
        /// <remarks>
        /// <para>Incorrect community configurations may prevent routes from being advertised to the on-premises data center.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;65501:1&quot;]</para>
        /// </summary>
        [NameInMap("OperateCommunitySet")]
        [Validation(Required=false)]
        public List<string> OperateCommunitySet { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The priority of the route. This action is performed when a route meets the match conditions.</para>
        /// <para>Valid values: <b>1</b> to <b>100</b>. The default value is <b>50</b>. A smaller value indicates a higher priority.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22</para>
        /// </summary>
        [NameInMap("Preference")]
        [Validation(Required=false)]
        public int? Preference { get; set; }

        /// <summary>
        /// <para>The AS path to be prepended when the regional gateway accepts a route or performs a publish route entry.</para>
        /// <para>The requirements for prepending an AS path vary based on the application direction of the routing policy:</para>
        /// <list type="bullet">
        /// <item><description><para>When configuring an additional AS path in the inbound direction to the regional gateway, the match conditions must include the source instance ID list and source region, and the source region must be the same as the region where the routing policy is applied.</para>
        /// </description></item>
        /// <item><description><para>When configuring an additional AS path in the outbound direction from the regional gateway, the match conditions must include the destination instance ID list.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter indicates the operation to execute after the routing passes the match conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[65501]</para>
        /// </summary>
        [NameInMap("PrependAsPath")]
        [Validation(Required=false)]
        public List<long?> PrependAsPath { get; set; }

        /// <summary>
        /// <para>The policy priority. Valid values: <b>1</b> to <b>100</b>. A smaller value indicates a higher priority.</para>
        /// <remarks>
        /// <para>The policy priority of each route map applied in the same region and transmission direction must be unique. When the system executes a route map, it starts matching conditional statements from the route map with the smallest policy priority value. Therefore, when specifying the policy priority of a route map, ensure it meets the expected matching order of statements.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Priority")]
        [Validation(Required=false)]
        public int? Priority { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The ID of the route map.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cenrmap-abcdedfghij****</para>
        /// </summary>
        [NameInMap("RouteMapId")]
        [Validation(Required=false)]
        public string RouteMapId { get; set; }

        /// <summary>
        /// <para>The types of the routes to be matched. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>System</b>: system route, which is automatically generated by the system.</para>
        /// </description></item>
        /// <item><description><para><b>Custom</b>: custom route, which is manually added by users.</para>
        /// </description></item>
        /// <item><description><para><b>BGP</b>: BGP route, which is propagated through the BGP routing protocol.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;System&quot;]</para>
        /// </summary>
        [NameInMap("RouteTypes")]
        [Validation(Required=false)]
        public List<string> RouteTypes { get; set; }

        /// <summary>
        /// <para>The types of the source instances to be matched. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>VPC</b>: VPC</para>
        /// </description></item>
        /// <item><description><para><b>VBR</b>: border router instance.</para>
        /// </description></item>
        /// <item><description><para><b>CCN</b>: CCN</para>
        /// </description></item>
        /// <item><description><para><b>VPN</b>: VPN gateway instance or IPsec-VPN connection</para>
        /// <list type="bullet">
        /// <item><description>If an IPsec-VPN connection or SSL server is attached to a VPN gateway instance, the VPC associated with the VPN gateway instance must be connected to a forward router instance, and the VPN gateway instance must run the BGP dynamic routing protocol for this parameter to take effect.</description></item>
        /// <item><description>If an IPsec-VPN connection is directly attached to a forward router instance, this parameter takes effect.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;VPC&quot;]</para>
        /// </summary>
        [NameInMap("SourceChildInstanceTypes")]
        [Validation(Required=false)]
        public List<string> SourceChildInstanceTypes { get; set; }

        /// <summary>
        /// <para>The IDs of the source instances to be matched. You can enter the IDs of the following types of instances:</para>
        /// <list type="bullet">
        /// <item><description>Virtual private cloud (VPC)</description></item>
        /// <item><description>Virtual border router (VBR)</description></item>
        /// <item><description>Cloud Connect Network (CCN)</description></item>
        /// <item><description>Smart Access Gateway (SAG)</description></item>
        /// <item><description>IPsec-VPN connection</description></item>
        /// </list>
        /// <para>You can enter up to 64 instance IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vpc-afsfdf5435vcvc****&quot;]</para>
        /// </summary>
        [NameInMap("SourceInstanceIds")]
        [Validation(Required=false)]
        public List<string> SourceInstanceIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the reverse match mode for the source instance ID list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b> (default): disables the reverse match mode. A route matches the condition if its source instance ID is in the <b>SourceInstanceIds.N</b> list.</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: enables the reverse match mode. A route matches the condition if its source instance ID is not in the <b>SourceInstanceIds.N</b> list.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SourceInstanceIdsReverseMatch")]
        [Validation(Required=false)]
        public bool? SourceInstanceIdsReverseMatch { get; set; }

        /// <summary>
        /// <para>The IDs of the source regions to be matched. You can enter up to 64 region IDs.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/132080.html">DescribeChildInstanceRegions</a> operation to query region IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;cn-beijing&quot;]</para>
        /// </summary>
        [NameInMap("SourceRegionIds")]
        [Validation(Required=false)]
        public List<string> SourceRegionIds { get; set; }

        /// <summary>
        /// <para>The IDs of the source route tables to be matched. You can enter up to 64 route table IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vtb-acdbvtbr342cd****&quot;]</para>
        /// </summary>
        [NameInMap("SourceRouteTableIds")]
        [Validation(Required=false)]
        public List<string> SourceRouteTableIds { get; set; }

    }

}
