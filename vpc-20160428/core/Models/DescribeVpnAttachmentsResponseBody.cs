// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vpc20160428.Models
{
    public class DescribeVpnAttachmentsResponseBody : TeaModel {
        /// <summary>
        /// <para>The page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page for paging in a paged query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9F0725BB-186A-3564-91C3-AAE48042F853</para>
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
        public int? TotalCount { get; set; }

        /// <summary>
        /// <para>The list of IPsec-VPN connections attached to transit router instances.</para>
        /// </summary>
        [NameInMap("VpnAttachments")]
        [Validation(Required=false)]
        public List<DescribeVpnAttachmentsResponseBodyVpnAttachments> VpnAttachments { get; set; }
        public class DescribeVpnAttachmentsResponseBodyVpnAttachments : TeaModel {
            /// <summary>
            /// <para>The type of resource to which the IPsec-VPN connection is attached. Valid value: <b>CEN</b>, which indicates that the IPsec-VPN connection is attached to a transit router instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CEN</para>
            /// </summary>
            [NameInMap("AttachType")]
            [Validation(Required=false)]
            public string AttachType { get; set; }

            /// <summary>
            /// <para>Specifies whether the IPsec-VPN connection is attached to a cross-account transit router instance.</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: yes.</description></item>
            /// <item><description><b>false</b>: no.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("CrossAccountAuthorized")]
            [Validation(Required=false)]
            public bool? CrossAccountAuthorized { get; set; }

            /// <summary>
            /// <para>The description of the IPsec-VPN connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>desctest</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The ID of the IPsec-VPN connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vco-p0w2jpkhi2eeop6q6****</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The name of the IPsec-VPN connection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nametest1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The system tags of the IPsec-VPN connection.</para>
            /// <para>You can use system tags to check whether the IPsec-VPN connection supports Border Gateway Protocol (BGP). You can ignore other attributes.</para>
            /// <para><b>BGPSupport</b>: specifies whether the IPsec-VPN connection supports BGP.</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: supported.</description></item>
            /// <item><description><b>false</b>: not supported.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;description&quot;:&quot;Forwarding 1.7.22&quot;,&quot;VisuallySsl&quot;:&quot;true&quot;,&quot;PbrPriority&quot;:&quot;true&quot;,&quot;BGPSupport&quot;:&quot;true&quot;,&quot;IDaaSNewVersion&quot;:&quot;true&quot;}</para>
            /// </summary>
            [NameInMap("Tag")]
            [Validation(Required=false)]
            public string Tag { get; set; }

            /// <summary>
            /// <para>The list of tags associated with the IPsec-VPN connection.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<DescribeVpnAttachmentsResponseBodyVpnAttachmentsTags> Tags { get; set; }
            public class DescribeVpnAttachmentsResponseBodyVpnAttachmentsTags : TeaModel {
                /// <summary>
                /// <para>The tag key.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TagKey</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The tag value.</para>
                /// 
                /// <b>Example:</b>
                /// <para>TagValue</para>
                /// </summary>
                [NameInMap("Value")]
                [Validation(Required=false)]
                public string Value { get; set; }

            }

            /// <summary>
            /// <para>The instance ID of the transit router (a vRouter used to forward traffic and manage routing) to which the IPsec-VPN connection is attached.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tr-p0wkh4yryb1dnanqw****</para>
            /// </summary>
            [NameInMap("TransitRouterId")]
            [Validation(Required=false)]
            public string TransitRouterId { get; set; }

            /// <summary>
            /// <para>The name of the transit router instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>nametest2</para>
            /// </summary>
            [NameInMap("TransitRouterName")]
            [Validation(Required=false)]
            public string TransitRouterName { get; set; }

            /// <summary>
            /// <para>The bandwidth specification of a single VPN tunnel. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>Standard</b> (default): standard. The default bandwidth is 1 Gbps.</description></item>
            /// <item><description><b>Large</b>: large. The default bandwidth is 3 Gbps.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Standard</para>
            /// </summary>
            [NameInMap("TunnelBandwidth")]
            [Validation(Required=false)]
            public string TunnelBandwidth { get; set; }

            /// <summary>
            /// <para>The inner IP protocol stack version of the tunnel. Valid values: <b>ipv4</b> (default) and <b>ipv6</b>. This parameter cannot be modified after the connection is created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ipv6</para>
            /// </summary>
            [NameInMap("TunnelInsideIpVersion")]
            [Validation(Required=false)]
            public string TunnelInsideIpVersion { get; set; }

        }

    }

}
