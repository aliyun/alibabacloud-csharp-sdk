// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class ListRouteMapRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token that is used to retrieve the next page of results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no next page exists.</description></item>
        /// <item><description>If <b>NextToken</b> returns a value, the value is the token used to retrieve the next page.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>dd20****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EF44D7B7-6248-5A60-8A4C-A92388605A57</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of route map rules.</para>
        /// </summary>
        [NameInMap("RouteMapRules")]
        [Validation(Required=false)]
        public List<ListRouteMapRulesResponseBodyRouteMapRules> RouteMapRules { get; set; }
        public class ListRouteMapRulesResponseBodyRouteMapRules : TeaModel {
            /// <summary>
            /// <para>The description of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Matches production prefixes from on-prem and sets a higher local preference.</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The match conditions of the route map rule. The system performs the actions defined in <b>SetActions</b> only if a route meets all the match conditions defined in this parameter.</para>
            /// </summary>
            [NameInMap("MatchConditions")]
            [Validation(Required=false)]
            public ListRouteMapRulesResponseBodyRouteMapRulesMatchConditions MatchConditions { get; set; }
            public class ListRouteMapRulesResponseBodyRouteMapRulesMatchConditions : TeaModel {
                /// <summary>
                /// <para>The list of route prefixes for fuzzy matching.</para>
                /// <para>A route matches the condition if the route prefix in the match condition contains the route prefix of the route to be matched.</para>
                /// <para>For example, a policy defined with 10.0.0.0/8 can fuzzy match a route with the prefix 10.10.10.0/24.</para>
                /// <para>The IP address range uses the CIDR format and supports IPv4 and IPv6.</para>
                /// <para>This parameter is mutually exclusive with <b>AddressPrefixesMatch</b> and cannot be specified at the same time.</para>
                /// </summary>
                [NameInMap("AddressPrefixesInclude")]
                [Validation(Required=false)]
                public List<string> AddressPrefixesInclude { get; set; }

                /// <summary>
                /// <para>The list of route prefixes for exact matching.</para>
                /// <para>A route matches the condition only if the route prefix in the match condition is exactly the same as the route prefix of the route to be matched.</para>
                /// <para>For example, a policy defined with 10.0.0.0/8 can only exactly match a route with the prefix 10.0.0.0/8.</para>
                /// <para>The IP address range uses the CIDR format and supports IPv4 and IPv6.</para>
                /// <para>This parameter is mutually exclusive with <b>AddressPrefixesInclude</b> and cannot be specified at the same time.</para>
                /// </summary>
                [NameInMap("AddressPrefixesMatch")]
                [Validation(Required=false)]
                public List<string> AddressPrefixesMatch { get; set; }

                /// <summary>
                /// <para>The list of AS paths for fuzzy matching.</para>
                /// <para>A route matches the condition if the AS path in the match condition overlaps with the AS path of the route to be matched.</para>
                /// <para>This parameter is mutually exclusive with <b>AsPathsMatch</b> and cannot be specified at the same time.</para>
                /// <remarks>
                /// <para>Only AS SEQUENCE is supported. AS SET, AS CONFED SEQUENCE, and AS CONFED SET are not supported. This means that only a list of AS numbers is supported, and sets and sublists are not supported.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("AsPathsInclude")]
                [Validation(Required=false)]
                public List<long?> AsPathsInclude { get; set; }

                /// <summary>
                /// <para>The list of AS paths for exact matching.</para>
                /// <para>A route matches the condition only if the AS path in the match condition is exactly the same as the AS path of the route to be matched.</para>
                /// <para>This parameter is mutually exclusive with <b>AsPathsInclude</b> and cannot be specified at the same time.</para>
                /// <remarks>
                /// <para>Only AS SEQUENCE is supported. AS SET, AS CONFED SEQUENCE, and AS CONFED SET are not supported. This means that only a list of AS numbers is supported, and sets and sublists are not supported.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("AsPathsMatch")]
                [Validation(Required=false)]
                public List<long?> AsPathsMatch { get; set; }

                /// <summary>
                /// <para>The community set for fuzzy matching.</para>
                /// <para>A route matches the condition if the community in the match condition overlaps with the community of the route to be matched.</para>
                /// <para>Each community is in the format of n:m, where n and m range from <b>1</b> to <b>65535</b>. The community must comply with RFC 1997. Large communities (RFC 8092) are not supported.</para>
                /// <para>This parameter is mutually exclusive with <b>CommunitySetMatch</b> and cannot be specified at the same time.</para>
                /// <remarks>
                /// <para>Incorrect community configurations may prevent routes from being advertised to the on-premises data center.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("CommunitySetInclude")]
                [Validation(Required=false)]
                public List<string> CommunitySetInclude { get; set; }

                /// <summary>
                /// <para>The community set for exact matching.</para>
                /// <para>A route matches the condition only if the community in the match condition is exactly the same as the community of the route to be matched.</para>
                /// <para>Each community is in the format of n:m, where n and m range from <b>1</b> to <b>65535</b>. The community must comply with RFC 1997. Large communities (RFC 8092) are not supported.</para>
                /// <para>This parameter is mutually exclusive with <b>CommunitySetInclude</b> and cannot be specified at the same time.</para>
                /// <remarks>
                /// <para>Incorrect community configurations may prevent routes from being advertised to the on-premises data center.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("CommunitySetMatch")]
                [Validation(Required=false)]
                public List<string> CommunitySetMatch { get; set; }

                /// <summary>
                /// <para>The list of destination instance IDs to match. The following instance types are supported:</para>
                /// <list type="bullet">
                /// <item><description>Virtual private cloud (VPC) instance IDs</description></item>
                /// <item><description>Virtual border router (VBR) instance IDs</description></item>
                /// </list>
                /// <remarks>
                /// <para>The list of destination instance IDs takes effect only when the direction of the route map is outbound.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("DestinationInstanceIds")]
                [Validation(Required=false)]
                public List<string> DestinationInstanceIds { get; set; }

                /// <summary>
                /// <para>Specifies whether to use the reverse match mode for the list of destination instance IDs. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>false</b> (default): no. A route matches the condition if the destination instance ID of the route is included in <b>DestinationInstanceIds.N</b>.</para>
                /// </description></item>
                /// <item><description><para><b>true</b>: yes. A route matches the condition if the destination instance ID of the route is not included in <b>DestinationInstanceIds.N</b>.</para>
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
                /// <para>The list of destination instance types to match. The following instance types are supported:</para>
                /// <list type="bullet">
                /// <item><description><para><b>VPC</b>: VPC instance.</para>
                /// </description></item>
                /// <item><description><para><b>VBR</b>: VBR instance.</para>
                /// </description></item>
                /// </list>
                /// <remarks>
                /// <para>The list of destination instance types takes effect only when the direction of the route map is outbound.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("DestinationInstanceTypes")]
                [Validation(Required=false)]
                public List<string> DestinationInstanceTypes { get; set; }

                /// <summary>
                /// <para>The list of destination region IDs to match.</para>
                /// </summary>
                [NameInMap("DestinationRegionIds")]
                [Validation(Required=false)]
                public List<string> DestinationRegionIds { get; set; }

                /// <summary>
                /// <para>The list of destination route table IDs to match.</para>
                /// <remarks>
                /// <para>The list of destination route table IDs takes effect only when the direction of the route map is outbound.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("DestinationRouteTableIds")]
                [Validation(Required=false)]
                public List<string> DestinationRouteTableIds { get; set; }

                /// <summary>
                /// <para>The IP address type of the route to match. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>IPv4</b>: matches only IPv4 routes.</description></item>
                /// <item><description><b>IPv6</b>: matches only IPv6 routes.</description></item>
                /// </list>
                /// <para>You can leave this parameter empty to match routes of all types.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IPv4</para>
                /// </summary>
                [NameInMap("MatchAddressType")]
                [Validation(Required=false)]
                public string MatchAddressType { get; set; }

                /// <summary>
                /// <para>The list of route types to match. The following route types are supported:</para>
                /// <list type="bullet">
                /// <item><description><para><b>System</b>: system route, which is automatically generated by the system.</para>
                /// </description></item>
                /// <item><description><para><b>Custom</b>: custom route, which is manually added by a user.</para>
                /// </description></item>
                /// <item><description><para><b>BGP</b>: BGP route, which is propagated through the BGP routing protocol.</para>
                /// </description></item>
                /// </list>
                /// <para>You can specify multiple route types.</para>
                /// </summary>
                [NameInMap("RouteTypes")]
                [Validation(Required=false)]
                public List<string> RouteTypes { get; set; }

                /// <summary>
                /// <para>The list of source instance IDs to match. The following instance types are supported:</para>
                /// <list type="bullet">
                /// <item><description>Virtual private cloud (VPC) instance IDs</description></item>
                /// <item><description>Virtual border router (VBR) instance IDs</description></item>
                /// </list>
                /// </summary>
                [NameInMap("SourceInstanceIds")]
                [Validation(Required=false)]
                public List<string> SourceInstanceIds { get; set; }

                /// <summary>
                /// <para>Specifies whether to use the reverse match mode for the list of source instance IDs. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>false</b> (default): no. A route matches the condition if the source instance ID of the route is included in <b>SourceInstanceIds.N</b>.</para>
                /// </description></item>
                /// <item><description><para><b>true</b>: yes. A route matches the condition if the source instance ID of the route is not included in <b>SourceInstanceIds.N</b>.</para>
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
                /// <para>The list of source instance types to match. The following instance types are supported:</para>
                /// <list type="bullet">
                /// <item><description><para><b>VPC</b>: VPC instance.</para>
                /// </description></item>
                /// <item><description><para><b>VBR</b>: VBR instance.</para>
                /// </description></item>
                /// </list>
                /// </summary>
                [NameInMap("SourceInstanceTypes")]
                [Validation(Required=false)]
                public List<string> SourceInstanceTypes { get; set; }

                /// <summary>
                /// <para>The list of source region IDs to match.</para>
                /// </summary>
                [NameInMap("SourceRegionIds")]
                [Validation(Required=false)]
                public List<string> SourceRegionIds { get; set; }

                /// <summary>
                /// <para>The list of source route table IDs to match.</para>
                /// </summary>
                [NameInMap("SourceRouteTableIds")]
                [Validation(Required=false)]
                public List<string> SourceRouteTableIds { get; set; }

            }

            /// <summary>
            /// <para>The name of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Permit-Prod-Prefixes-Set-LP</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The priority of the rule. A smaller value indicates a higher priority.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("Priority")]
            [Validation(Required=false)]
            public int? Priority { get; set; }

            /// <summary>
            /// <para>The ID of the route map.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rm-0a1b2c3d4e5f6a7b8</para>
            /// </summary>
            [NameInMap("RouteMapId")]
            [Validation(Required=false)]
            public string RouteMapId { get; set; }

            /// <summary>
            /// <para>The ID of the route map rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rmr-3dm13f66wtctcnydup</para>
            /// </summary>
            [NameInMap("RouteMapRuleId")]
            [Validation(Required=false)]
            public string RouteMapRuleId { get; set; }

            /// <summary>
            /// <para>The actions to perform for the route map rule. After a route meets all the match conditions defined in <b>MatchConditions</b>, the system processes the route based on the actions defined in this parameter.</para>
            /// </summary>
            [NameInMap("SetActions")]
            [Validation(Required=false)]
            public ListRouteMapRulesResponseBodyRouteMapRulesSetActions SetActions { get; set; }
            public class ListRouteMapRulesResponseBodyRouteMapRulesSetActions : TeaModel {
                /// <summary>
                /// <para>The AS path to prepend when the regional gateway receives a route or performs a publish route entry operation.</para>
                /// <para>This parameter is mutually exclusive with <b>AsPathReplace</b> and cannot be specified at the same time.</para>
                /// <para>This parameter specifies the action to execute after a route meets the match conditions.</para>
                /// </summary>
                [NameInMap("AsPathPrepend")]
                [Validation(Required=false)]
                public List<long?> AsPathPrepend { get; set; }

                /// <summary>
                /// <para>The AS path to replace when the regional gateway receives a route or performs a publish route entry operation. The original AS path of the route is replaced with the list of AS numbers specified in this parameter.</para>
                /// <para>This parameter is mutually exclusive with <b>AsPathPrepend</b> and cannot be specified at the same time.</para>
                /// <para>This parameter specifies the action to execute after a route meets the match conditions.</para>
                /// </summary>
                [NameInMap("AsPathReplace")]
                [Validation(Required=false)]
                public List<long?> AsPathReplace { get; set; }

                /// <summary>
                /// <para>The community set to add to the route.</para>
                /// <para>Each community is in the format of n:m, where n and m range from <b>1</b> to <b>65535</b>. The community must comply with RFC 1997. Large communities (RFC 8092) are not supported.</para>
                /// <para>This parameter is mutually exclusive with <b>CommunityReplace</b> and cannot be specified at the same time.</para>
                /// <para>This parameter specifies the action to perform after a route meets the match conditions.</para>
                /// <remarks>
                /// <para>Incorrect community configurations may prevent routes from being advertised to the on-premises data center.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("CommunityAdd")]
                [Validation(Required=false)]
                public List<string> CommunityAdd { get; set; }

                /// <summary>
                /// <para>The community set to replace the original community of the route.</para>
                /// <para>Each community is in the format of n:m, where n and m range from <b>1</b> to <b>65535</b>. The community must comply with RFC 1997. Large communities (RFC 8092) are not supported.</para>
                /// <para>This parameter is mutually exclusive with <b>CommunityAdd</b> and cannot be specified at the same time.</para>
                /// <para>This parameter specifies the action to perform after a route meets the match conditions.</para>
                /// <remarks>
                /// <para>Incorrect community configurations may prevent routes from being advertised to the on-premises data center.</para>
                /// </remarks>
                /// </summary>
                [NameInMap("CommunityReplace")]
                [Validation(Required=false)]
                public List<string> CommunityReplace { get; set; }

                /// <summary>
                /// <para>Policy priority of the associated next route map rule.</para>
                /// <list type="bullet">
                /// <item><description>You can set policy priority of the associated route map rule only when <b>RouteAction</b> is set to <b>Permit</b>. Only the routes that are permitted can continue to match the associated next route map rule.</description></item>
                /// <item><description>Policy priority of the associated next route map rule must be lower than policy priority of the current route map rule.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("NextPriority")]
                [Validation(Required=false)]
                public long? NextPriority { get; set; }

                /// <summary>
                /// <para>The action to perform after all conditions are met. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>Permit</b>: permits the matched route.</para>
                /// </description></item>
                /// <item><description><para><b>Deny</b>: denies the matched route.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Permit</para>
                /// </summary>
                [NameInMap("RouteAction")]
                [Validation(Required=false)]
                public string RouteAction { get; set; }

            }

            /// <summary>
            /// <para>The status of the route map rule. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Creating</b>: The rule is being created.</description></item>
            /// <item><description><b>Updating</b>: The rule is being updated.</description></item>
            /// <item><description><b>Active</b>: The rule is available.</description></item>
            /// <item><description><b>Deleting</b>: The rule is being deleted.</description></item>
            /// <item><description><b>Deleted</b>: The rule is deleted.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
