// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class DescribeDnsProductInstanceResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether auto-renewal is enabled for the instance.</para>
        /// <list type="bullet">
        /// <item><description><para>true: Auto-renewal is enabled.</para>
        /// </description></item>
        /// <item><description><para>false: Auto-renewal is disabled.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("AutoRenewal")]
        [Validation(Required=false)]
        public bool? AutoRenewal { get; set; }

        /// <summary>
        /// <para>The number of times the domain name bound to the paid DNS instance can be changed. This parameter is applicable to users of the Custom Edition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("BindCount")]
        [Validation(Required=false)]
        public long? BindCount { get; set; }

        /// <summary>
        /// <para>The number of domain names that can be bound to the paid DNS instance. This parameter is applicable to users of the Personal Edition and Enterprise Ultimate Edition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("BindDomainCount")]
        [Validation(Required=false)]
        public long? BindDomainCount { get; set; }

        /// <summary>
        /// <para>The number of domain names that are bound to the paid DNS instance. This parameter is applicable to users of the Personal Edition and Enterprise Ultimate Edition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("BindDomainUsedCount")]
        [Validation(Required=false)]
        public long? BindDomainUsedCount { get; set; }

        /// <summary>
        /// <para>The number of times the domain name bound to the paid DNS instance has been changed. This parameter is applicable to users of the Custom Edition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("BindUsedCount")]
        [Validation(Required=false)]
        public long? BindUsedCount { get; set; }

        /// <summary>
        /// <para>The DNS protection traffic. Unit: Gbit/s.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("DDosDefendFlow")]
        [Validation(Required=false)]
        public long? DDosDefendFlow { get; set; }

        /// <summary>
        /// <para>The DNS protection queries per second (QPS). Unit: 10,000 QPS. This parameter is applicable to users of the Custom Edition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("DDosDefendQuery")]
        [Validation(Required=false)]
        public long? DDosDefendQuery { get; set; }

        /// <summary>
        /// <para>The load balancing capacity, which indicates the number of IP addresses supported for a single domain name and a single line.</para>
        /// 
        /// <b>Example:</b>
        /// <para>15</para>
        /// </summary>
        [NameInMap("DnsSLBCount")]
        [Validation(Required=false)]
        public long? DnsSLBCount { get; set; }

        /// <summary>
        /// <para>The DNS security level. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>no: None.</description></item>
        /// <item><description>basic: Basic protection against DNS attacks.</description></item>
        /// <item><description>advanced: Best-effort protection against DNS attacks.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>advanced</para>
        /// </summary>
        [NameInMap("DnsSecurity")]
        [Validation(Required=false)]
        public string DnsSecurity { get; set; }

        [NameInMap("DnsServers")]
        [Validation(Required=false)]
        public DescribeDnsProductInstanceResponseBodyDnsServers DnsServers { get; set; }
        public class DescribeDnsProductInstanceResponseBodyDnsServers : TeaModel {
            [NameInMap("DnsServer")]
            [Validation(Required=false)]
            public List<string> DnsServer { get; set; }

        }

        /// <summary>
        /// <para>The bound domain name.</para>
        /// <para>If this parameter is empty, no domain name is bound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.com</para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The instance type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>PUBLIC: authoritative hosted domain name instance</description></item>
        /// <item><description>CACHE: authoritative proxy domain name instance</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PUBLIC</para>
        /// </summary>
        [NameInMap("DomainType")]
        [Validation(Required=false)]
        public string DomainType { get; set; }

        /// <summary>
        /// <para>The time when the instance expires. The time is displayed in UTC in the YYYY-MM-DDTHH:mmZ format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2015-12-12T09:23Z</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public string EndTime { get; set; }

        /// <summary>
        /// <para>The time when the instance expires. The value is a UNIX timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1474335170000</para>
        /// </summary>
        [NameInMap("EndTimestamp")]
        [Validation(Required=false)]
        public long? EndTimestamp { get; set; }

        /// <summary>
        /// <para>Indicates whether Global Server Load Balancing (GSLB) is enabled.</para>
        /// <list type="bullet">
        /// <item><description><para>true: GSLB is enabled.</para>
        /// </description></item>
        /// <item><description><para>false: GSLB is disabled.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Gslb")]
        [Validation(Required=false)]
        public bool? Gslb { get; set; }

        /// <summary>
        /// <para>The list of ISP lines for DNS resolution requests.</para>
        /// <list type="bullet">
        /// <item><description>China Telecom</description></item>
        /// <item><description>China Mobile</description></item>
        /// <item><description>China Unicom</description></item>
        /// <item><description>China Education and Research Network (CERNET)</description></item>
        /// <item><description>China Broadnet</description></item>
        /// <item><description>Dr. Peng Telecom&amp;Media Group</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>China Telecom</para>
        /// </summary>
        [NameInMap("ISPLines")]
        [Validation(Required=false)]
        public string ISPLines { get; set; }

        /// <summary>
        /// <para>The list of ISP regional lines for DNS resolution requests.</para>
        /// <list type="bullet">
        /// <item><description>China Telecom (province)</description></item>
        /// <item><description>China Mobile (province)</description></item>
        /// <item><description>China Unicom (province)</description></item>
        /// <item><description>CERNET (province)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>China Telecom_Zhejiang</para>
        /// </summary>
        [NameInMap("ISPRegionLines")]
        [Validation(Required=false)]
        public string ISPRegionLines { get; set; }

        /// <summary>
        /// <para>The blackhole filtering status of the domain name.</para>
        /// <list type="bullet">
        /// <item><description><para>true: The domain name is under blackhole filtering.</para>
        /// </description></item>
        /// <item><description><para>false: The domain name is not under blackhole filtering.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("InBlackHole")]
        [Validation(Required=false)]
        public bool? InBlackHole { get; set; }

        /// <summary>
        /// <para>The traffic scrubbing status of the domain name.</para>
        /// <list type="bullet">
        /// <item><description>true: The domain name is under traffic scrubbing.</description></item>
        /// <item><description>false: The domain name is not under traffic scrubbing.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("InClean")]
        [Validation(Required=false)]
        public bool? InClean { get; set; }

        /// <summary>
        /// <para>The ID of the Alibaba Cloud DNS instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-8fxxx</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The monitoring frequency. Unit: minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
        /// </summary>
        [NameInMap("MonitorFrequency")]
        [Validation(Required=false)]
        public long? MonitorFrequency { get; set; }

        /// <summary>
        /// <para>The number of monitoring nodes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("MonitorNodeCount")]
        [Validation(Required=false)]
        public long? MonitorNodeCount { get; set; }

        /// <summary>
        /// <para>The number of monitoring tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("MonitorTaskCount")]
        [Validation(Required=false)]
        public long? MonitorTaskCount { get; set; }

        /// <summary>
        /// <para>The overseas DNS protection traffic. Unit: Gbit/s.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("OverseaDDosDefendFlow")]
        [Validation(Required=false)]
        public long? OverseaDDosDefendFlow { get; set; }

        /// <summary>
        /// <para>The overseas lines.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Overseas continents</para>
        /// </summary>
        [NameInMap("OverseaLine")]
        [Validation(Required=false)]
        public string OverseaLine { get; set; }

        /// <summary>
        /// <para>The billing method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Subscription</para>
        /// </summary>
        [NameInMap("PaymentType")]
        [Validation(Required=false)]
        public string PaymentType { get; set; }

        /// <summary>
        /// <para>Indicates whether regional lines are supported.</para>
        /// <list type="bullet">
        /// <item><description><para>true: Regional lines are supported.</para>
        /// </description></item>
        /// <item><description><para>false: Regional lines are not supported.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RegionLines")]
        [Validation(Required=false)]
        public bool? RegionLines { get; set; }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536E9CAD-DB30-4647-AC87-xxxxxxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of search engine lines for DNS resolution requests.</para>
        /// <list type="bullet">
        /// <item><description>Google</description></item>
        /// <item><description>Baidu</description></item>
        /// <item><description>Bing</description></item>
        /// <item><description>Youdao</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Google</para>
        /// </summary>
        [NameInMap("SearchEngineLines")]
        [Validation(Required=false)]
        public string SearchEngineLines { get; set; }

        /// <summary>
        /// <para>The purchase time. The time is displayed in UTC in the YYYY-MM-DDTHH:mmZ format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2015-12-12T09:23Z</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public string StartTime { get; set; }

        /// <summary>
        /// <para>The purchase time of the instance. The value is a timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1474335170000</para>
        /// </summary>
        [NameInMap("StartTimestamp")]
        [Validation(Required=false)]
        public long? StartTimestamp { get; set; }

        /// <summary>
        /// <para>The subdomain level.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("SubDomainLevel")]
        [Validation(Required=false)]
        public long? SubDomainLevel { get; set; }

        /// <summary>
        /// <para>The minimum time-to-live (TTL) value. Unit: seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TTLMinValue")]
        [Validation(Required=false)]
        public long? TTLMinValue { get; set; }

        /// <summary>
        /// <para>The number of URL forwarding records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("URLForwardCount")]
        [Validation(Required=false)]
        public long? URLForwardCount { get; set; }

        /// <summary>
        /// <para>The code of the Alibaba Cloud DNS edition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>version1</para>
        /// </summary>
        [NameInMap("VersionCode")]
        [Validation(Required=false)]
        public string VersionCode { get; set; }

        /// <summary>
        /// <para>The name of the Alibaba Cloud DNS edition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Enterprise Ultimate Edition</para>
        /// </summary>
        [NameInMap("VersionName")]
        [Validation(Required=false)]
        public string VersionName { get; set; }

    }

}
