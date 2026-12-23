// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class AddDnsGtmAddressPoolRequest : TeaModel {
        /// <summary>
        /// <para>The list of addresses in the address pool.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Addr")]
        [Validation(Required=false)]
        public List<AddDnsGtmAddressPoolRequestAddr> Addr { get; set; }
        public class AddDnsGtmAddressPoolRequestAddr : TeaModel {
            /// <summary>
            /// <para>The address.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>223.5.XX.XX</para>
            /// </summary>
            [NameInMap("Addr")]
            [Validation(Required=false)]
            public string Addr { get; set; }

            /// <summary>
            /// <para>The attribution information of the address, in JSON string format.</para>
            /// <list type="bullet">
            /// <item><description>lineCode: the code of the line to which the address belongs.</description></item>
            /// <item><description>lineCodeRectifyType: the rectification type of the line to which the address belongs. Default value: AUTO. Valid values:<list type="bullet">
            /// <item><description>NO_NEED: no rectification.</description></item>
            /// <item><description>RECTIFIED: rectified.</description></item>
            /// <item><description>AUTO: automatic rectification.</description></item>
            /// </list>
            /// </description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;lineCodeRectifyType&quot;:&quot;AUTO&quot;, &quot;lineCode&quot;:[]}</para>
            /// </summary>
            [NameInMap("AttributeInfo")]
            [Validation(Required=false)]
            public string AttributeInfo { get; set; }

            /// <summary>
            /// <para>The weight of the address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("LbaWeight")]
            [Validation(Required=false)]
            public int? LbaWeight { get; set; }

            /// <summary>
            /// <para>The mode of the address. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>SMART: intelligent return.</description></item>
            /// <item><description>ONLINE: always online.</description></item>
            /// <item><description>OFFLINE: always offline.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SMART</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The description of the address.</para>
            /// 
            /// <b>Example:</b>
            /// <para>test</para>
            /// </summary>
            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

        }

        /// <summary>
        /// <para>The number of consecutive health check failures.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("EvaluationCount")]
        [Validation(Required=false)]
        public int? EvaluationCount { get; set; }

        /// <summary>
        /// <para>The instance ID. &lt;props=&quot;china&quot;&gt;You can obtain the instance ID by calling the <a href="https://www.alibabacloud.com/help/en/dns/api-alidns-2015-01-09-describednsgtminstances">DescribeDnsGtmInstances</a> operation.
        /// &lt;props=&quot;intl&quot;&gt;You can obtain the instance ID by calling the <a href="https://www.alibabacloud.com/help/zh/dns/api-alidns-2015-01-09-describednsgtminstances?spm=a2c63.p38356.help-menu-search-29697.d_0">DescribeDnsGtmInstances</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gtm-cn-cs02xyk****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The health check interval. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Interval")]
        [Validation(Required=false)]
        public int? Interval { get; set; }

        /// <summary>
        /// <para>The list of monitoring nodes in cities. When MonitorStatus is set to OPEN, at least one valid node must be configured in the node list.</para>
        /// </summary>
        [NameInMap("IspCityNode")]
        [Validation(Required=false)]
        public List<AddDnsGtmAddressPoolRequestIspCityNode> IspCityNode { get; set; }
        public class AddDnsGtmAddressPoolRequestIspCityNode : TeaModel {
            /// <summary>
            /// <para>The code of the city. When MonitorStatus is set to OPEN, CityCode cannot be empty.</para>
            /// <para>For specific valid values, refer to the response data of the DescribeDnsGtmMonitorAvailableConfig operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>503</para>
            /// </summary>
            [NameInMap("CityCode")]
            [Validation(Required=false)]
            public string CityCode { get; set; }

            /// <summary>
            /// <para>The code of the ISP. When MonitorStatus is set to OPEN, IspCode cannot be empty.
            /// For specific valid values, refer to the response data of the DescribeDnsGtmMonitorAvailableConfig operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>465</para>
            /// </summary>
            [NameInMap("IspCode")]
            [Validation(Required=false)]
            public string IspCode { get; set; }

        }

        /// <summary>
        /// <para>The language of specific response parameters. Default value: en. Valid values: en, zh, and ja.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The load balancing policy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ALL_RR: returns all addresses.</description></item>
        /// <item><description>RATIO: returns addresses based on weights.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALL_RR</para>
        /// </summary>
        [NameInMap("LbaStrategy")]
        [Validation(Required=false)]
        public string LbaStrategy { get; set; }

        /// <summary>
        /// <para>The extension information, which includes the parameters required for health checks of different protocols:</para>
        /// <list type="bullet">
        /// <item><description><para>HTTP or HTTPS:</para>
        /// <list type="bullet">
        /// <item><description>port: Health Check Port.</description></item>
        /// <item><description>host: Host Settings.</description></item>
        /// <item><description>path: the URL path.</description></item>
        /// <item><description>code: the return code. A value greater than this return code is considered abnormal. Valid values: 400 and 500.</description></item>
        /// <item><description>failureRate: the failed rate.</description></item>
        /// <item><description>sni: specifies whether to enable Server Name Indication (SNI). This parameter is only used for the HTTPS protocol. Valid values:<list type="bullet">
        /// <item><description>true: enables SNI.</description></item>
        /// <item><description>Other values: disables SNI.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>nodeType: the type of the monitoring node used for health checks when the IPAM pool type is DOMAIN. Valid values:<list type="bullet">
        /// <item><description>IPV4</description></item>
        /// <item><description>IPV6</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>PING:</para>
        /// <list type="bullet">
        /// <item><description>failureRate: the failed rate.</description></item>
        /// <item><description>packetNum: the number of ping packets.</description></item>
        /// <item><description>packetLossRate: the packet loss rate threshold.</description></item>
        /// <item><description>nodeType: the type of the monitoring node used for health checks when the IPAM pool type is DOMAIN. Valid values:<list type="bullet">
        /// <item><description>IPV4</description></item>
        /// <item><description>IPV6</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>TCP:</para>
        /// <list type="bullet">
        /// <item><description>port: Health Check Port.</description></item>
        /// <item><description>failureRate: the failed rate.</description></item>
        /// <item><description>nodeType: the type of the monitoring node used for health checks when the IPAM pool type is DOMAIN. Valid values:<list type="bullet">
        /// <item><description>IPV4</description></item>
        /// <item><description>IPV6</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;failureRate&quot;:50,&quot;port&quot;:80}</para>
        /// </summary>
        [NameInMap("MonitorExtendInfo")]
        [Validation(Required=false)]
        public string MonitorExtendInfo { get; set; }

        /// <summary>
        /// <para>The enabling status of health checks. Default value: CLOSE. If this parameter is set to OPEN, the health check configuration is verified. Otherwise, the configuration is discarded. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>OPEN: enabled.</description></item>
        /// <item><description>CLOSE: shutdown.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OPEN</para>
        /// </summary>
        [NameInMap("MonitorStatus")]
        [Validation(Required=false)]
        public string MonitorStatus { get; set; }

        /// <summary>
        /// <para>The name of the address pool.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The protocol used for health checks. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>HTTP</description></item>
        /// <item><description>HTTPS</description></item>
        /// <item><description>PING</description></item>
        /// <item><description>TCP</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>TCP</para>
        /// </summary>
        [NameInMap("ProtocolType")]
        [Validation(Required=false)]
        public string ProtocolType { get; set; }

        /// <summary>
        /// <para>The timeout period. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000</para>
        /// </summary>
        [NameInMap("Timeout")]
        [Validation(Required=false)]
        public int? Timeout { get; set; }

        /// <summary>
        /// <para>The type of the address pool. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>IPV4: IPv4 address</description></item>
        /// <item><description>IPV6: IPv6 address</description></item>
        /// <item><description>DOMAIN: domain name</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>IPV4</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
