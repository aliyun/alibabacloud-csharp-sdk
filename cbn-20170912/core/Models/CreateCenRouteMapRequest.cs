// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class CreateCenRouteMapRequest : TeaModel {
        /// <summary>
        /// <para>The match mode of the AS path list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Include</b>: fuzzy match. A route is matched if the AS path in the match condition overlaps with the AS path of the evaluated route. </para>
        /// </description></item>
        /// <item><description><para><b>Complete</b>: exact match. A route is matched only if the AS path in the match condition is exactly the same as the AS path of the evaluated route.</para>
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
        /// <item><description><b>Include</b>: fuzzy match. A route is matched if the route prefix in the match condition contains the route prefix of the evaluated route.</description></item>
        /// </list>
        /// <para> For example, a policy with 10.10.0.0/16 can fuzzy match the route 10.10.1.0/24.</para>
        /// <list type="bullet">
        /// <item><description><b>Complete</b>: exact match. A route is matched only if the route prefix in the match condition is exactly the same as the route prefix of the evaluated route.</description></item>
        /// </list>
        /// <para> For example, a policy with 10.10.0.0/16 can only exact match the route 10.10.0.0/16.</para>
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
        /// <item><description><para><b>Include</b>: fuzzy match. A route is matched if the community in the match condition overlaps with the community of the evaluated route. </para>
        /// </description></item>
        /// <item><description><para><b>Complete</b>: exact match. A route is matched only if the community in the match condition is exactly the same as the community of the evaluated route.</para>
        /// </description></item>
        /// <item><description><para><b>Contain</b>: contain match. A route is matched only if the community of the evaluated route contains all communities specified in the match condition.</para>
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
        /// <para>The execution mode of the community. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Additive</b>: adds a community to the route.</para>
        /// </description></item>
        /// <item><description><para><b>Replace</b>: replaces the original community of the route.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter specifies the action to perform after a route meets the match conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Additive</para>
        /// </summary>
        [NameInMap("CommunityOperateMode")]
        [Validation(Required=false)]
        public string CommunityOperateMode { get; set; }

        /// <summary>
        /// <para>The description of the route map.</para>
        /// <para>The description can be empty or 1 to 256 characters in length. It cannot start with http:// or https://.</para>
        /// 
        /// <b>Example:</b>
        /// <para>desctest</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of destination instance types to be matched. The following instance types are supported:</para>
        /// <list type="bullet">
        /// <item><description><para><b>VPC</b>: VPC instances.</para>
        /// </description></item>
        /// <item><description><para><b>VBR</b>: VBR instances.</para>
        /// </description></item>
        /// <item><description><para><b>CCN</b>: CCN instances.</para>
        /// </description></item>
        /// <item><description><para><b>VPN</b>: IPsec connections.</para>
        /// <remarks>
        /// <para>If an IPsec connection or SSL server is bound to a VPN gateway instance and connected to a transit router instance through the VPC associated with the VPN gateway instance, this parameter does not take effect. This parameter takes effect only when an IPsec connection is directly bound to a transit router instance.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>You can enter multiple instance types.</para>
        /// <remarks>
        /// <para>The destination instance type list takes effect only when the application direction of the route map is outbound from the regional gateway and the destination instance types belong to instances in the local region.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;VPC&quot;]</para>
        /// </summary>
        [NameInMap("DestinationChildInstanceTypes")]
        [Validation(Required=false)]
        public List<string> DestinationChildInstanceTypes { get; set; }

        /// <summary>
        /// <para>The prefix list of the routes to be matched.</para>
        /// <para>The IP address ranges in the prefix list use the CIDR format. You can enter up to 64 IP address ranges.</para>
        /// <para>Both IPv4 and IPv6 formats are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;10.10.10.0/24&quot;]</para>
        /// </summary>
        [NameInMap("DestinationCidrBlocks")]
        [Validation(Required=false)]
        public List<string> DestinationCidrBlocks { get; set; }

        /// <summary>
        /// <para>The list of destination instance IDs to be matched. You can enter the following types of instance IDs:</para>
        /// <list type="bullet">
        /// <item><description>VPC instance IDs</description></item>
        /// <item><description>VBR instance IDs</description></item>
        /// <item><description>CCN instance IDs</description></item>
        /// <item><description>SAG instance IDs</description></item>
        /// <item><description>IPsec connection IDs</description></item>
        /// </list>
        /// <para>You can enter up to 64 instance IDs.</para>
        /// <remarks>
        /// <para>The destination instance ID list takes effect only when the application direction of the route map is outbound from the regional gateway and the destination instance IDs belong to instances in the local region.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vpc-afrfs434465fdf****&quot;]</para>
        /// </summary>
        [NameInMap("DestinationInstanceIds")]
        [Validation(Required=false)]
        public List<string> DestinationInstanceIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the exclude match mode for the destination instance ID list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b> (default): no. A route is matched if the destination instance ID of the route is in <b>DestinationInstanceIds.N</b>.</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: yes. A route is matched if the destination instance ID of the route is not in <b>DestinationInstanceIds.N</b>.</para>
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
        /// <para>The list of destination region IDs to be matched. You can enter up to 64 region IDs.</para>
        /// </summary>
        [NameInMap("DestinationRegionIds")]
        [Validation(Required=false)]
        public List<string> DestinationRegionIds { get; set; }

        /// <summary>
        /// <para>The list of destination route table IDs to be matched. You can enter up to 64 route table IDs.</para>
        /// <remarks>
        /// <para>The destination route table ID list takes effect only when the application direction of the route map is outbound from the regional gateway and the destination route table IDs belong to route tables of network instances in the local region.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vtb-adefrgtr144vf****&quot;]</para>
        /// </summary>
        [NameInMap("DestinationRouteTableIds")]
        [Validation(Required=false)]
        public List<string> DestinationRouteTableIds { get; set; }

        /// <summary>
        /// <para>The action to perform when all conditions are met. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Permit</b>: allows the matched routes.</para>
        /// </description></item>
        /// <item><description><para><b>Deny</b>: denies the matched routes.</para>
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
        /// <para>The IP address type of the routes to be matched. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>IPv4</b>: matches only IPv4 routes.</description></item>
        /// <item><description><b>IPv6</b>: matches only IPv6 routes.</description></item>
        /// </list>
        /// <para>This parameter can be left empty, which indicates that all types of routes are matched.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IPv4</para>
        /// </summary>
        [NameInMap("MatchAddressType")]
        [Validation(Required=false)]
        public string MatchAddressType { get; set; }

        /// <summary>
        /// <para>The AS path list of the routes to be matched.</para>
        /// <para>You can enter up to 64 AS numbers.</para>
        /// <remarks>
        /// <para>Only AS SEQUENCE is supported. AS SET, AS CONFED SEQUENCE, and AS CONFED SET are not supported. This means only AS number lists are supported, and sets and sublists are not supported.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[65501]</para>
        /// </summary>
        [NameInMap("MatchAsns")]
        [Validation(Required=false)]
        public List<long?> MatchAsns { get; set; }

        /// <summary>
        /// <para>The community set of the routes to be matched.</para>
        /// <para>Each community is in the format of n:m, where n and m range from <b>1</b> to <b>65535</b>. Communities must comply with RFC 1997. Large communities (RFC 8092) are not supported.</para>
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
        /// <item><description>You can set this parameter only when <b>MapResult</b> is set to <b>Permit</b>. Only allowed routes are matched against the next associated route map.</description></item>
        /// <item><description>The next route map to be associated must be in the same region and have the same application direction as the current route map.</description></item>
        /// <item><description>Policy priority of the next associated route map must be lower than that of the current route map.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("NextPriority")]
        [Validation(Required=false)]
        public int? NextPriority { get; set; }

        /// <summary>
        /// <para>The community set to be applied.</para>
        /// <para>Each community is in the format of n:m, where n and m range from <b>1</b> to <b>65535</b>. Communities must comply with RFC 1997. Large communities (RFC 8092) are not supported.</para>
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
        /// <para>The new priority of the route.</para>
        /// <para>Valid values: <b>1</b> to <b>100</b>. The default priority of a route is <b>50</b>. A smaller value indicates a higher priority.</para>
        /// <para>This parameter specifies the action to perform after a route meets the match conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("Preference")]
        [Validation(Required=false)]
        public int? Preference { get; set; }

        /// <summary>
        /// <para>The AS path to be prepended when the regional gateway receives or publishes a route entry.</para>
        /// <para>The requirements for configuring the prepended AS path vary based on the application direction of the routing policy:</para>
        /// <list type="bullet">
        /// <item><description><para>When the application direction is inbound to the regional gateway, you must configure the source instance ID list and source region in the match conditions, and the source region must be the same as the region where the routing policy is applied.</para>
        /// </description></item>
        /// <item><description><para>When the application direction is outbound from the regional gateway, you must configure the destination instance ID list in the match conditions.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter specifies the action to execute after routing meets the match conditions. You can enter up to 32 AS numbers.</para>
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
        /// <para>The priority of each routing policy in the same region and application direction must be unique. When a routing policy is executed, the system matches routing against the conditional statements of the routing policy with the smallest priority value first. Specify the priority based on the expected match order.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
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
        /// <para>The list of routing types to be matched. The following routing types are supported:</para>
        /// <list type="bullet">
        /// <item><description><para><b>System</b>: system route, which is automatically generated by the system.</para>
        /// </description></item>
        /// <item><description><para><b>Custom</b>: custom route, which is manually added by users.</para>
        /// </description></item>
        /// <item><description><para><b>BGP</b>: BGP route, which is propagated through the BGP routing protocol.</para>
        /// </description></item>
        /// </list>
        /// <para>You can enter multiple routing types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;System&quot;]</para>
        /// </summary>
        [NameInMap("RouteTypes")]
        [Validation(Required=false)]
        public List<string> RouteTypes { get; set; }

        /// <summary>
        /// <para>The list of source instance types to be matched. The following instance types are supported:</para>
        /// <list type="bullet">
        /// <item><description><para><b>VPC</b>: VPC instances.</para>
        /// </description></item>
        /// <item><description><para><b>VBR</b>: Border router instances.</para>
        /// </description></item>
        /// <item><description><para><b>CCN</b>: CCN instances.</para>
        /// </description></item>
        /// <item><description><para><b>VPN</b>: VPN gateway instances or IPsec connections.</para>
        /// <list type="bullet">
        /// <item><description>If an IPsec connection or SSL server is attached to a VPN gateway instance, the VPC associated with the VPN gateway instance must be connected to a forwarding router instance, and the VPN gateway instance must run the BGP dynamic routing protocol for this parameter to take effect.</description></item>
        /// <item><description>If an IPsec connection is directly attached to a forwarding router instance, this parameter takes effect.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>You can enter multiple instance types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;VPC&quot;]</para>
        /// </summary>
        [NameInMap("SourceChildInstanceTypes")]
        [Validation(Required=false)]
        public List<string> SourceChildInstanceTypes { get; set; }

        /// <summary>
        /// <para>The list of source instance IDs to be matched. You can enter the following types of instance IDs:</para>
        /// <list type="bullet">
        /// <item><description>Virtual Private Cloud (VPC) instance IDs</description></item>
        /// <item><description>Virtual Border Router (VBR) instance IDs</description></item>
        /// <item><description>Cloud Connect Network (CCN) instance IDs</description></item>
        /// <item><description>Smart Access Gateway (SAG) instance IDs</description></item>
        /// <item><description>IPsec connection IDs</description></item>
        /// </list>
        /// <para>You can enter up to 64 instance IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vpc-adeg3544fdf34vf****&quot;]</para>
        /// </summary>
        [NameInMap("SourceInstanceIds")]
        [Validation(Required=false)]
        public List<string> SourceInstanceIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the exclude match mode for the source instance ID list. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>false</b> (default): no. A route is matched if the source instance ID of the route is in <b>SourceInstanceIds.N</b>.</para>
        /// </description></item>
        /// <item><description><para><b>true</b>: yes. A route is matched if the source instance ID of the route is not in <b>SourceInstanceIds.N</b>.</para>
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
        /// <para>The list of source region IDs to be matched. You can enter up to 64 region IDs.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/132080.html">DescribeChildInstanceRegions</a> operation to query region IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;cn-beijing&quot;]</para>
        /// </summary>
        [NameInMap("SourceRegionIds")]
        [Validation(Required=false)]
        public List<string> SourceRegionIds { get; set; }

        /// <summary>
        /// <para>The list of source route table IDs to be matched. You can enter up to 64 route table IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;vtb-adfr233vf34rvd4****&quot;]</para>
        /// </summary>
        [NameInMap("SourceRouteTableIds")]
        [Validation(Required=false)]
        public List<string> SourceRouteTableIds { get; set; }

        /// <summary>
        /// <para>The ID of the route table of the transit router.</para>
        /// <para>If you do not specify a route table ID, the route map is automatically associated with the default route table of the transit router.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vtb-gw8nx3515m1mbd1z1****</para>
        /// </summary>
        [NameInMap("TransitRouterRouteTableId")]
        [Validation(Required=false)]
        public string TransitRouterRouteTableId { get; set; }

        /// <summary>
        /// <para>The application direction of the route map. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>RegionIn</b>: the direction in which routes are transmitted to the regional gateway of the CEN instance.</description></item>
        /// </list>
        /// <para> For example, routes are advertised from a network instance in the local region to the regional gateway in the local region, or routes from other regions are advertised to the regional gateway in the local region.</para>
        /// <list type="bullet">
        /// <item><description><b>RegionOut</b>: the direction in which routes are transmitted from the regional gateway of the CEN instance.</description></item>
        /// </list>
        /// <para> For example, routes are advertised from the regional gateway in the local region to a network instance in the local region, or to a regional gateway in another region.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RegionIn</para>
        /// </summary>
        [NameInMap("TransmitDirection")]
        [Validation(Required=false)]
        public string TransmitDirection { get; set; }

    }

}
