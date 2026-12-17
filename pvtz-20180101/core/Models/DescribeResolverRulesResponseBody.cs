// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class DescribeResolverRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The current page number of the returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A10E03D7-808C-422D-9144-F8586C2E2297</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of forwarding rules.</para>
        /// </summary>
        [NameInMap("Rules")]
        [Validation(Required=false)]
        public List<DescribeResolverRulesResponseBodyRules> Rules { get; set; }
        public class DescribeResolverRulesResponseBodyRules : TeaModel {
            /// <summary>
            /// <para>The list of associated self-managed DNS clusters.</para>
            /// </summary>
            [NameInMap("BindEdgeDnsClusters")]
            [Validation(Required=false)]
            public List<DescribeResolverRulesResponseBodyRulesBindEdgeDnsClusters> BindEdgeDnsClusters { get; set; }
            public class DescribeResolverRulesResponseBodyRulesBindEdgeDnsClusters : TeaModel {
                /// <summary>
                /// <para>The ID of the self-managed DNS cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1344387</para>
                /// </summary>
                [NameInMap("ClusterId")]
                [Validation(Required=false)]
                public string ClusterId { get; set; }

                /// <summary>
                /// <para>The name of the self-managed DNS cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Test1</para>
                /// </summary>
                [NameInMap("ClusterName")]
                [Validation(Required=false)]
                public string ClusterName { get; set; }

                /// <summary>
                /// <para>The user ID of the owner of the self-managed DNS cluster.</para>
                /// 
                /// <b>Example:</b>
                /// <para>52352345</para>
                /// </summary>
                [NameInMap("ClusterUserId")]
                [Validation(Required=false)]
                public long? ClusterUserId { get; set; }

            }

            /// <summary>
            /// <para>The list of associated VPCs.</para>
            /// </summary>
            [NameInMap("BindVpcs")]
            [Validation(Required=false)]
            public List<DescribeResolverRulesResponseBodyRulesBindVpcs> BindVpcs { get; set; }
            public class DescribeResolverRulesResponseBodyRulesBindVpcs : TeaModel {
                /// <summary>
                /// <para>The ID of the region to which the VPC belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-wulanchabu</para>
                /// </summary>
                [NameInMap("RegionId")]
                [Validation(Required=false)]
                public string RegionId { get; set; }

                /// <summary>
                /// <para>The name of the region to which the VPC belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>China (Ulanqab)</para>
                /// </summary>
                [NameInMap("RegionName")]
                [Validation(Required=false)]
                public string RegionName { get; set; }

                /// <summary>
                /// <para>The ID of the VPC, which is the unique identifier of the VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-0jl96awrjt75ezglc****</para>
                /// </summary>
                [NameInMap("VpcId")]
                [Validation(Required=false)]
                public string VpcId { get; set; }

                /// <summary>
                /// <para>The name of the VPC.</para>
                /// 
                /// <b>Example:</b>
                /// <para>vpc-name-test</para>
                /// </summary>
                [NameInMap("VpcName")]
                [Validation(Required=false)]
                public string VpcName { get; set; }

                /// <summary>
                /// <para>The type of the VPC. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para>STANDARD: Standard VPC.</para>
                /// </description></item>
                /// <item><description><para>EDS: EDS workspace VPC.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>STANDARD</para>
                /// </summary>
                [NameInMap("VpcType")]
                [Validation(Required=false)]
                public string VpcType { get; set; }

                /// <summary>
                /// <para>The UID of the Alibaba Cloud account to which the VPC actually belongs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>141339776561****</para>
                /// </summary>
                [NameInMap("VpcUserId")]
                [Validation(Required=false)]
                public string VpcUserId { get; set; }

            }

            /// <summary>
            /// <para>The creation time. Format: yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-07-13 10:51:44</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The creation timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1594608704000</para>
            /// </summary>
            [NameInMap("CreateTimestamp")]
            [Validation(Required=false)]
            public long? CreateTimestamp { get; set; }

            /// <summary>
            /// <para>The ID of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hr****</para>
            /// </summary>
            [NameInMap("EndpointId")]
            [Validation(Required=false)]
            public string EndpointId { get; set; }

            /// <summary>
            /// <para>The name of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Endpoint-test</para>
            /// </summary>
            [NameInMap("EndpointName")]
            [Validation(Required=false)]
            public string EndpointName { get; set; }

            /// <summary>
            /// <para>The IP addresses and ports of the external DNS system. The IP addresses and ports of the destination servers to which DNS query traffic is forwarded.</para>
            /// </summary>
            [NameInMap("ForwardIps")]
            [Validation(Required=false)]
            public List<DescribeResolverRulesResponseBodyRulesForwardIps> ForwardIps { get; set; }
            public class DescribeResolverRulesResponseBodyRulesForwardIps : TeaModel {
                /// <summary>
                /// <para>The destination IP address for forwarding.</para>
                /// 
                /// <b>Example:</b>
                /// <para>172.16.XX.XX</para>
                /// </summary>
                [NameInMap("Ip")]
                [Validation(Required=false)]
                public string Ip { get; set; }

                /// <summary>
                /// <para>The port number of the destination IP address for forwarding.</para>
                /// 
                /// <b>Example:</b>
                /// <para>80</para>
                /// </summary>
                [NameInMap("Port")]
                [Validation(Required=false)]
                public int? Port { get; set; }

            }

            /// <summary>
            /// <para>The ID of the forwarding rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hr****</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The name of the forwarding rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ForwardingRule-test</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The list of priority forwarding configurations.</para>
            /// </summary>
            [NameInMap("PriorityForwardConfigs")]
            [Validation(Required=false)]
            public List<DescribeResolverRulesResponseBodyRulesPriorityForwardConfigs> PriorityForwardConfigs { get; set; }
            public class DescribeResolverRulesResponseBodyRulesPriorityForwardConfigs : TeaModel {
                /// <summary>
                /// <para>The list of DoH service addresses provided by Alibaba Cloud DNS.</para>
                /// </summary>
                [NameInMap("AlidnsServiceAddresses")]
                [Validation(Required=false)]
                public List<string> AlidnsServiceAddresses { get; set; }

                /// <summary>
                /// <para>The list of custom DoH service addresses.</para>
                /// </summary>
                [NameInMap("CustomAddresses")]
                [Validation(Required=false)]
                public List<string> CustomAddresses { get; set; }

                /// <summary>
                /// <para>The enabling status of the priority forwarding configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>enable</para>
                /// </summary>
                [NameInMap("EnableStatus")]
                [Validation(Required=false)]
                public string EnableStatus { get; set; }

                /// <summary>
                /// <para>The priority of the priority forwarding configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The protocol used for priority forwarding.</para>
                /// 
                /// <b>Example:</b>
                /// <para>doh</para>
                /// </summary>
                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

            }

            /// <summary>
            /// <para>The type of the forwarding rule. Currently, only forwarding to external IP addresses is supported. Valid values:</para>
            /// <para>OUTBOUND: Forward to external IP addresses.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OUTBOUND</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The update time. Format: yyyy-MM-dd HH:mm:ss.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2020-07-13 10:51:44</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

            /// <summary>
            /// <para>The update timestamp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1594608704000</para>
            /// </summary>
            [NameInMap("UpdateTimestamp")]
            [Validation(Required=false)]
            public long? UpdateTimestamp { get; set; }

            /// <summary>
            /// <para>The domain name (zone) for which resolution requests need to be forwarded.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example.com</para>
            /// </summary>
            [NameInMap("ZoneName")]
            [Validation(Required=false)]
            public string ZoneName { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalItems")]
        [Validation(Required=false)]
        public int? TotalItems { get; set; }

        /// <summary>
        /// <para>The total number of pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalPages")]
        [Validation(Required=false)]
        public int? TotalPages { get; set; }

    }

}
