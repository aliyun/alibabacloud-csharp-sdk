// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class DescribeDomainResourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>39499F01-19D9-4EA4-A0E9-C6014BA5CDBE</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of forwarding rules for website services returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

        /// <summary>
        /// <para>The configurations of the forwarding rules for website services.</para>
        /// </summary>
        [NameInMap("WebRules")]
        [Validation(Required=false)]
        public List<DescribeDomainResourceResponseBodyWebRules> WebRules { get; set; }
        public class DescribeDomainResourceResponseBodyWebRules : TeaModel {
            /// <summary>
            /// <para>The IP addresses in the blacklist for the domain name.</para>
            /// </summary>
            [NameInMap("BlackList")]
            [Validation(Required=false)]
            public List<string> BlackList { get; set; }

            /// <summary>
            /// <para>Indicates whether Frequency Control protection is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CcEnabled")]
            [Validation(Required=false)]
            public bool? CcEnabled { get; set; }

            /// <summary>
            /// <para>Indicates whether custom Frequency Control protection is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("CcRuleEnabled")]
            [Validation(Required=false)]
            public bool? CcRuleEnabled { get; set; }

            /// <summary>
            /// <para>The mode of Frequency Control protection. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>default</b>: Normal mode.</description></item>
            /// <item><description><b>gf_under_attack</b>: Emergency mode.</description></item>
            /// <item><description><b>gf_sos_verify</b>: Strict mode.</description></item>
            /// <item><description><b>gf_sos_enhance</b>: Super Strict mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("CcTemplate")]
            [Validation(Required=false)]
            public string CcTemplate { get; set; }

            /// <summary>
            /// <para>The name of the SSL certificate used by the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>49944XX.pem</para>
            /// </summary>
            [NameInMap("CertName")]
            [Validation(Required=false)]
            public string CertName { get; set; }

            /// <summary>
            /// <para>The CNAME record assigned by Anti-DDoS Pro or Anti-DDoS Premium to the domain name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0ekb69x3j9wvXXXX.aliyunddosXXXX.com</para>
            /// </summary>
            [NameInMap("Cname")]
            [Validation(Required=false)]
            public string Cname { get; set; }

            /// <summary>
            /// <para>The custom cipher suites.</para>
            /// </summary>
            [NameInMap("CustomCiphers")]
            [Validation(Required=false)]
            public List<string> CustomCiphers { get; set; }

            /// <summary>
            /// <para>The domain name of the website service.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="http://www.example.com">www.example.com</a></para>
            /// </summary>
            [NameInMap("Domain")]
            [Validation(Required=false)]
            public string Domain { get; set; }

            /// <summary>
            /// <para>Indicates whether HTTP/2 is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Http2Enable")]
            [Validation(Required=false)]
            public bool? Http2Enable { get; set; }

            /// <summary>
            /// <para>Indicates whether HTTPS force redirect is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Http2HttpsEnable")]
            [Validation(Required=false)]
            public bool? Http2HttpsEnable { get; set; }

            /// <summary>
            /// <para>Indicates whether HTTP back-to-origin is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Https2HttpEnable")]
            [Validation(Required=false)]
            public bool? Https2HttpEnable { get; set; }

            /// <summary>
            /// <para>The advanced HTTPS settings. These settings take effect only when the website protocol type supports HTTPS (the value of <b>ProxyType</b> includes <b>https</b>). The value is a JSON string that contains the following fields:</para>
            /// <list type="bullet">
            /// <item><description><b>Http2https</b>: Integer type | Indicates whether HTTPS force redirect is enabled. Valid values: <b>0</b> (disabled) and <b>1</b> (enabled).</description></item>
            /// <item><description><b>Https2http</b>: Integer type | Indicates whether HTTP back-to-origin is enabled. Valid values: <b>0</b> (disabled) and <b>1</b> (enabled).</description></item>
            /// <item><description><b>Http2</b>: Integer type | Indicates whether HTTP/2 is enabled. Valid values: <b>0</b> (disabled) and <b>1</b> (enabled).</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Https2http&quot;:0,&quot;Http2&quot;:0,&quot;Http2https&quot;:0}</para>
            /// </summary>
            [NameInMap("HttpsExt")]
            [Validation(Required=false)]
            public string HttpsExt { get; set; }

            /// <summary>
            /// <para>The IDs of the Anti-DDoS Pro or Anti-DDoS Premium instances associated with the domain name.</para>
            /// </summary>
            [NameInMap("InstanceIds")]
            [Validation(Required=false)]
            public List<string> InstanceIds { get; set; }

            /// <summary>
            /// <para>Indicates whether Online Certificate Status Protocol (OCSP) is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("OcspEnabled")]
            [Validation(Required=false)]
            public bool? OcspEnabled { get; set; }

            /// <summary>
            /// <para>The type of the back-to-origin load balancing algorithm. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>ip_hash</b>: IP hash algorithm. This algorithm maps requests based on the source IP addresses and directs all requests from the same IP address to the same origin server.</description></item>
            /// <item><description><b>rr</b>: Round-robin algorithm. This algorithm is used to allocate requests to different origin servers in turn.</description></item>
            /// <item><description><b>least_time</b>: Least-time algorithm. This algorithm uses intelligent DNS resolution capability to ensure the shortest latency for service traffic across the entire link from the protection node to the origin server when you forward the traffic back.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>ip_hash</para>
            /// </summary>
            [NameInMap("PolicyMode")]
            [Validation(Required=false)]
            public string PolicyMode { get; set; }

            /// <summary>
            /// <para>Indicates whether Anti-DDoS Pro or Anti-DDoS Premium forwards traffic for the website service. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Traffic is forwarded.</description></item>
            /// <item><description><b>false</b>: Traffic forwarding is stopped.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("ProxyEnabled")]
            [Validation(Required=false)]
            public bool? ProxyEnabled { get; set; }

            /// <summary>
            /// <para>The protocol and port configurations of the website.</para>
            /// </summary>
            [NameInMap("ProxyTypes")]
            [Validation(Required=false)]
            public List<DescribeDomainResourceResponseBodyWebRulesProxyTypes> ProxyTypes { get; set; }
            public class DescribeDomainResourceResponseBodyWebRulesProxyTypes : TeaModel {
                /// <summary>
                /// <para>The ports used by the website to provide external services.</para>
                /// </summary>
                [NameInMap("ProxyPorts")]
                [Validation(Required=false)]
                public List<string> ProxyPorts { get; set; }

                /// <summary>
                /// <para>The protocol type used by the website to provide external services. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>http</b>: HTTP.</description></item>
                /// <item><description><b>https</b>: HTTPS.</description></item>
                /// <item><description><b>websocket</b>: WebSocket.</description></item>
                /// <item><description><b>websockets</b>: WebSockets.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>http</para>
                /// </summary>
                [NameInMap("ProxyType")]
                [Validation(Required=false)]
                public string ProxyType { get; set; }

            }

            /// <summary>
            /// <para>The reason why the domain name is penalized for violations. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: The domain name does not have an ICP filing.</description></item>
            /// <item><description><b>2</b>: The business operated by the domain name does not meet regulatory requirements.</description></item>
            /// </list>
            /// <para>If both reasons <b>1</b> and <b>2</b> apply, this parameter returns <b>2</b>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PunishReason")]
            [Validation(Required=false)]
            public int? PunishReason { get; set; }

            /// <summary>
            /// <para>Indicates whether the domain name is penalized for violations. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: The domain name is penalized. You can check the <b>PunishReason</b> parameter for the specific reason.</description></item>
            /// <item><description><b>false</b>: The domain name is not penalized.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("PunishStatus")]
            [Validation(Required=false)]
            public bool? PunishStatus { get; set; }

            /// <summary>
            /// <para>The addresses of the origin servers.</para>
            /// </summary>
            [NameInMap("RealServers")]
            [Validation(Required=false)]
            public List<string> RealServers { get; set; }

            /// <summary>
            /// <para>The address type of the origin server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: IP address.</description></item>
            /// <item><description><b>1</b>: domain name.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RsType")]
            [Validation(Required=false)]
            public int? RsType { get; set; }

            /// <summary>
            /// <para>Indicates whether TLS 1.3 is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: enabled.</description></item>
            /// <item><description><b>false</b>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Ssl13Enabled")]
            [Validation(Required=false)]
            public bool? Ssl13Enabled { get; set; }

            /// <summary>
            /// <para>The type of the cipher suite. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>default</b>: custom cipher suite.</description></item>
            /// <item><description><b>all</b>: all cipher suites.</description></item>
            /// <item><description><b>strong</b>: strong cipher suite.</description></item>
            /// <item><description><b>improved</b>: enhanced cipher suite.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("SslCiphers")]
            [Validation(Required=false)]
            public string SslCiphers { get; set; }

            /// <summary>
            /// <para>The TLS version. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>tls1.0</b>: TLS 1.0 and later.</description></item>
            /// <item><description><b>tls1.1</b>: TLS 1.1 and later.</description></item>
            /// <item><description><b>tls1.2</b>: TLS 1.2 and later.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>tls1.0</para>
            /// </summary>
            [NameInMap("SslProtocols")]
            [Validation(Required=false)]
            public string SslProtocols { get; set; }

            /// <summary>
            /// <para>The IP addresses in the whitelist for the domain name.</para>
            /// </summary>
            [NameInMap("WhiteList")]
            [Validation(Required=false)]
            public List<string> WhiteList { get; set; }

        }

    }

}
