// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vpc20160428.Models
{
    public class CreateFlowLogRequest : TeaModel {
        /// <summary>
        /// <para>The sampling interval of the flow log. Unit: minutes. Valid values: <b>1</b>, <b>5</b>, and <b>10</b> (default).</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("AggregationInterval")]
        [Validation(Required=false)]
        public int? AggregationInterval { get; set; }

        /// <summary>
        /// <para>The description of the flow log.</para>
        /// <para>The description must be 1 to 256 characters in length and cannot start with <c>http://</c> or <c>https://</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>This is my Flowlog.</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the flow log.</para>
        /// <para>The name must be 1 to 128 characters in length and cannot start with <c>http://</c> or <c>https://</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>myFlowlog</para>
        /// </summary>
        [NameInMap("FlowLogName")]
        [Validation(Required=false)]
        public string FlowLogName { get; set; }

        /// <summary>
        /// <para>The IP version of the traffic captured by the flow log.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IPv4</para>
        /// </summary>
        [NameInMap("IpVersion")]
        [Validation(Required=false)]
        public string IpVersion { get; set; }

        /// <summary>
        /// <para>The custom log field format of the flow log. The format consists of one or more <c>${field_name}</c> variables separated by spaces. The fields cannot be duplicated and must be supported. If this parameter is left empty or set to <c>DEFAULT</c>, the default log fields are used. Supported fields: account-id, vpc-id, vswitch-id, vm-id, eni-id, start, end, srcaddr, srcport, dstaddr, dstport, packets, bytes, direction, protocol, action, traffic_path, type, log-status, tcp-flags, flow-encryption, and version. The flow-encryption field is an encrypted field and can be used only after it is separately enabled. The format can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>${account-id} ${vpc-id} ${srcaddr} ${dstaddr}</para>
        /// </summary>
        [NameInMap("LogFormat")]
        [Validation(Required=false)]
        public string LogFormat { get; set; }

        /// <summary>
        /// <para>The name of the Logstore that stores the captured traffic.</para>
        /// <list type="bullet">
        /// <item><description>The Logstore name can contain only lowercase letters, digits, hyphens (-), and underscores (_).</description></item>
        /// <item><description>The name must start and end with a lowercase letter or a digit.</description></item>
        /// <item><description>The name must be 3 to 63 characters in length.</description></item>
        /// <item><description>This parameter must be configured together with ProjectName. If ProjectName, LogStoreName, and TrafficAnalyzerId are all left empty, the system returns the MissingParam.TrafficAnalyzerIdOrLogProjectOrLogStore error.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FlowLogStore</para>
        /// </summary>
        [NameInMap("LogStoreName")]
        [Validation(Required=false)]
        public string LogStoreName { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The name of the Simple Log Service project that manages the captured traffic.</para>
        /// <list type="bullet">
        /// <item><description>The project name can contain only lowercase letters, digits, and hyphens (-).</description></item>
        /// <item><description>The name must start and end with a lowercase letter or a digit.</description></item>
        /// <item><description>The name must be 3 to 63 characters in length.</description></item>
        /// <item><description>This parameter must be configured together with LogStoreName. If ProjectName, LogStoreName, and TrafficAnalyzerId are all left empty, the system returns the MissingParam.TrafficAnalyzerIdOrLogProjectOrLogStore error.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FlowLogProject</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The region ID of the flow log. You can call the <a href="https://help.aliyun.com/document_detail/448570.html">DescribeRegions</a> operation to obtain the region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-qingdao</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfmxazdjdhd****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the resource whose traffic you want to capture.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eni-askldfas****</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The type of the resource whose traffic you want to capture. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>NetworkInterface</b>: elastic network interfaces (ENIs).</para>
        /// </description></item>
        /// <item><description><para><b>VSwitch</b>: all elastic network interfaces (ENIs) in the vSwitch.</para>
        /// </description></item>
        /// <item><description><para><b>VPC</b>: all elastic network interfaces (ENIs) in the virtual private cloud (VPC).</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NetworkInterface</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The tags of the resource.</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateFlowLogRequestTag> Tag { get; set; }
        public class CreateFlowLogRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key of the resource. You can specify up to 20 tag keys. If you specify this parameter, do not enter an empty string.</para>
            /// <para>A tag key can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FinanceDept</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value of the resource. You can specify up to 20 tag values. If you specify this parameter, you can enter an empty string.</para>
            /// <para>A tag value can be up to 128 characters in length. It cannot start with <c>aliyun</c> or <c>acs:</c>, and cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FinanceJoshua</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The traffic path to capture. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>all</b> (default): captures all traffic.</description></item>
        /// <item><description><b>internetGateway</b>: captures traffic that accesses the Internet.</description></item>
        /// <item><description><b>natGateway</b>: captures traffic through NAT gateway.</description></item>
        /// <item><description><b>vpnGateway</b>: captures traffic through VPN gateway.</description></item>
        /// <item><description><b>transitRouter</b>: captures traffic through TR.</description></item>
        /// <item><description><b>gatewayEndpoint</b>: captures traffic through gateway endpoint.</description></item>
        /// <item><description><b>vbr</b>: captures traffic through VBR.</description></item>
        /// <item><description><b>ecr</b>: captures traffic through ECR.</description></item>
        /// <item><description><b>ipv4Gateway</b>: captures traffic that accesses the Internet through the IPv4 gateway.</description></item>
        /// <item><description><b>gatewayLoadBalancerEndpoint</b>: captures traffic through GWLB endpoint (Gateway Load Balancer endpoint (GWLBe)).</description></item>
        /// </list>
        /// </summary>
        [NameInMap("TrafficPath")]
        [Validation(Required=false)]
        public List<string> TrafficPath { get; set; }

        /// <summary>
        /// <para>The traffic type to capture. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>All</b>: all traffic.</para>
        /// </description></item>
        /// <item><description><para><b>Allow</b>: traffic allowed by access control.</para>
        /// </description></item>
        /// <item><description><para><b>Drop</b>: traffic that access control rules deny.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>All</para>
        /// </summary>
        [NameInMap("TrafficType")]
        [Validation(Required=false)]
        public string TrafficType { get; set; }

    }

}
