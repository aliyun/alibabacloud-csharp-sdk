// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pvtz20180101.Models
{
    public class DescribeResolverRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of associated self-managed DNS clusters.</para>
        /// </summary>
        [NameInMap("BindEdgeDnsClusters")]
        [Validation(Required=false)]
        public List<DescribeResolverRuleResponseBodyBindEdgeDnsClusters> BindEdgeDnsClusters { get; set; }
        public class DescribeResolverRuleResponseBodyBindEdgeDnsClusters : TeaModel {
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
            /// <para>Test 1</para>
            /// </summary>
            [NameInMap("ClusterName")]
            [Validation(Required=false)]
            public string ClusterName { get; set; }

            /// <summary>
            /// <para>The ID of the owner of the self-managed DNS cluster.</para>
            /// 
            /// <b>Example:</b>
            /// <para>52352345</para>
            /// </summary>
            [NameInMap("ClusterUserId")]
            [Validation(Required=false)]
            public long? ClusterUserId { get; set; }

        }

        /// <summary>
        /// <para>The list of VPCs associated with the forwarding rule.</para>
        /// </summary>
        [NameInMap("BindVpcs")]
        [Validation(Required=false)]
        public List<DescribeResolverRuleResponseBodyBindVpcs> BindVpcs { get; set; }
        public class DescribeResolverRuleResponseBodyBindVpcs : TeaModel {
            /// <summary>
            /// <para>The ID of the region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The name of the region.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hangzhou test</para>
            /// </summary>
            [NameInMap("RegionName")]
            [Validation(Required=false)]
            public string RegionName { get; set; }

            /// <summary>
            /// <para>The VPC ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-f8zvrvr1payllgz38****</para>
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
            /// <item><description><para>STANDARD: standard VPC.</para>
            /// </description></item>
            /// <item><description><para>EDS: Elastic Desktop Service (EDS) workspace VPC.</para>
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
            /// <para>The ID of the VPC owner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>32454****</para>
            /// </summary>
            [NameInMap("VpcUserId")]
            [Validation(Required=false)]
            public string VpcUserId { get; set; }

        }

        /// <summary>
        /// <para>The creation time. The format is yyyy-MM-dd HH:mm:ss.</para>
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
        /// <para>The list of destination IP addresses.</para>
        /// </summary>
        [NameInMap("ForwardIps")]
        [Validation(Required=false)]
        public List<DescribeResolverRuleResponseBodyForwardIps> ForwardIps { get; set; }
        public class DescribeResolverRuleResponseBodyForwardIps : TeaModel {
            /// <summary>
            /// <para>The destination IP address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>172.16.XX.XX</para>
            /// </summary>
            [NameInMap("Ip")]
            [Validation(Required=false)]
            public string Ip { get; set; }

            /// <summary>
            /// <para>The destination port number.</para>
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
        /// <para>Forwarding rule-test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13D5113B-7E34-407F-A9C1-D96CD2B04277</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The type of the forwarding rule. Only forwarding to external IP addresses is supported. Valid values:</para>
        /// <para>OUTBOUND: forwards traffic to external IP addresses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OUTBOUND</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The update time. The format is yyyy-MM-dd HH:mm:ss.</para>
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
        /// <para>The name of the forwarding zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("ZoneName")]
        [Validation(Required=false)]
        public string ZoneName { get; set; }

    }

}
