// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Privatelink20200415.Models
{
    public class ListVpcEndpointsResponseBody : TeaModel {
        /// <summary>
        /// <para>The endpoints.</para>
        /// </summary>
        [NameInMap("Endpoints")]
        [Validation(Required=false)]
        public List<ListVpcEndpointsResponseBodyEndpoints> Endpoints { get; set; }
        public class ListVpcEndpointsResponseBodyEndpoints : TeaModel {
            /// <summary>
            /// <para>The IP version. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>IPv4</b>: IPv4.</description></item>
            /// <item><description><b>DualStack</b>: dual-stack.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>IPv4</para>
            /// </summary>
            [NameInMap("AddressIpVersion")]
            [Validation(Required=false)]
            public string AddressIpVersion { get; set; }

            /// <summary>
            /// <para>The connection bandwidth of the endpoint. Unit: Mbit/s.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1024</para>
            /// </summary>
            [NameInMap("Bandwidth")]
            [Validation(Required=false)]
            public long? Bandwidth { get; set; }

            /// <summary>
            /// <para>The endpoint connection status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Pending</b>: The connection is being modified.</para>
            /// </description></item>
            /// <item><description><para><b>Connecting</b>: The endpoint is being connected.</para>
            /// </description></item>
            /// <item><description><para><b>Connected</b>: The endpoint is connected.</para>
            /// </description></item>
            /// <item><description><para><b>Disconnecting</b>: The endpoint is being disconnected.</para>
            /// </description></item>
            /// <item><description><para><b>Disconnected</b>: The endpoint is disconnected.</para>
            /// </description></item>
            /// <item><description><para><b>Deleting</b>: The connection is being deleted.</para>
            /// </description></item>
            /// <item><description><para><b>ServiceDeleted</b>: The endpoint service corresponding to the endpoint is deleted.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Disconnected</para>
            /// </summary>
            [NameInMap("ConnectionStatus")]
            [Validation(Required=false)]
            public string ConnectionStatus { get; set; }

            /// <summary>
            /// <para>The time when the endpoint was created. The time follows the ISO 8601 standard in the YYYY-MM-DDTHH:mm:ssZ format. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-09-24T18:00:07Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The cross-region bandwidth of the endpoint. Unit: Mbit/s.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("CrossRegionBandwidth")]
            [Validation(Required=false)]
            public int? CrossRegionBandwidth { get; set; }

            /// <summary>
            /// <para>The business status of the endpoint. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Normal</b>: normal.</para>
            /// </description></item>
            /// <item><description><para><b>FinancialLocked</b>: financial lock.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Normal</para>
            /// </summary>
            [NameInMap("EndpointBusinessStatus")]
            [Validation(Required=false)]
            public string EndpointBusinessStatus { get; set; }

            /// <summary>
            /// <para>The description of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is my Endpoint.</para>
            /// </summary>
            [NameInMap("EndpointDescription")]
            [Validation(Required=false)]
            public string EndpointDescription { get; set; }

            /// <summary>
            /// <para>The domain name of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ep-hp33b2e43fays7s8****.epsrv-hp3xdsq46ael67lo****.cn-huhehaote.privatelink.aliyuncs.com</para>
            /// </summary>
            [NameInMap("EndpointDomain")]
            [Validation(Required=false)]
            public string EndpointDomain { get; set; }

            /// <summary>
            /// <para>The ID of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ep-hp33b2e43fays7s8****</para>
            /// </summary>
            [NameInMap("EndpointId")]
            [Validation(Required=false)]
            public string EndpointId { get; set; }

            /// <summary>
            /// <para>The name of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("EndpointName")]
            [Validation(Required=false)]
            public string EndpointName { get; set; }

            /// <summary>
            /// <para>The endpoint status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Creating</b>: The endpoint is being created.</para>
            /// </description></item>
            /// <item><description><para><b>Active</b>: The endpoint is available.</para>
            /// </description></item>
            /// <item><description><para><b>Pending</b>: The endpoint is being modified.</para>
            /// </description></item>
            /// <item><description><para><b>Deleting</b>: The endpoint is being deleted.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Active</para>
            /// </summary>
            [NameInMap("EndpointStatus")]
            [Validation(Required=false)]
            public string EndpointStatus { get; set; }

            /// <summary>
            /// <para>The endpoint type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Interface</b>: interface endpoint.</para>
            /// </description></item>
            /// <item><description><para><b>Reverse</b>: reverse endpoint.</para>
            /// </description></item>
            /// <item><description><para><b>GatewayLoadBalancer</b>: Gateway Load Balancer (GWLB) endpoint.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Interface</para>
            /// </summary>
            [NameInMap("EndpointType")]
            [Validation(Required=false)]
            public string EndpointType { get; set; }

            /// <summary>
            /// <para>The cross-region bandwidth link type of the endpoint. This parameter takes effect only for cross-region endpoints. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>Platinum: Platinum.</description></item>
            /// <item><description>Gold: Gold.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Gold</para>
            /// </summary>
            [NameInMap("LinkType")]
            [Validation(Required=false)]
            public string LinkType { get; set; }

            /// <summary>
            /// <para>The RAM access policy. For more information about access policy definitions, see <a href="https://help.aliyun.com/document_detail/93738.html">Access policy elements</a>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{\n  &quot;Version&quot;: &quot;1&quot;,\n  &quot;Statement&quot;: [\n    {\n      &quot;Effect&quot;: &quot;Allow&quot;,\n      &quot;Action&quot;: &quot;<em>&quot;,\n      &quot;Principal&quot;: &quot;</em>&quot;,\n      &quot;Resource&quot;: &quot;*&quot;\n    }\n  ]\n}</para>
            /// </summary>
            [NameInMap("PolicyDocument")]
            [Validation(Required=false)]
            public string PolicyDocument { get; set; }

            /// <summary>
            /// <para>Specifies whether to enable managed protection. This parameter takes effect only for Security Token Service (STS) calls. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: enabled. After managed protection is enabled, only the user who created the endpoint can modify or delete the endpoint by using STS.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: disabled.</para>
            /// </description></item>
            /// </list>
            /// </summary>
            [NameInMap("ProtectedEnabled")]
            [Validation(Required=false)]
            public bool? ProtectedEnabled { get; set; }

            /// <summary>
            /// <para>The region ID of the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-huhehaote</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ID of the resource configuration associated with the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rcfg-ec1gw8vn30u2kkpr6i3r****</para>
            /// </summary>
            [NameInMap("ResourceConfigurationId")]
            [Validation(Required=false)]
            public string ResourceConfigurationId { get; set; }

            /// <summary>
            /// <para>The resource instance ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>Specifies whether the endpoint and the endpoint service belong to the same account. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: yes.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: no.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ResourceOwner")]
            [Validation(Required=false)]
            public bool? ResourceOwner { get; set; }

            /// <summary>
            /// <para>The ID of the endpoint service associated with the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>epsrv-hp3vpx8yqxblby3i****</para>
            /// </summary>
            [NameInMap("ServiceId")]
            [Validation(Required=false)]
            public string ServiceId { get; set; }

            /// <summary>
            /// <para>The name of the endpoint service associated with the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>com.aliyuncs.privatelink.cn-huhehaote.epsrv-hp3xdsq46ael67lo****</para>
            /// </summary>
            [NameInMap("ServiceName")]
            [Validation(Required=false)]
            public string ServiceName { get; set; }

            /// <summary>
            /// <para>The region ID of the endpoint service associated with the endpoint.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-huhehaote</para>
            /// </summary>
            [NameInMap("ServiceRegionId")]
            [Validation(Required=false)]
            public string ServiceRegionId { get; set; }

            /// <summary>
            /// <para>The list of tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListVpcEndpointsResponseBodyEndpointsTags> Tags { get; set; }
            public class ListVpcEndpointsResponseBodyEndpointsTags : TeaModel {
                /// <summary>
                /// <para>The tag key of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FinanceDept</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value of the instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FinanceJoshua</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The VPC to which the endpoint belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vpc-hp356stwkxg3fn2xe****</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <para>Specifies whether to support nearest access resolution for the endpoint domain name of the connected service. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: yes.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: no.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ZoneAffinityEnabled")]
            [Validation(Required=false)]
            public bool? ZoneAffinityEnabled { get; set; }

        }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no next query is required.</description></item>
        /// <item><description>If <b>NextToken</b> is returned, the value indicates the token for the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>caeba0bbb2be03f84eb48b699f0a****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0ED8D006-F706-4D23-88ED-E11ED28DCAC0</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
