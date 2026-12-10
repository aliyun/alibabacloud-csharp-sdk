// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class CreateNetworkPathRequest : TeaModel {
        /// <summary>
        /// <para>The description of the network path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Analyze ECS-to-ECS path</para>
        /// </summary>
        [NameInMap("NetworkPathDescription")]
        [Validation(Required=false)]
        public string NetworkPathDescription { get; set; }

        /// <summary>
        /// <para>The name of the path.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs2PublicIp</para>
        /// </summary>
        [NameInMap("NetworkPathName")]
        [Validation(Required=false)]
        public string NetworkPathName { get; set; }

        /// <summary>
        /// <para>The protocol type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>tcp</b>: Transmission Control Protocol (TCP).</description></item>
        /// <item><description><b>udp</b>: User Datagram Protocol (UDP).</description></item>
        /// <item><description><b>icmp</b>: Internet Control Message Protocol (ICMP).</description></item>
        /// </list>
        /// <remarks>
        /// <para>You must specify the Protocol parameter when you call this operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>tcp</para>
        /// </summary>
        [NameInMap("Protocol")]
        [Validation(Required=false)]
        public string Protocol { get; set; }

        /// <summary>
        /// <para>The ID of the region where the network analysis path is created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource group to which the path belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm27qsxjj****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The UID of the Alibaba Cloud account to which the source resource belongs. This parameter takes effect only when the multi-account mode is enabled. If you do not specify this parameter, the UID of the caller&quot;s Alibaba Cloud account is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("SourceAliUid")]
        [Validation(Required=false)]
        public long? SourceAliUid { get; set; }

        /// <summary>
        /// <para>The ID of the source resource.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-2zef4ngqfarepyun****</para>
        /// </summary>
        [NameInMap("SourceId")]
        [Validation(Required=false)]
        public string SourceId { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>172.17.0.10</para>
        /// </summary>
        [NameInMap("SourceIpAddress")]
        [Validation(Required=false)]
        public string SourceIpAddress { get; set; }

        /// <summary>
        /// <para>The source port.</para>
        /// 
        /// <b>Example:</b>
        /// <para>443</para>
        /// </summary>
        [NameInMap("SourcePort")]
        [Validation(Required=false)]
        public int? SourcePort { get; set; }

        /// <summary>
        /// <para>The type of the source resource. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ecs</b>: Elastic Compute Service (ECS) instance.</description></item>
        /// <item><description><b>internetIp</b>: public IP address.</description></item>
        /// <item><description><b>vsw</b>: vSwitch.</description></item>
        /// <item><description><b>vpn</b>: VPN gateway.</description></item>
        /// <item><description><b>vbr</b>: Virtual Border Router (VBR).</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The list of tags.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Key&quot;:&quot;role&quot;,&quot;Value&quot;:&quot;ops&quot;}]</para>
        /// </summary>
        [NameInMap("Tag")]
        [Validation(Required=false)]
        public List<CreateNetworkPathRequestTag> Tag { get; set; }
        public class CreateNetworkPathRequestTag : TeaModel {
            /// <summary>
            /// <para>The tag key. The key can be up to 128 characters in length, and cannot start with <c>aliyun</c> or <c>acs:</c>. It cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// <para>You can add up to 20 tags in a single call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>role</para>
            /// </summary>
            [NameInMap("Key")]
            [Validation(Required=false)]
            public string Key { get; set; }

            /// <summary>
            /// <para>The tag value. You can specify up to 20 tag values. The value can be an empty string.</para>
            /// <para>The value can be up to 128 characters in length, and cannot start with <c>aliyun</c> or <c>acs:</c>. It cannot contain <c>http://</c> or <c>https://</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ops</para>
            /// </summary>
            [NameInMap("Value")]
            [Validation(Required=false)]
            public string Value { get; set; }

        }

        /// <summary>
        /// <para>The UID of the Alibaba Cloud account to which the destination resource belongs. This parameter takes effect only when the multi-account mode is enabled. If you do not specify this parameter, the UID of the caller&quot;s Alibaba Cloud account is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123457</para>
        /// </summary>
        [NameInMap("TargetAliUid")]
        [Validation(Required=false)]
        public long? TargetAliUid { get; set; }

        /// <summary>
        /// <para>The ID of the destination resource.</para>
        /// <remarks>
        /// <para>You must specify the TargetId parameter when you call this operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp13d0e064gubm****</para>
        /// </summary>
        [NameInMap("TargetId")]
        [Validation(Required=false)]
        public string TargetId { get; set; }

        /// <summary>
        /// <para>The destination IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>192.168.0.20</para>
        /// </summary>
        [NameInMap("TargetIpAddress")]
        [Validation(Required=false)]
        public string TargetIpAddress { get; set; }

        /// <summary>
        /// <para>The destination port.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("TargetPort")]
        [Validation(Required=false)]
        public int? TargetPort { get; set; }

        /// <summary>
        /// <para>The type of the destination resource. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ecs</b>: Elastic Compute Service (ECS) instance. </description></item>
        /// <item><description><b>internetIp</b>: public IP address.</description></item>
        /// <item><description><b>vsw</b>: vSwitch.</description></item>
        /// <item><description><b>vpn</b>: VPN gateway.</description></item>
        /// <item><description><b>vbr</b>: Virtual Border Router (VBR).</description></item>
        /// <item><description><b>clb</b>: Classic Load Balancer (CLB) instance.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You must specify the TargetType parameter when you call this operation.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("TargetType")]
        [Validation(Required=false)]
        public string TargetType { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the multi-account mode. If you set this parameter to true, the management account of the resource directory or the delegated administrator of Network Intelligence Service (NIS) can specify the source and destination accounts within its management scope. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UseMultiAccount")]
        [Validation(Required=false)]
        public bool? UseMultiAccount { get; set; }

    }

}
