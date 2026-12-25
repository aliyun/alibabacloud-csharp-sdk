// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class CreateGatewayRequest : TeaModel {
        /// <summary>
        /// <para>The category of the gateway. Default value: <c>Aliyun</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Aliyun</para>
        /// </summary>
        [NameInMap("Category")]
        [Validation(Required=false)]
        public string Category { get; set; }

        /// <summary>
        /// <para>The description of the gateway. The description must be 0 to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>For testing</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The specifications of the gateway. <b>This parameter affects billing</b>. <b>For more information</b>, see <a href="https://help.aliyun.com/document_detail/126872.html?spm=a2c4g.11186623.2.18.2d7376e8ZmSIJp#concept-126872-zh">Billable items and billing methods</a>.
        /// &lt;props=&quot;intl&quot;&gt;The specifications of the gateway. <b>This parameter affects billing</b>. <b>For more information</b>, see <a href="https://www.alibabacloud.com/help/zh/csg/billable-items-and-billing-methods">Billable items and billing methods</a>.</para>
        /// <para>If your gateway is deployed in an on-premises data center, you can ignore this parameter.</para>
        /// <para>If your gateway is deployed on Alibaba Cloud, valid values are:</para>
        /// <list type="bullet">
        /// <item><description><para>Basic: Basic</para>
        /// </description></item>
        /// <item><description><para>Standard: Standard</para>
        /// </description></item>
        /// <item><description><para>Enhanced: Enhanced</para>
        /// </description></item>
        /// <item><description><para>Advanced: Advanced</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Basic</para>
        /// </summary>
        [NameInMap("GatewayClass")]
        [Validation(Required=false)]
        public string GatewayClass { get; set; }

        /// <summary>
        /// <para>The location of the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Cloud: cloud gateway.</para>
        /// </description></item>
        /// <item><description><para>On_Premise: on-premises gateway.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Cloud</para>
        /// </summary>
        [NameInMap("Location")]
        [Validation(Required=false)]
        public string Location { get; set; }

        /// <summary>
        /// <para>The name of the gateway. The name must be 1 to 60 characters in length, start with a letter or a Chinese character, and can contain letters, Chinese characters, digits, underscores (_), hyphens (-), and periods (.).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alex***</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The billing method of the gateway. <b>This parameter affects billing</b>. <b>For more information</b>, see <a href="https://help.aliyun.com/document_detail/126872.html?spm=a2c4g.11186623.2.18.2d7376e8ZmSIJp#concept-126872-zh">Billable items and billing methods</a>.
        /// &lt;props=&quot;intl&quot;&gt;The billing method of the gateway. <b>This parameter affects billing</b>. <b>For more information</b>, see <a href="https://www.alibabacloud.com/help/zh/csg/billable-items-and-billing-methods">Billable items and billing methods</a>.
        /// Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: pay-as-you-go.</para>
        /// </description></item>
        /// <item><description><para>false: subscription.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: false (subscription).</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("PostPaid")]
        [Validation(Required=false)]
        public bool? PostPaid { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The Internet bandwidth for data transmission. Unit: Mbit/s. Valid values: 5 to 200. <b>This parameter affects billing</b>. <b>For more information</b>, see <a href="https://help.aliyun.com/document_detail/126872.html?spm=a2c4g.11186623.2.18.2d7376e8ZmSIJp#concept-126872-zh">Billable items and billing methods</a>.
        /// &lt;props=&quot;intl&quot;&gt;The Internet bandwidth for data transmission. Unit: Mbit/s. Valid values: 5 to 200. <b>This parameter affects billing</b>. <b>For more information</b>, see <a href="https://www.alibabacloud.com/help/zh/csg/billable-items-and-billing-methods">Billable items and billing methods</a>.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is supported only by cloud gateways. Ignore this parameter for on-premises gateways.</description></item>
        /// <item><description>Configure this parameter only when you need to mount OSS buckets across regions.</description></item>
        /// <item><description>If you set this parameter to 0 or leave it empty, the default value 5 is used.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PublicNetworkBandwidth")]
        [Validation(Required=false)]
        public int? PublicNetworkBandwidth { get; set; }

        /// <summary>
        /// <para>Specifies whether to release the gateway upon expiration when the billing method is upfront. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: The gateway undergoes automatic release and is directly accepted back upon expiration.</para>
        /// </description></item>
        /// <item><description><para>false: The billing method of the gateway is automatically changed to the pay-as-you-go pattern after the upfront billing expires.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ReleaseAfterExpiration")]
        [Validation(Required=false)]
        public bool? ReleaseAfterExpiration { get; set; }

        /// <summary>
        /// <para>The ID of the resource region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("ResourceRegionId")]
        [Validation(Required=false)]
        public string ResourceRegionId { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch for the secondary node of the high-availability gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1krhkglx3nahcx9s***</para>
        /// </summary>
        [NameInMap("SecondaryVSwitchId")]
        [Validation(Required=false)]
        public string SecondaryVSwitchId { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The ID of the gateway cluster. This parameter is required if you do not specify the ResourceRegionId parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sb-0001b2otnkdxrigeq***</para>
        /// </summary>
        [NameInMap("StorageBundleId")]
        [Validation(Required=false)]
        public string StorageBundleId { get; set; }

        /// <summary>
        /// <para>The type of the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>File: file gateway.</para>
        /// </description></item>
        /// <item><description><para>Iscsi: block gateway.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>File</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;Instance ID of the untrusted (<a href="https://www.alibabacloud.com/help/en/csg/user-guide/whatis-csg-on-cloud-box">CloudBox</a>) instance.</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;Instance ID of the untrusted (<a href="https://www.alibabacloud.com/help/zh/csg/product-overview/whatis-csg-on-cloud-box">CloudBox</a>) instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cb-2vcdsa32432***</para>
        /// </summary>
        [NameInMap("UntrustedEnvId")]
        [Validation(Required=false)]
        public string UntrustedEnvId { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The actual specifications of the gateway in an untrusted (<a href="https://www.alibabacloud.com/help/en/csg/user-guide/whatis-csg-on-cloud-box">CloudBox</a>) scenario.</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;The actual specifications of the gateway in an untrusted (<a href="https://www.alibabacloud.com/help/zh/csg/product-overview/whatis-csg-on-cloud-box">CloudBox</a>) scenario.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.g6.large</para>
        /// </summary>
        [NameInMap("UntrustedEnvInstanceType")]
        [Validation(Required=false)]
        public string UntrustedEnvInstanceType { get; set; }

        /// <summary>
        /// <para>The ID of the vSwitch. If your gateway is deployed in an on-premises data center, you can ignore this parameter.</para>
        /// <list type="bullet">
        /// <item><description><para>The vSwitch must be in the same VPC as the Elastic Computing Service server that you want to mount.</para>
        /// </description></item>
        /// <item><description><para>If no gateway resources can be allocated in the active zone where the current vSwitch is deployed, create a vSwitch in another zone.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1krhkglx3nahkb9s***</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

    }

}
