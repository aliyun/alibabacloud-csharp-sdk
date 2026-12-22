// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class ModifyDomainRequest : TeaModel {
        /// <summary>
        /// <para>The method that WAF uses to obtain the actual IP address of the client. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b> (default): WAF reads the first value of the X-Forwarded-For (XFF) header field as the client IP address.</description></item>
        /// <item><description><b>1</b>: WAF reads the value of a custom header field that you specify as the client IP address.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>IsAccessProduct</b> is set to <b>1</b>, which indicates that a Layer 7 proxy is configured in front of WAF.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("AccessHeaderMode")]
        [Validation(Required=false)]
        public int? AccessHeaderMode { get; set; }

        /// <summary>
        /// <para>The list of custom header fields used to obtain the client IP address. Specify the fields in the <c>[&quot;header1&quot;,&quot;header2&quot;,...]</c> format.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessHeaderMode</b> is set to <b>1</b>, which indicates that WAF reads the value of a custom header field that you specify as the client IP address.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;X-Client-IP&quot;]</para>
        /// </summary>
        [NameInMap("AccessHeaders")]
        [Validation(Required=false)]
        public string AccessHeaders { get; set; }

        /// <summary>
        /// <para>The access mode of the domain name. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>waf-cloud-dns</b> (default): CNAME record mode.</para>
        /// </description></item>
        /// <item><description><para><b>waf-cloud-native</b>: transparent proxy mode.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cloud-dns</para>
        /// </summary>
        [NameInMap("AccessType")]
        [Validation(Required=false)]
        public string AccessType { get; set; }

        /// <summary>
        /// <para>The list of server and port configurations for transparent proxy mode. The value is a string that represents a JSON array. Each element in the JSON array is a struct that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>ProtocolPortConfigs</b>: JSON array | Required | The list of protocol and port configurations. Each element in the JSON array is a struct that contains the following fields:<list type="bullet">
        /// <item><description><b>Ports</b>: Array | Required | The list of ports. Specify the ports in the <c>[port1,port2,...]</c> format.</description></item>
        /// <item><description><b>Protocol</b>: String | Required | The protocol type. Valid values: <b>http</b> and <b>https</b>.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><b>CloudNativeProductName</b>: String | Required | The type of the cloud service instance. Valid values: <b>ECS</b>, <b>SLB</b>, and <b>ALB</b>.</description></item>
        /// <item><description><b>RedirectionTypeName</b>: String | Required | The type of the traffic redirection port. Valid values: <b>ECS</b> (ECS port), <b>SLB-L4</b> (Layer 4 SLB port), <b>SLB-L7</b> (Layer 7 SLB port), and <b>ALB</b> (ALB port).</description></item>
        /// <item><description><b>InstanceId</b>: String | Required | The ID of the cloud service instance.</description></item>
        /// <item><description><b>IPAddressList</b>: Array | Required | The list of public IP addresses of the cloud service instance. Specify the IP addresses in the <c>[&quot;ip1&quot;,&quot;ip2&quot;,...]</c> format.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-native</b>, which indicates that the domain name is added to WAF in transparent proxy mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;ProtocolPortConfigs&quot;:[{&quot;Ports&quot;:[80],&quot;Protocol&quot;:&quot;http&quot;}],&quot;RedirectionTypeName&quot;:&quot;ALB&quot;,&quot;InstanceId&quot;:&quot;alb-s65nua68wdedsp****&quot;,&quot;IPAddressList&quot;:[&quot;182.XX.XX.113&quot;],&quot;CloudNativeProductName&quot;:&quot;ALB&quot;}]</para>
        /// </summary>
        [NameInMap("CloudNativeInstances")]
        [Validation(Required=false)]
        public string CloudNativeInstances { get; set; }

        /// <summary>
        /// <para>The type of the WAF protection cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b> (default): physical cluster.</description></item>
        /// <item><description><b>1</b>: virtual cluster, which is a WAF exclusive cluster.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ClusterType")]
        [Validation(Required=false)]
        public int? ClusterType { get; set; }

        /// <summary>
        /// <para>The connection timeout period for the WAF exclusive cluster. Unit: seconds.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode, and <b>ClusterType</b> is set to <b>1</b>, which indicates that a WAF exclusive cluster is used.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("ConnectionTime")]
        [Validation(Required=false)]
        public int? ConnectionTime { get; set; }

        /// <summary>
        /// <para>The domain name to be managed.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/86373.html">DescribeDomainNames</a> operation to query all domain names that are added to WAF for protection.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.example.com">www.example.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The list of HTTP/2 ports. Specify the ports in the <c>[port1,port2,...]</c> format.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode, and <b>HttpsPort</b> is not empty, which indicates that the domain name uses the HTTPS protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[443]</para>
        /// </summary>
        [NameInMap("Http2Port")]
        [Validation(Required=false)]
        public string Http2Port { get; set; }

        /// <summary>
        /// <para>The list of HTTP ports. Specify the ports in the <c>[port1,port2,...]</c> format.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode. If you specify this parameter, the domain name uses the HTTP protocol. <b>HttpPort</b> and <b>HttpsPort</b> cannot be left empty at the same time.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[80]</para>
        /// </summary>
        [NameInMap("HttpPort")]
        [Validation(Required=false)]
        public string HttpPort { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable HTTP back-to-origin routing. After this feature is enabled, HTTPS requests are forwarded to the origin server over HTTP. The default back-to-origin port is 80. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b> (default): disables HTTP back-to-origin routing.</description></item>
        /// <item><description><b>1</b>: enables HTTP back-to-origin routing.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode, and <b>HttpsPort</b> is not empty, which indicates that the domain name uses the HTTPS protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("HttpToUserIp")]
        [Validation(Required=false)]
        public int? HttpToUserIp { get; set; }

        /// <summary>
        /// <para>The list of HTTPS ports. Specify the ports in the <c>[port1,port2,...]</c> format.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode. If you specify this parameter, the domain name uses the HTTPS protocol. <b>HttpPort</b> and <b>HttpsPort</b> cannot be left empty at the same time.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[443]</para>
        /// </summary>
        [NameInMap("HttpsPort")]
        [Validation(Required=false)]
        public string HttpsPort { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable forced HTTPS redirection. After this feature is enabled, HTTP requests from clients are forcibly redirected to HTTPS requests. The default redirection port is 443. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b> (default): disables forced HTTPS redirection.</description></item>
        /// <item><description><b>1</b>: enables forced HTTPS redirection.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode, and <b>HttpsPort</b> is not empty, which indicates that the domain name uses the HTTPS protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("HttpsRedirect")]
        [Validation(Required=false)]
        public int? HttpsRedirect { get; set; }

        /// <summary>
        /// <para>The ID of the WAF instance.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/140857.html">DescribeInstanceInfo</a> operation to query the ID of the current WAF instance.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>waf-cn-7pp26f1****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the IPv4/IPv6 back-to-origin protocol follow feature when the origin server addresses include both IPv4 and IPv6 addresses. After this feature is enabled, WAF forwards requests from IPv4 addresses to IPv4 origin servers and requests from IPv6 addresses to IPv6 origin servers. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b> (default): disabled.</description></item>
        /// <item><description><b>1</b>: enabled.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("IpFollowStatus")]
        [Validation(Required=false)]
        public int? IpFollowStatus { get; set; }

        /// <summary>
        /// <para>Specifies whether a Layer 7 proxy, such as Anti-DDoS Pro or CDN, is configured in front of WAF for the domain name. This indicates whether client traffic is forwarded by another Layer 7 proxy before it reaches WAF. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: no.</description></item>
        /// <item><description><b>1</b>: yes.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("IsAccessProduct")]
        [Validation(Required=false)]
        public int? IsAccessProduct { get; set; }

        /// <summary>
        /// <para>Specifies whether to keep persistent connections alive. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): keeps persistent connections alive.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: does not keep persistent connections alive.</para>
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
        /// <para>The number of requests that can be reused over a persistent connection. Valid values: 60 to 1000. Unit: requests.</para>
        /// <remarks>
        /// <para>This parameter specifies the number of requests that can be reused over a persistent connection after persistent connections are enabled.</para>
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
        /// <para>This parameter specifies the period of time after which an idle persistent connection is released.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("KeepaliveTimeout")]
        [Validation(Required=false)]
        public int? KeepaliveTimeout { get; set; }

        /// <summary>
        /// <para>The load balancing algorithm used for back-to-origin routing. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: IP hash.</description></item>
        /// <item><description><b>1</b>: Round-robin.</description></item>
        /// <item><description><b>2</b>: Least time.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("LoadBalancing")]
        [Validation(Required=false)]
        public int? LoadBalancing { get; set; }

        /// <summary>
        /// <para>The traffic marking field and value for the domain name, which are used to mark the traffic processed by WAF.</para>
        /// <para>The value of this parameter is in the <c>[{&quot;k&quot;:&quot;_key_&quot;,&quot;v&quot;:&quot;_value_&quot;}]</c> format. <c>_key_</c> specifies the custom request header field, and <c>_value_</c> specifies the value of the field.</para>
        /// <para>By specifying a custom request header field and its value, WAF automatically adds the specified custom field and value to the request header as a traffic mark when the access traffic of the domain name passes through WAF. This facilitates statistics collection by backend services.</para>
        /// <remarks>
        /// <para>If the custom header field already exists in the request, the system overwrites the value of the custom field in the request with the specified traffic mark value.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;k&quot;:&quot;ALIWAF-TAG&quot;,&quot;v&quot;:&quot;Yes&quot;}]</para>
        /// </summary>
        [NameInMap("LogHeaders")]
        [Validation(Required=false)]
        public string LogHeaders { get; set; }

        /// <summary>
        /// <para>The read connection timeout period for the WAF exclusive cluster. Unit: seconds.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode, and <b>ClusterType</b> is set to <b>1</b>, which indicates that a WAF exclusive cluster is used.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>120</para>
        /// </summary>
        [NameInMap("ReadTime")]
        [Validation(Required=false)]
        public int? ReadTime { get; set; }

        /// <summary>
        /// <para>The region where the WAF instance resides. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>cn-hangzhou</b>: the Chinese mainland.</para>
        /// </description></item>
        /// <item><description><para><b>ap-southeast-1</b>: outside the Chinese mainland.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the WAF instance belongs in Resource Management.</para>
        /// <para>If you do not specify this parameter, the default resource group is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-atstuj3rtop****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>Specifies whether to retry when WAF fails to forward requests to the origin server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>true</b> (default): retries.</para>
        /// </description></item>
        /// <item><description><para><b>false</b>: does not retry.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Retry")]
        [Validation(Required=false)]
        public bool? Retry { get; set; }

        /// <summary>
        /// <para>The custom value of the SNI extension field. If you do not specify this parameter, the value of the <b>Host</b> field in the request header is used as the value of the SNI extension field by default.</para>
        /// <para>In most cases, you do not need to customize the SNI value unless your business has special configuration requirements and you want WAF to use an SNI value that is different from the actual request host in back-to-origin requests. This parameter specifies the custom SNI value.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>SniStatus</b> is set to <b>1</b>, which indicates that back-to-origin SNI is enabled.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>waf.example.com</para>
        /// </summary>
        [NameInMap("SniHost")]
        [Validation(Required=false)]
        public string SniHost { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable back-to-origin SNI. Back-to-origin SNI means that when WAF forwards client requests to the origin server and performs a TLS handshake with the origin server, WAF specifies the host to be accessed by using the Server Name Indication (SNI) extension field and establishes an HTTPS connection to the host. If your origin server has multiple virtual hosts that correspond to different domain names, you must enable back-to-origin SNI. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disables back-to-origin SNI.</description></item>
        /// <item><description><b>1</b>: enables back-to-origin SNI.</description></item>
        /// </list>
        /// <para>By default, back-to-origin SNI is disabled for WAF instances in the Chinese mainland and enabled for WAF instances outside the Chinese mainland.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode, and <b>HttpsPort</b> is not empty, which indicates that the domain name uses the HTTPS protocol.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SniStatus")]
        [Validation(Required=false)]
        public int? SniStatus { get; set; }

        /// <summary>
        /// <para>The IP addresses of the origin server or the back-to-origin domain name for the domain name. You can specify only one of the following items:</para>
        /// <list type="bullet">
        /// <item><description>To specify the IP addresses of the origin server, use the <c>[&quot;ip1&quot;,&quot;ip2&quot;,...]</c> format. You can add up to 20 IP addresses.</description></item>
        /// <item><description>To specify the back-to-origin domain name, use the <c>[&quot;domain&quot;]</c> format. You can specify only one domain name.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;39.XX.XX.197&quot;]</para>
        /// </summary>
        [NameInMap("SourceIps")]
        [Validation(Required=false)]
        public string SourceIps { get; set; }

        /// <summary>
        /// <para>The write connection timeout period for the WAF exclusive cluster. Unit: seconds.</para>
        /// <remarks>
        /// <para>This parameter is required only when <b>AccessType</b> is set to <b>waf-cloud-dns</b>, which indicates that the domain name is added to WAF in CNAME record mode, and <b>ClusterType</b> is set to <b>1</b>, which indicates that a WAF exclusive cluster is used.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>120</para>
        /// </summary>
        [NameInMap("WriteTime")]
        [Validation(Required=false)]
        public int? WriteTime { get; set; }

    }

}
