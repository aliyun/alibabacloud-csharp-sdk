// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeDomainResponseBody : TeaModel {
        /// <summary>
        /// <para>The configuration information of the domain name.</para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public DescribeDomainResponseBodyDomain Domain { get; set; }
        public class DescribeDomainResponseBodyDomain : TeaModel {
            /// <summary>
            /// <para>The method that WAF uses to obtain the actual IP address of the client. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: WAF reads the first value of the X-Forwarded-For (XFF) field in the request header as the client IP address.</description></item>
            /// <item><description><b>1</b>: WAF reads the value of a custom field that you specified in the request header as the client IP address.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when <b>IsAccessProduct</b> is set to <b>1</b> (which indicates that another Layer 7 proxy service is configured in front of WAF).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AccessHeaderMode")]
            [Validation(Required=false)]
            public int? AccessHeaderMode { get; set; }

            /// <summary>
            /// <para>The list of custom fields used to obtain the client IP address.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessHeaderMode</b> is set to <b>1</b> (which indicates that WAF reads the value of a custom field that you specified in the request header as the client IP address).</para>
            /// </remarks>
            /// </summary>
            [NameInMap("AccessHeaders")]
            [Validation(Required=false)]
            public List<string> AccessHeaders { get; set; }

            /// <summary>
            /// <para>The Website Config method. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>waf-cloud-dns</b>: CNAME record.</description></item>
            /// <item><description><b>waf-cloud-native</b>: transparent proxy mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>waf-cloud-dns</para>
            /// </summary>
            [NameInMap("AccessType")]
            [Validation(Required=false)]
            public string AccessType { get; set; }

            /// <summary>
            /// <para>The list of configurations for transparent proxy mode.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-native</b> (which indicates that the domain name is added to WAF in transparent proxy mode).</para>
            /// </remarks>
            /// </summary>
            [NameInMap("CloudNativeInstances")]
            [Validation(Required=false)]
            public List<DescribeDomainResponseBodyDomainCloudNativeInstances> CloudNativeInstances { get; set; }
            public class DescribeDomainResponseBodyDomainCloudNativeInstances : TeaModel {
                /// <summary>
                /// <para>The type of the cloud service instance. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>SLB</b>: Classic Load Balancing (CLB) instance.</description></item>
                /// <item><description><b>ECS</b>: cloud server ECS instance.</description></item>
                /// <item><description><b>ALB</b>: Application Load Balancing (ALB) instance.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ALB</para>
                /// </summary>
                [NameInMap("CloudNativeProductName")]
                [Validation(Required=false)]
                public string CloudNativeProductName { get; set; }

                /// <summary>
                /// <para>The list of public IP addresses of the cloud service instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;39.XX.XX.197&quot;]</para>
                /// </summary>
                [NameInMap("IPAddressList")]
                [Validation(Required=false)]
                public List<string> IPAddressList { get; set; }

                /// <summary>
                /// <para>The ID of the cloud service instance.</para>
                /// 
                /// <b>Example:</b>
                /// <para>alb-s65nua68wdedsp****</para>
                /// </summary>
                [NameInMap("InstanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

                /// <summary>
                /// <para>The list of protocol and port configurations.</para>
                /// </summary>
                [NameInMap("ProtocolPortConfigs")]
                [Validation(Required=false)]
                public List<DescribeDomainResponseBodyDomainCloudNativeInstancesProtocolPortConfigs> ProtocolPortConfigs { get; set; }
                public class DescribeDomainResponseBodyDomainCloudNativeInstancesProtocolPortConfigs : TeaModel {
                    /// <summary>
                    /// <para>The list of ports.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[80]</para>
                    /// </summary>
                    [NameInMap("Ports")]
                    [Validation(Required=false)]
                    public List<int?> Ports { get; set; }

                    /// <summary>
                    /// <para>The protocol type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>http</b>: HTTP.</description></item>
                    /// <item><description><b>https</b>: HTTPS.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>http</para>
                    /// </summary>
                    [NameInMap("Protocol")]
                    [Validation(Required=false)]
                    public string Protocol { get; set; }

                }

                /// <summary>
                /// <para>The type of the traffic redirection port. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>SLB-L4</b>: traffic is redirected from a Layer 4 listening port of a Classic Load Balancing (CLB) instance to WAF for protection.</description></item>
                /// <item><description><b>SLB-L7</b>: traffic is redirected from a Layer 7 listening port of a CLB instance to WAF for protection.</description></item>
                /// <item><description><b>ECS</b>: traffic is redirected from a listening port of a cloud server ECS instance to WAF for protection.</description></item>
                /// <item><description><b>ALB</b>: traffic is redirected from an HTTP or HTTPS listening port of an Application Load Balancing (ALB) instance to WAF for protection.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ALB</para>
                /// </summary>
                [NameInMap("RedirectionTypeName")]
                [Validation(Required=false)]
                public string RedirectionTypeName { get; set; }

            }

            /// <summary>
            /// <para>The type of the cluster that corresponds to the WAF instance. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: physical cluster.</description></item>
            /// <item><description><b>1</b>: virtual cluster, which is a WAF exclusive cluster.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("ClusterType")]
            [Validation(Required=false)]
            public int? ClusterType { get; set; }

            /// <summary>
            /// <para>The CNAME address assigned by WAF to the domain name.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>kdmqyi3ck7xogegxpiyfpb0fj21mgkxn.****.com</para>
            /// </summary>
            [NameInMap("Cname")]
            [Validation(Required=false)]
            public string Cname { get; set; }

            /// <summary>
            /// <para>The connection timeout period of the WAF cluster. Unit: seconds.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("ConnectionTime")]
            [Validation(Required=false)]
            public int? ConnectionTime { get; set; }

            /// <summary>
            /// <para>The list of HTTP/2 ports.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record) and <b>HttpsPort</b> is not empty (which indicates that the domain name uses the HTTPS protocol).</para>
            /// </remarks>
            /// </summary>
            [NameInMap("Http2Port")]
            [Validation(Required=false)]
            public List<int?> Http2Port { get; set; }

            /// <summary>
            /// <para>The list of HTTP ports.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// </summary>
            [NameInMap("HttpPort")]
            [Validation(Required=false)]
            public List<int?> HttpPort { get; set; }

            /// <summary>
            /// <para>Specifies whether the HTTP back-to-origin feature is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled.</description></item>
            /// <item><description><b>1</b>: enabled.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record) and <b>HttpsPort</b> is not empty (which indicates that the domain name uses the HTTPS protocol).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("HttpToUserIp")]
            [Validation(Required=false)]
            public int? HttpToUserIp { get; set; }

            /// <summary>
            /// <para>The list of HTTPS ports.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// </summary>
            [NameInMap("HttpsPort")]
            [Validation(Required=false)]
            public List<int?> HttpsPort { get; set; }

            /// <summary>
            /// <para>Specifies whether HTTPS force redirect is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled.</description></item>
            /// <item><description><b>1</b>: enabled.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record) and <b>HttpsPort</b> is not empty (which indicates that the domain name uses the HTTPS protocol).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("HttpsRedirect")]
            [Validation(Required=false)]
            public int? HttpsRedirect { get; set; }

            /// <summary>
            /// <para>Specifies whether protocol follow for IPv4 back-to-origin and origin fetch over IPv6 is enabled. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled.</description></item>
            /// <item><description><b>1</b>: enabled.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IpFollowStatus")]
            [Validation(Required=false)]
            public int? IpFollowStatus { get; set; }

            /// <summary>
            /// <para>Specifies whether another Layer 7 proxy, such as Anti-DDoS Pro or CDN, is configured in front of WAF for the domain name. This indicates whether client access traffic is forwarded by another Layer 7 proxy before it reaches WAF. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: no.</description></item>
            /// <item><description><b>1</b>: yes.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("IsAccessProduct")]
            [Validation(Required=false)]
            public int? IsAccessProduct { get; set; }

            /// <summary>
            /// <para>Specifies whether to maintain persistent connections. Valid values:</para>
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
            [NameInMap("Keepalive")]
            [Validation(Required=false)]
            public bool? Keepalive { get; set; }

            /// <summary>
            /// <para>The number of requests that reuse a persistent connection. Valid values: 60 to 1000. Unit: requests.</para>
            /// <remarks>
            /// <para>This parameter specifies the number of requests that can reuse a persistent connection after persistent connections are enabled.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1000</para>
            /// </summary>
            [NameInMap("KeepaliveRequests")]
            [Validation(Required=false)]
            public int? KeepaliveRequests { get; set; }

            /// <summary>
            /// <para>The timeout period for idle persistent connections. Valid values: 1 to 60. Default value: 15. Unit: seconds.</para>
            /// <remarks>
            /// <para>This parameter specifies the idle time after which a reused persistent connection is released.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("KeepaliveTimeout")]
            [Validation(Required=false)]
            public int? KeepaliveTimeout { get; set; }

            /// <summary>
            /// <para>The load balancing algorithm used for back-to-origin routing. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: IP hash algorithm.</description></item>
            /// <item><description><b>1</b>: round-robin algorithm.</description></item>
            /// <item><description><b>2</b>: least time algorithm.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("LoadBalancing")]
            [Validation(Required=false)]
            public int? LoadBalancing { get; set; }

            /// <summary>
            /// <para>The traffic marking field and value of the domain name, which are used to mark the traffic processed by WAF.</para>
            /// <remarks>
            /// <para>This parameter is returned only when the traffic marking feature is enabled for the domain name.</para>
            /// </remarks>
            /// </summary>
            [NameInMap("LogHeaders")]
            [Validation(Required=false)]
            public List<DescribeDomainResponseBodyDomainLogHeaders> LogHeaders { get; set; }
            public class DescribeDomainResponseBodyDomainLogHeaders : TeaModel {
                /// <summary>
                /// <para>The name of the traffic marking field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ALIWAF-TAG</para>
                /// </summary>
                [NameInMap("k")]
                [Validation(Required=false)]
                public string K { get; set; }

                /// <summary>
                /// <para>The value of the traffic marking field.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Yes</para>
                /// </summary>
                [NameInMap("v")]
                [Validation(Required=false)]
                public string V { get; set; }

            }

            /// <summary>
            /// <para>The read connection timeout period of the WAF cluster. Unit: seconds.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("ReadTime")]
            [Validation(Required=false)]
            public int? ReadTime { get; set; }

            /// <summary>
            /// <para>The ID of the resource group to which the WAF instance belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rg-acfm2mkrunv****</para>
            /// </summary>
            [NameInMap("ResourceGroupId")]
            [Validation(Required=false)]
            public string ResourceGroupId { get; set; }

            /// <summary>
            /// <para>Specifies whether to retry when WAF fails to forward requests to the origin server. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>true</b>: yes.</para>
            /// </description></item>
            /// <item><description><para><b>false</b>: no.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("Retry")]
            [Validation(Required=false)]
            public bool? Retry { get; set; }

            /// <summary>
            /// <para>The custom value of the SNI extension field. An empty value indicates that no custom SNI value is specified, and the value of the <b>Host</b> field in the request header is used as the value of the SNI extension field by default.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>SniStatus</b> is set to <b>1</b> (which indicates that back-to-origin SNI is enabled).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>waf.example.com</para>
            /// </summary>
            [NameInMap("SniHost")]
            [Validation(Required=false)]
            public string SniHost { get; set; }

            /// <summary>
            /// <para>Specifies whether back-to-origin SNI is enabled. Back-to-origin SNI indicates that when WAF forwards client requests to the origin server and performs a TLS handshake with the origin server, WAF specifies the host to be accessed by using the Server Name Indication (SNI) extension field and establishes an HTTPS connection to the host. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: disabled.</description></item>
            /// <item><description><b>1</b>: enabled.</description></item>
            /// </list>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record) and <b>HttpsPort</b> is not empty (which indicates that the domain name uses the HTTPS protocol).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("SniStatus")]
            [Validation(Required=false)]
            public int? SniStatus { get; set; }

            /// <summary>
            /// <para>The address of the origin server.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// </summary>
            [NameInMap("SourceIps")]
            [Validation(Required=false)]
            public List<string> SourceIps { get; set; }

            /// <summary>
            /// <para>The version of the current domain name configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>40</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public long? Version { get; set; }

            /// <summary>
            /// <para>The write connection timeout period of the WAF cluster. Unit: seconds.</para>
            /// <remarks>
            /// <para>This parameter is returned only when <b>AccessType</b> is set to <b>waf-cloud-dns</b> (which indicates that the domain name is added to WAF by using the CNAME record).</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>120</para>
            /// </summary>
            [NameInMap("WriteTime")]
            [Validation(Required=false)]
            public int? WriteTime { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D827FCFE-90A7-4330-9326-D33C8B4C7726</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
