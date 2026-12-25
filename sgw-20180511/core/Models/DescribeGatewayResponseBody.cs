// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeGatewayResponseBody : TeaModel {
        /// <summary>
        /// <para>The time when the gateway was activated. The timestamp is in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1578986214</para>
        /// </summary>
        [NameInMap("ActivatedTime")]
        [Validation(Required=false)]
        public long? ActivatedTime { get; set; }

        /// <summary>
        /// <para>The purchase and payment URL for the subscription gateway when the payment is incomplete.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://expense.console.aliyun.com/?returnExpense=true#/order/list/">https://expense.console.aliyun.com/?returnExpense=true#/order/list/</a></para>
        /// </summary>
        [NameInMap("BuyURL")]
        [Validation(Required=false)]
        public string BuyURL { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>500</para>
        /// </summary>
        [NameInMap("Capacity")]
        [Validation(Required=false)]
        public int? Capacity { get; set; }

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
        /// <para>The status code. A status code of 200 indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The instance ID of the subscription gateway in the sales system.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000fhosecoziy6ri****</para>
        /// </summary>
        [NameInMap("CommonBuyInstanceId")]
        [Validation(Required=false)]
        public string CommonBuyInstanceId { get; set; }

        /// <summary>
        /// <para>The time when the gateway was created. The timestamp is in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1532099461</para>
        /// </summary>
        [NameInMap("CreatedTime")]
        [Validation(Required=false)]
        public long? CreatedTime { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>120</para>
        /// </summary>
        [NameInMap("DataLoadInterval")]
        [Validation(Required=false)]
        public int? DataLoadInterval { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>Deprecated</para>
        /// </summary>
        [NameInMap("DataLoadType")]
        [Validation(Required=false)]
        public string DataLoadType { get; set; }

        /// <summary>
        /// <para>The description of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>For testing</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ECS instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-uf62406gy5vyao4y8***</para>
        /// </summary>
        [NameInMap("EcsInstanceId")]
        [Validation(Required=false)]
        public string EcsInstanceId { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ElasticGateway")]
        [Validation(Required=false)]
        public bool? ElasticGateway { get; set; }

        [NameInMap("ElasticNodes")]
        [Validation(Required=false)]
        public DescribeGatewayResponseBodyElasticNodes ElasticNodes { get; set; }
        public class DescribeGatewayResponseBodyElasticNodes : TeaModel {
            [NameInMap("ElasticNode")]
            [Validation(Required=false)]
            public List<string> ElasticNode { get; set; }

        }

        /// <summary>
        /// <para>The expiration status of the subscription gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>0: normal</para>
        /// </description></item>
        /// <item><description><para>1: expiring</para>
        /// </description></item>
        /// <item><description><para>2: expired</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ExpireStatus")]
        [Validation(Required=false)]
        public int? ExpireStatus { get; set; }

        /// <summary>
        /// <para>The expiration time of the subscription gateway. The timestamp is in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1532530021</para>
        /// </summary>
        [NameInMap("ExpiredTime")]
        [Validation(Required=false)]
        public long? ExpiredTime { get; set; }

        /// <summary>
        /// <para>The specifications of the gateway. This parameter is returned only if the gateway is a cloud gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Basic: basic</para>
        /// </description></item>
        /// <item><description><para>Standard: standard</para>
        /// </description></item>
        /// <item><description><para>Enhanced: enhanced</para>
        /// </description></item>
        /// <item><description><para>Advanced: advanced</para>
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
        /// <para>The gateway ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-0000ewknguw5o96vn***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The region of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("GatewayRegionId")]
        [Validation(Required=false)]
        public string GatewayRegionId { get; set; }

        /// <summary>
        /// <para>The type of the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>File: file gateway</para>
        /// </description></item>
        /// <item><description><para>Iscsi: block gateway</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>File</para>
        /// </summary>
        [NameInMap("GatewayType")]
        [Validation(Required=false)]
        public string GatewayType { get; set; }

        /// <summary>
        /// <para>The version of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.0.39</para>
        /// </summary>
        [NameInMap("GatewayVersion")]
        [Validation(Required=false)]
        public string GatewayVersion { get; set; }

        /// <summary>
        /// <para>Indicates whether the gateway is a high-availability gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("HighAvailability")]
        [Validation(Required=false)]
        public bool? HighAvailability { get; set; }

        /// <summary>
        /// <para>The mount IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>172.19.55.65</para>
        /// </summary>
        [NameInMap("InnerIp")]
        [Validation(Required=false)]
        public string InnerIp { get; set; }

        /// <summary>
        /// <para>The IPv6 address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2408:4004::ffff:ffff:ffff:ffff:ffff:ffff</para>
        /// </summary>
        [NameInMap("InnerIpv6Ip")]
        [Validation(Required=false)]
        public string InnerIpv6Ip { get; set; }

        /// <summary>
        /// <para>The public IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para><c>47.101.**.**</c></para>
        /// </summary>
        [NameInMap("Ip")]
        [Validation(Required=false)]
        public string Ip { get; set; }

        /// <summary>
        /// <para>Indicates whether the gateway is a pay-as-you-go gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: The gateway is a pay-as-you-go gateway.</para>
        /// </description></item>
        /// <item><description><para>false: The gateway is a subscription gateway.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsPostPaid")]
        [Validation(Required=false)]
        public bool? IsPostPaid { get; set; }

        /// <summary>
        /// <para>Indicates whether an upfront gateway is released upon expiration. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: The gateway is automatically released and directly accepted.</para>
        /// </description></item>
        /// <item><description><para>false: The billing method of the upfront gateway is automatically changed to the pay-as-you-go pattern upon expiration.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsReleaseAfterExpiration")]
        [Validation(Required=false)]
        public bool? IsReleaseAfterExpiration { get; set; }

        /// <summary>
        /// <para>The error keyword.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InternalError</para>
        /// </summary>
        [NameInMap("LastErrorKey")]
        [Validation(Required=false)]
        public string LastErrorKey { get; set; }

        /// <summary>
        /// <para>The location of the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Cloud: cloud gateway</para>
        /// </description></item>
        /// <item><description><para>On_Premise: on-premises gateway</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Cloud</para>
        /// </summary>
        [NameInMap("Location")]
        [Validation(Required=false)]
        public string Location { get; set; }

        /// <summary>
        /// <para><b>[Deprecated]</b></para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("MaxThroughput")]
        [Validation(Required=false)]
        public int? MaxThroughput { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The name of the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alex***</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The Internet bandwidth for data, in Mbit/s. This parameter is returned if the gateway is a cloud gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("PublicNetworkBandwidth")]
        [Validation(Required=false)]
        public int? PublicNetworkBandwidth { get; set; }

        /// <summary>
        /// <para>The renewal URL for the subscription gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://common-buy.aliyun.com/?commodityCode=hcs_sgw_csg_pre&orderType=RENEW&instanceId=ca-0007va9bnideidndn***#/renew">https://common-buy.aliyun.com/?commodityCode=hcs_sgw_csg_pre&amp;orderType=RENEW&amp;instanceId=ca-0007va9bnideidndn***#/renew</a></para>
        /// </summary>
        [NameInMap("RenewURL")]
        [Validation(Required=false)]
        public string RenewURL { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>736C7733-FCED-4AFB-8407-C325F210CE03</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The vSwitch ID of the secondary node for the high-availability gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1xw499jo5****</para>
        /// </summary>
        [NameInMap("SecondaryVSwitchId")]
        [Validation(Required=false)]
        public string SecondaryVSwitchId { get; set; }

        /// <summary>
        /// <para>The status of the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Initialized: initialized</para>
        /// </description></item>
        /// <item><description><para>Deactivated: deactivated</para>
        /// </description></item>
        /// <item><description><para>Activated: activated</para>
        /// </description></item>
        /// <item><description><para>Deploying: deploying</para>
        /// </description></item>
        /// <item><description><para>Running: running</para>
        /// </description></item>
        /// <item><description><para>Stopping: stopping</para>
        /// </description></item>
        /// <item><description><para>Stopped: stopped</para>
        /// </description></item>
        /// <item><description><para>Starting: starting</para>
        /// </description></item>
        /// <item><description><para>Rebooting: rebooting</para>
        /// </description></item>
        /// <item><description><para>Deleting: deleting</para>
        /// </description></item>
        /// <item><description><para>Failed: failed</para>
        /// </description></item>
        /// <item><description><para>Upgrading: upgrading</para>
        /// </description></item>
        /// <item><description><para>Modifying: modifying</para>
        /// </description></item>
        /// <item><description><para>Unknown: no heartbeat received for a long time</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Initialized</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the gateway cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sb-000dt67z4ijqfocpy***</para>
        /// </summary>
        [NameInMap("StorageBundleId")]
        [Validation(Required=false)]
        public string StorageBundleId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: yes</para>
        /// </description></item>
        /// <item><description><para>false: no</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The task ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t-0000iwdggbharrw6r***</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>See the GatewayType parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>File</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The actual specifications of the gateway in untrusted (<a href="https://www.alibabacloud.com/help/en/csg/user-guide/whatis-csg-on-cloud-box">Cloud Box</a>) scenarios.</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;The actual specifications of the gateway in untrusted (<a href="https://www.alibabacloud.com/help/zh/csg/product-overview/whatis-csg-on-cloud-box">Cloud Box</a>) scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs.g6.large</para>
        /// </summary>
        [NameInMap("UntrustedEnvInstanceType")]
        [Validation(Required=false)]
        public string UntrustedEnvInstanceType { get; set; }

        /// <summary>
        /// <para>&lt;props=&quot;china&quot;&gt;The OSS endpoint of the gateway in untrusted (<a href="https://www.alibabacloud.com/help/en/csg/user-guide/whatis-csg-on-cloud-box">Cloud Box</a>) scenarios.</para>
        /// <para>&lt;props=&quot;intl&quot;&gt;The OSS endpoint of the gateway in untrusted (<a href="https://www.alibabacloud.com/help/zh/csg/product-overview/whatis-csg-on-cloud-box">Cloud Box</a>) scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss-cn-hangzhou.aliyuncs.com</para>
        /// </summary>
        [NameInMap("UntrustedEnvOssEndpoint")]
        [Validation(Required=false)]
        public string UntrustedEnvOssEndpoint { get; set; }

        /// <summary>
        /// <para>The vSwitch ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1b3mvml55ziekq7e***</para>
        /// </summary>
        [NameInMap("VSwitchId")]
        [Validation(Required=false)]
        public string VSwitchId { get; set; }

        /// <summary>
        /// <para>The VPC ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-uf6j237kxmsw08auey***</para>
        /// </summary>
        [NameInMap("VpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

    }

}
