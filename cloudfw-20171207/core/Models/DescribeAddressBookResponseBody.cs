// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class DescribeAddressBookResponseBody : TeaModel {
        /// <summary>
        /// <para>The address books.</para>
        /// </summary>
        [NameInMap("Acls")]
        [Validation(Required=false)]
        public List<DescribeAddressBookResponseBodyAcls> Acls { get; set; }
        public class DescribeAddressBookResponseBodyAcls : TeaModel {
            /// <summary>
            /// <para>The ID of the ACK cluster connector.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ac-7c1bad6c3cc84c33baab</para>
            /// </summary>
            [NameInMap("AckClusterConnectorId")]
            [Validation(Required=false)]
            public string AckClusterConnectorId { get; set; }

            /// <summary>
            /// <para>The name of the ACK cluster connector.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ack-cluster-connector-name</para>
            /// </summary>
            [NameInMap("AckClusterConnectorName")]
            [Validation(Required=false)]
            public string AckClusterConnectorName { get; set; }

            /// <summary>
            /// <para>The list of ACK cluster pod labels.</para>
            /// </summary>
            [NameInMap("AckLabels")]
            [Validation(Required=false)]
            public List<DescribeAddressBookResponseBodyAclsAckLabels> AckLabels { get; set; }
            public class DescribeAddressBookResponseBodyAclsAckLabels : TeaModel {
                /// <summary>
                /// <para>The key of the ACK cluster pod label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>app</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The value of the ACK cluster pod label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>storage-operator</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The list of ACK cluster pod namespaces.</para>
            /// </summary>
            [NameInMap("AckNamespaces")]
            [Validation(Required=false)]
            public List<string> AckNamespaces { get; set; }

            /// <summary>
            /// <para>The list of addresses in the address book.</para>
            /// <para>When GroupType is <c>port</c>:</para>
            /// <list type="bullet">
            /// <item><description>Elements are uniformly formatted as <c>start port/end port</c>. A single port is returned as an identical range. For example, if you enter <c>443</c>, <c>443/443</c> is returned. If you enter <c>80</c>, <c>80/80</c> is returned, regardless of whether a range format was used during input.</description></item>
            /// <item><description>Elements are returned in ascending order of start ports. <b>The order is not guaranteed to match the input order</b>. Multiple ranges with the same start port are returned adjacently, and their relative order is not guaranteed by the API.</description></item>
            /// <item><description>Equivalent formats (such as <c>80</c> and <c>80/80</c>) are deduplicated, and only one entry is returned.</description></item>
            /// </list>
            /// <para>Input and readback comparison examples:</para>
            /// <table>
            /// <thead>
            /// <tr>
            /// <th>Input AddressList</th>
            /// <th>Returned AddressList</th>
            /// </tr>
            /// </thead>
            /// <tbody><tr>
            /// <td><c>443,8100/8110</c></td>
            /// <td><c>[&quot;443/443&quot;,&quot;8100/8110&quot;]</c></td>
            /// </tr>
            /// <tr>
            /// <td><c>8100/8110,443,9,1000,80,80/80,80/90</c></td>
            /// <td><c>[&quot;9/9&quot;,&quot;80/80&quot;,&quot;80/90&quot;,&quot;443/443&quot;,&quot;1000/1000&quot;,&quot;8100/8110&quot;]</c></td>
            /// </tr>
            /// </tbody></table>
            /// <para>When comparing port sets, callers must use set semantics (ignore element order and normalize single ports to the <c>start/end</c> format before comparison). Do not rely on element order or original formats. Otherwise, differences may be detected even when the content remains unchanged.</para>
            /// </summary>
            [NameInMap("AddressList")]
            [Validation(Required=false)]
            public List<string> AddressList { get; set; }

            /// <summary>
            /// <para>The number of addresses in the address book.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("AddressListCount")]
            [Validation(Required=false)]
            public int? AddressListCount { get; set; }

            /// <summary>
            /// <para>The list of addresses with single address descriptions in the address book.</para>
            /// </summary>
            [NameInMap("Addresses")]
            [Validation(Required=false)]
            public List<DescribeAddressBookResponseBodyAclsAddresses> Addresses { get; set; }
            public class DescribeAddressBookResponseBodyAclsAddresses : TeaModel {
                /// <summary>
                /// <para>The address information in the address book.</para>
                /// 
                /// <b>Example:</b>
                /// <para>192.168.0.1/32</para>
                /// </summary>
                [NameInMap("Address")]
                [Validation(Required=false)]
                public string Address { get; set; }

                /// <summary>
                /// <para>The single address description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Single Address Description</para>
                /// </summary>
                [NameInMap("Note")]
                [Validation(Required=false)]
                public string Note { get; set; }

            }

            /// <summary>
            /// <para>The list of member accounts in the asset address book.</para>
            /// </summary>
            [NameInMap("AssetMemberUids")]
            [Validation(Required=false)]
            public List<long?> AssetMemberUids { get; set; }

            /// <summary>
            /// <para>The list of regions and resource types for the asset address book.</para>
            /// </summary>
            [NameInMap("AssetRegionResourceTypes")]
            [Validation(Required=false)]
            public List<DescribeAddressBookResponseBodyAclsAssetRegionResourceTypes> AssetRegionResourceTypes { get; set; }
            public class DescribeAddressBookResponseBodyAclsAssetRegionResourceTypes : TeaModel {
                /// <summary>
                /// <para>The ID of the asset region.</para>
                /// 
                /// <b>Example:</b>
                /// <para>all</para>
                /// </summary>
                [NameInMap("AssetRegionId")]
                [Validation(Required=false)]
                public string AssetRegionId { get; set; }

                /// <summary>
                /// <para>The asset type.</para>
                /// </summary>
                [NameInMap("ResourceType")]
                [Validation(Required=false)]
                public DescribeAddressBookResponseBodyAclsAssetRegionResourceTypesResourceType ResourceType { get; set; }
                public class DescribeAddressBookResponseBodyAclsAssetRegionResourceTypesResourceType : TeaModel {
                    /// <summary>
                    /// <para>The IPv4 asset type.</para>
                    /// </summary>
                    [NameInMap("Ipv4")]
                    [Validation(Required=false)]
                    public DescribeAddressBookResponseBodyAclsAssetRegionResourceTypesResourceTypeIpv4 Ipv4 { get; set; }
                    public class DescribeAddressBookResponseBodyAclsAssetRegionResourceTypesResourceTypeIpv4 : TeaModel {
                        /// <summary>
                        /// <para>The AIGatewayEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("AiGatewayEIP")]
                        [Validation(Required=false)]
                        public bool? AiGatewayEIP { get; set; }

                        /// <summary>
                        /// <para>The AlbEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("AlbEIP")]
                        [Validation(Required=false)]
                        public bool? AlbEIP { get; set; }

                        /// <summary>
                        /// <para>The ApigEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("ApiGatewayEIP")]
                        [Validation(Required=false)]
                        public bool? ApiGatewayEIP { get; set; }

                        /// <summary>
                        /// <para>The BastionHostEgressIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("BastionHostEgressIP")]
                        [Validation(Required=false)]
                        public bool? BastionHostEgressIP { get; set; }

                        /// <summary>
                        /// <para>The BastionHostIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("BastionHostIP")]
                        [Validation(Required=false)]
                        public bool? BastionHostIP { get; set; }

                        /// <summary>
                        /// <para>The BastionHostIngressIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("BastionHostIngressIP")]
                        [Validation(Required=false)]
                        public bool? BastionHostIngressIP { get; set; }

                        /// <summary>
                        /// <para>The EIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EIP")]
                        [Validation(Required=false)]
                        public bool? EIP { get; set; }

                        /// <summary>
                        /// <para>The EcsEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EcsEIP")]
                        [Validation(Required=false)]
                        public bool? EcsEIP { get; set; }

                        /// <summary>
                        /// <para>The EcsPublicIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EcsPublicIP")]
                        [Validation(Required=false)]
                        public bool? EcsPublicIP { get; set; }

                        /// <summary>
                        /// <para>The EniEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EniEIP")]
                        [Validation(Required=false)]
                        public bool? EniEIP { get; set; }

                        /// <summary>
                        /// <para>The GaEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("GaEIP")]
                        [Validation(Required=false)]
                        public bool? GaEIP { get; set; }

                        /// <summary>
                        /// <para>The HAVIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("HAVIP")]
                        [Validation(Required=false)]
                        public bool? HAVIP { get; set; }

                        /// <summary>
                        /// <para>The NatEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("NatEIP")]
                        [Validation(Required=false)]
                        public bool? NatEIP { get; set; }

                        /// <summary>
                        /// <para>The NatPublicIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("NatPublicIP")]
                        [Validation(Required=false)]
                        public bool? NatPublicIP { get; set; }

                        /// <summary>
                        /// <para>The NlbEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("NlbEIP")]
                        [Validation(Required=false)]
                        public bool? NlbEIP { get; set; }

                        /// <summary>
                        /// <para>The SlbEIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>true</para>
                        /// </summary>
                        [NameInMap("SlbEIP")]
                        [Validation(Required=false)]
                        public bool? SlbEIP { get; set; }

                        /// <summary>
                        /// <para>The SlbPublicIP asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("SlbPublicIP")]
                        [Validation(Required=false)]
                        public bool? SlbPublicIP { get; set; }

                    }

                    /// <summary>
                    /// <para>The IPv6 asset type.</para>
                    /// </summary>
                    [NameInMap("Ipv6")]
                    [Validation(Required=false)]
                    public DescribeAddressBookResponseBodyAclsAssetRegionResourceTypesResourceTypeIpv6 Ipv6 { get; set; }
                    public class DescribeAddressBookResponseBodyAclsAssetRegionResourceTypesResourceTypeIpv6 : TeaModel {
                        /// <summary>
                        /// <para>The AIGatewayEIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("AiGatewayEIPv6")]
                        [Validation(Required=false)]
                        public bool? AiGatewayEIPv6 { get; set; }

                        /// <summary>
                        /// <para>The AlbIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("AlbIPv6")]
                        [Validation(Required=false)]
                        public bool? AlbIPv6 { get; set; }

                        /// <summary>
                        /// <para>The ApigEIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("ApiGatewayEIPv6")]
                        [Validation(Required=false)]
                        public bool? ApiGatewayEIPv6 { get; set; }

                        /// <summary>
                        /// <para>The EcsIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EcsIPv6")]
                        [Validation(Required=false)]
                        public bool? EcsIPv6 { get; set; }

                        /// <summary>
                        /// <para>The EniEIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("EniEIPv6")]
                        [Validation(Required=false)]
                        public bool? EniEIPv6 { get; set; }

                        /// <summary>
                        /// <para>The GaEIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("GaEIPv6")]
                        [Validation(Required=false)]
                        public bool? GaEIPv6 { get; set; }

                        /// <summary>
                        /// <para>The NlbIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("NlbIPv6")]
                        [Validation(Required=false)]
                        public bool? NlbIPv6 { get; set; }

                        /// <summary>
                        /// <para>The SlbIPv6 asset type.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>false</para>
                        /// </summary>
                        [NameInMap("SlbIPv6")]
                        [Validation(Required=false)]
                        public bool? SlbIPv6 { get; set; }

                    }

                }

            }

            /// <summary>
            /// <para>Specifies whether to automatically add the public IP addresses of ECS instances that match new tags to the address book. This includes newly purchased ECS instances with tags configured and ECS instances with modified tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AutoAddTagEcs")]
            [Validation(Required=false)]
            public int? AutoAddTagEcs { get; set; }

            /// <summary>
            /// <para>The description of the address book.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DEMO</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The name of the address book.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo_address_book</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The type of the address book.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ip</para>
            /// </summary>
            [NameInMap("GroupType")]
            [Validation(Required=false)]
            public string GroupType { get; set; }

            /// <summary>
            /// <para>The unique ID of the address book.</para>
            /// 
            /// <b>Example:</b>
            /// <para>f04ac7ce-628b-4cb7-be61-310222b7****</para>
            /// </summary>
            [NameInMap("GroupUuid")]
            [Validation(Required=false)]
            public string GroupUuid { get; set; }

            /// <summary>
            /// <para>The number of times the address book is referenced.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("ReferenceCount")]
            [Validation(Required=false)]
            public int? ReferenceCount { get; set; }

            /// <summary>
            /// <para>The region of the ACK cluster connector to which the address book belongs when GroupType is set to an ACK address book.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing</para>
            /// </summary>
            [NameInMap("RegionNo")]
            [Validation(Required=false)]
            public string RegionNo { get; set; }

            /// <summary>
            /// <para>The list of ECS tags.</para>
            /// </summary>
            [NameInMap("TagList")]
            [Validation(Required=false)]
            public List<DescribeAddressBookResponseBodyAclsTagList> TagList { get; set; }
            public class DescribeAddressBookResponseBodyAclsTagList : TeaModel {
                /// <summary>
                /// <para>The key of the ECS tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>company</para>
                /// </summary>
                [NameInMap("TagKey")]
                [Validation(Required=false)]
                public string TagKey { get; set; }

                /// <summary>
                /// <para>The value of the ECS tag.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ALL VALUE</para>
                /// </summary>
                [NameInMap("TagValue")]
                [Validation(Required=false)]
                public string TagValue { get; set; }

            }

            /// <summary>
            /// <para>The relationship between multiple ECS tags.</para>
            /// 
            /// <b>Example:</b>
            /// <para>and</para>
            /// </summary>
            [NameInMap("TagRelation")]
            [Validation(Required=false)]
            public string TagRelation { get; set; }

        }

        /// <summary>
        /// <para>The page number of the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public string PageNo { get; set; }

        /// <summary>
        /// <para>The number of address books on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public string PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>B36F150A-1E27-43AA-B72C-D2AC712F09DA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of address books.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public string TotalCount { get; set; }

    }

}
