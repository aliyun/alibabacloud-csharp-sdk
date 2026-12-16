// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vpc20160428.Models
{
    public class ListTrafficMirrorFiltersResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of entries returned in the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Count")]
        [Validation(Required=false)]
        public int? Count { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The token used to query the next page of results. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If <b>NextToken</b> is empty, no subsequent query is required.</description></item>
        /// <item><description>If <b>NextToken</b> returns a value, the value indicates the token used to start the next query.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>739CA01C-92EB-4C69-BCC0-280149C6F41E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public string TotalCount { get; set; }

        /// <summary>
        /// <para>The list of traffic mirror filter details.</para>
        /// </summary>
        [NameInMap("TrafficMirrorFilters")]
        [Validation(Required=false)]
        public List<ListTrafficMirrorFiltersResponseBodyTrafficMirrorFilters> TrafficMirrorFilters { get; set; }
        public class ListTrafficMirrorFiltersResponseBodyTrafficMirrorFilters : TeaModel {
            /// <summary>
            /// <para>The creation time of the traffic mirror filter. The time is displayed in UTC and follows the ISO 8601 standard. The time is accurate to minutes and formatted as YYYY-MM-DDThh:mmZ.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2023-09-05T15:26Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The list of outbound rule details.</para>
            /// </summary>
            [NameInMap("EgressRules")]
            [Validation(Required=false)]
            public List<ListTrafficMirrorFiltersResponseBodyTrafficMirrorFiltersEgressRules> EgressRules { get; set; }
            public class ListTrafficMirrorFiltersResponseBodyTrafficMirrorFiltersEgressRules : TeaModel {
                /// <summary>
                /// <para>The collection policy of the outbound rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>accept</b>: Captures network traffic.</description></item>
                /// <item><description><b>drop</b>: Does not capture network traffic.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>accept</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public string Action { get; set; }

                /// <summary>
                /// <para>The destination CIDR block of the network traffic for the outbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.0.0/24</para>
                /// </summary>
                [NameInMap("DestinationCidrBlock")]
                [Validation(Required=false)]
                public string DestinationCidrBlock { get; set; }

                /// <summary>
                /// <para>The destination port range of the network traffic for the outbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>22/40</para>
                /// </summary>
                [NameInMap("DestinationPortRange")]
                [Validation(Required=false)]
                public string DestinationPortRange { get; set; }

                /// <summary>
                /// <para>The IP version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IPv4</para>
                /// </summary>
                [NameInMap("IpVersion")]
                [Validation(Required=false)]
                public string IpVersion { get; set; }

                /// <summary>
                /// <para>The priority of the outbound rule. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The protocol type of the network traffic to be mirrored for the outbound rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>ALL</b>: All protocols.</description></item>
                /// <item><description><b>ICMP</b>: Internet Control Message Protocol.</description></item>
                /// <item><description><b>TCP</b>: Transmission Control Protocol.</description></item>
                /// <item><description><b>UDP</b>: User Datagram Protocol.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>TCP</para>
                /// </summary>
                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

                /// <summary>
                /// <para>The source CIDR block of the network traffic for the outbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10.0.0.0/24</para>
                /// </summary>
                [NameInMap("SourceCidrBlock")]
                [Validation(Required=false)]
                public string SourceCidrBlock { get; set; }

                /// <summary>
                /// <para>The source port range of the network traffic for the outbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>22/40</para>
                /// </summary>
                [NameInMap("SourcePortRange")]
                [Validation(Required=false)]
                public string SourcePortRange { get; set; }

                /// <summary>
                /// <para>The direction of the network traffic. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>egress</b>: Outbound.</para>
                /// </description></item>
                /// <item><description><para><b>ingress</b>: Inbound.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>egress</para>
                /// </summary>
                [NameInMap("TrafficDirection")]
                [Validation(Required=false)]
                public string TrafficDirection { get; set; }

                /// <summary>
                /// <para>The instance ID of the traffic mirror filter associated with the outbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tmf-j6cmls82xnc86vtpe****</para>
                /// </summary>
                [NameInMap("TrafficMirrorFilterId")]
                [Validation(Required=false)]
                public string TrafficMirrorFilterId { get; set; }

                /// <summary>
                /// <para>The instance ID of the outbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tmr-j6c89rzmtd3hhdugq****</para>
                /// </summary>
                [NameInMap("TrafficMirrorFilterRuleId")]
                [Validation(Required=false)]
                public string TrafficMirrorFilterRuleId { get; set; }

                /// <summary>
                /// <para>The status of the outbound rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>Creating</b>: The rule is being created.</para>
                /// </description></item>
                /// <item><description><para><b>Created</b>: The rule is created.</para>
                /// </description></item>
                /// <item><description><para><b>Modifying</b>: The rule is being modified.</para>
                /// </description></item>
                /// <item><description><para><b>Deleting</b>: The rule is being deleted.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Created</para>
                /// </summary>
                [NameInMap("TrafficMirrorFilterRuleStatus")]
                [Validation(Required=false)]
                public string TrafficMirrorFilterRuleStatus { get; set; }

            }

            /// <summary>
            /// <para>The list of inbound rule details.</para>
            /// </summary>
            [NameInMap("IngressRules")]
            [Validation(Required=false)]
            public List<ListTrafficMirrorFiltersResponseBodyTrafficMirrorFiltersIngressRules> IngressRules { get; set; }
            public class ListTrafficMirrorFiltersResponseBodyTrafficMirrorFiltersIngressRules : TeaModel {
                /// <summary>
                /// <para>The collection policy of the inbound rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>accept</b>: Captures network traffic.</description></item>
                /// <item><description><b>drop</b>: Does not capture network traffic.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>accept</para>
                /// </summary>
                [NameInMap("Action")]
                [Validation(Required=false)]
                public string Action { get; set; }

                /// <summary>
                /// <para>The destination CIDR block of the network traffic for the inbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.0.0.0/0</para>
                /// </summary>
                [NameInMap("DestinationCidrBlock")]
                [Validation(Required=false)]
                public string DestinationCidrBlock { get; set; }

                /// <summary>
                /// <para>The destination port range of the network traffic for the inbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>-1/-1</para>
                /// </summary>
                [NameInMap("DestinationPortRange")]
                [Validation(Required=false)]
                public string DestinationPortRange { get; set; }

                /// <summary>
                /// <para>The IP version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>IPv4</para>
                /// </summary>
                [NameInMap("IpVersion")]
                [Validation(Required=false)]
                public string IpVersion { get; set; }

                /// <summary>
                /// <para>The priority of the inbound rule. A smaller value indicates a higher priority.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Priority")]
                [Validation(Required=false)]
                public int? Priority { get; set; }

                /// <summary>
                /// <para>The protocol type of the network traffic to be mirrored for the inbound rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>ALL</b>: All protocols.</description></item>
                /// <item><description><b>ICMP</b>: Internet Control Message Protocol.</description></item>
                /// <item><description><b>TCP</b>: Transmission Control Protocol.</description></item>
                /// <item><description><b>UDP</b>: User Datagram Protocol.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ALL</para>
                /// </summary>
                [NameInMap("Protocol")]
                [Validation(Required=false)]
                public string Protocol { get; set; }

                /// <summary>
                /// <para>The source CIDR block of the network traffic for the inbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.0.0.0/0</para>
                /// </summary>
                [NameInMap("SourceCidrBlock")]
                [Validation(Required=false)]
                public string SourceCidrBlock { get; set; }

                /// <summary>
                /// <para>The destination port range of the network traffic for the inbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>-1/-1</para>
                /// </summary>
                [NameInMap("SourcePortRange")]
                [Validation(Required=false)]
                public string SourcePortRange { get; set; }

                /// <summary>
                /// <para>The direction of the network traffic. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>egress</b>: Outbound.</para>
                /// </description></item>
                /// <item><description><para><b>ingress</b>: Inbound.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ingress</para>
                /// </summary>
                [NameInMap("TrafficDirection")]
                [Validation(Required=false)]
                public string TrafficDirection { get; set; }

                /// <summary>
                /// <para>The instance ID of the traffic mirror filter associated with the inbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tmf-j6cmls82xnc86vtpe****</para>
                /// </summary>
                [NameInMap("TrafficMirrorFilterId")]
                [Validation(Required=false)]
                public string TrafficMirrorFilterId { get; set; }

                /// <summary>
                /// <para>The instance ID of the inbound rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tmr-j6cezu8e68rnpepet****</para>
                /// </summary>
                [NameInMap("TrafficMirrorFilterRuleId")]
                [Validation(Required=false)]
                public string TrafficMirrorFilterRuleId { get; set; }

                /// <summary>
                /// <para>The status of the inbound rule. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><para><b>Creating</b>: The rule is being created.</para>
                /// </description></item>
                /// <item><description><para><b>Created</b>: The rule is created.</para>
                /// </description></item>
                /// <item><description><para><b>Modifying</b>: The rule is being modified.</para>
                /// </description></item>
                /// <item><description><para><b>Deleting</b>: The rule is being deleted.</para>
                /// </description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Created</para>
                /// </summary>
                [NameInMap("TrafficMirrorFilterRuleStatus")]
                [Validation(Required=false)]
                public string TrafficMirrorFilterRuleStatus { get; set; }

            }

            /// <summary>
            /// <para>The ID of the resource group to which the traffic mirroring belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-bp67acfmxazb4ph****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>The list of tags.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<ListTrafficMirrorFiltersResponseBodyTrafficMirrorFiltersTags> Tags { get; set; }
            public class ListTrafficMirrorFiltersResponseBodyTrafficMirrorFiltersTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FinanceDept</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>FinanceJoshua</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The description of the traffic mirror filter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This is a filter.</para>
            /// </summary>
            [NameInMap("TrafficMirrorFilterDescription")]
            [Validation(Required=false)]
            public string TrafficMirrorFilterDescription { get; set; }

            /// <summary>
            /// <para>The instance ID of the traffic mirror filter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tmf-j6cmls82xnc86vtpe****</para>
            /// </summary>
            [NameInMap("TrafficMirrorFilterId")]
            [Validation(Required=false)]
            public string TrafficMirrorFilterId { get; set; }

            /// <summary>
            /// <para>The name of the traffic mirror filter.</para>
            /// 
            /// <b>Example:</b>
            /// <para>abc</para>
            /// </summary>
            [NameInMap("TrafficMirrorFilterName")]
            [Validation(Required=false)]
            public string TrafficMirrorFilterName { get; set; }

            /// <summary>
            /// <para>The status of the traffic mirror filter. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Creating</b>: The filter is being created.</para>
            /// </description></item>
            /// <item><description><para><b>Created</b>: The filter is created.</para>
            /// </description></item>
            /// <item><description><para><b>Modifying</b>: The filter is being modified.</para>
            /// </description></item>
            /// <item><description><para><b>Deleting</b>: The filter is being deleted.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("TrafficMirrorFilterStatus")]
            [Validation(Required=false)]
            public string TrafficMirrorFilterStatus { get; set; }

        }

    }

}
