// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class AddDnsGtmMonitorRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the address pool. &lt;props=&quot;china&quot;&gt;You can obtain the ID by calling the <a href="https://www.alibabacloud.com/help/en/dns/api-alidns-2015-01-09-describednsgtminstanceaddresspools">DescribeDnsGtmInstanceAddressPools</a> operation.
        /// &lt;props=&quot;intl&quot;&gt;You can obtain the ID by calling the <a href="https://www.alibabacloud.com/help/zh/dns/api-alidns-2015-01-09-describednsgtminstanceaddresspools?spm=a2c63.p38356.help-menu-search-29697.d_0">DescribeDnsGtmInstanceAddressPools</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>po**</para>
        /// </summary>
        [NameInMap("AddrPoolId")]
        [Validation(Required=false)]
        public string AddrPoolId { get; set; }

        /// <summary>
        /// <para>The number of consecutive health checks.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("EvaluationCount")]
        [Validation(Required=false)]
        public int? EvaluationCount { get; set; }

        /// <summary>
        /// <para>The health check interval. Unit: seconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("Interval")]
        [Validation(Required=false)]
        public int? Interval { get; set; }

        /// <summary>
        /// <para>The list of monitoring city nodes.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("IspCityNode")]
        [Validation(Required=false)]
        public List<AddDnsGtmMonitorRequestIspCityNode> IspCityNode { get; set; }
        public class AddDnsGtmMonitorRequestIspCityNode : TeaModel {
            /// <summary>
            /// <para>The city code of the monitoring node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
            /// </summary>
            [NameInMap("CityCode")]
            [Validation(Required=false)]
            public string CityCode { get; set; }

            /// <summary>
            /// <para>The ISP code of the monitoring node.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123</para>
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
        /// <para>The extension information, including the parameters required for health checks of different protocols:</para>
        /// <list type="bullet">
        /// <item><description><para>HTTP(S):</para>
        /// <list type="bullet">
        /// <item><description>port: the Health Check Port.</description></item>
        /// <item><description>host: the host Settings.</description></item>
        /// <item><description>path: the URL path.</description></item>
        /// <item><description>code: If the return code is greater than a certain value, the health check is considered failed.</description></item>
        /// <item><description>failureRate: the failure rate.</description></item>
        /// <item><description>sni: specifies whether to enable Server Name Indication (SNI). This parameter is valid only when the protocol is HTTPS. Valid values:<list type="bullet">
        /// <item><description>true: enabled.</description></item>
        /// <item><description>false: disabled.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>nodeType: the type of the health check monitoring node when the IPAM pool type is DOMAIN. Valid values:<list type="bullet">
        /// <item><description>IPV4</description></item>
        /// <item><description>IPV6</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>PING:</para>
        /// <list type="bullet">
        /// <item><description>failureRate: the failure rate.</description></item>
        /// <item><description>packetNum: the number of ping packets.</description></item>
        /// <item><description>packetLossRate: the ping packet loss rate.</description></item>
        /// <item><description>nodeType: the type of the health check monitoring node when the IPAM pool type is DOMAIN. Valid values:<list type="bullet">
        /// <item><description>IPV4</description></item>
        /// <item><description>IPV6</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>TCP:</para>
        /// <list type="bullet">
        /// <item><description>port: the Health Check Port.</description></item>
        /// <item><description>failureRate: the failure rate.</description></item>
        /// <item><description>nodeType: the type of the health check monitoring node when the IPAM pool type is DOMAIN. Valid values:<list type="bullet">
        /// <item><description>IPV4</description></item>
        /// <item><description>IPV6</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>This field must be specified as a JSON character string.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;failureRate&quot;:50,&quot;port&quot;:80}</para>
        /// </summary>
        [NameInMap("MonitorExtendInfo")]
        [Validation(Required=false)]
        public string MonitorExtendInfo { get; set; }

        /// <summary>
        /// <para>The protocol used for the health check. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>HTTP</description></item>
        /// <item><description>HTTPS</description></item>
        /// <item><description>PING</description></item>
        /// <item><description>TCP</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TCP</para>
        /// </summary>
        [NameInMap("ProtocolType")]
        [Validation(Required=false)]
        public string ProtocolType { get; set; }

        /// <summary>
        /// <para>The timeout period. Unit: milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3000</para>
        /// </summary>
        [NameInMap("Timeout")]
        [Validation(Required=false)]
        public int? Timeout { get; set; }

    }

}
