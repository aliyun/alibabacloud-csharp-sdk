// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class CreateWebRuleRequest : TeaModel {
        /// <summary>
        /// <para>The protection ID to be associated. This parameter applies to scenarios where other cloud services, such as Object Storage Service (OSS), are integrated with Anti-DDoS Pro and Anti-DDoS Premium.</para>
        /// <remarks>
        /// <para>This parameter is in internal testing. Do not use it for now.</para>
        /// </remarks>
        /// <para>Example: If your OSS service is integrated with Anti-DDoS Pro and Anti-DDoS Premium, Anti-DDoS Pro and Anti-DDoS Premium allocates an IP resource pool to the OSS production account. Each IP resource corresponds to a unique protection ID. A protection ID is a CNAME address that is parsed to the corresponding IP Address of Anti-DDoS Proxy instance by default. Protection IDs, which are CNAME addresses, can be parsed to reuse the same IP address for flexible scheduling.</para>
        /// <remarks>
        /// <para>You cannot specify both <b>InstanceIds</b> and <b>DefenseId</b> at the same time.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>testid</para>
        /// </summary>
        [NameInMap("DefenseId")]
        [Validation(Required=false)]
        public string DefenseId { get; set; }

        /// <summary>
        /// <para>The domain name of the website that you want to add to Anti-DDoS Pro and Anti-DDoS Premium for protection.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example.aliyundoc.com</para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The advanced HTTPS settings. These settings take effect only when the website protocol type supports HTTPS, which means <b>ProxyType</b> includes <b>https</b>. The value is a string that represents a JSON struct. The JSON struct contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Http2https</b>: Integer | Optional | Specifies whether to enable the forcible redirect feature for HTTPS. Valid values: <b>0</b> (disabled) and <b>1</b> (enabled). Default value: <b>0</b>.</para>
        /// <para>  This setting applies when your website supports both HTTP and HTTPS. After you enable this setting, all HTTP requests are forcibly redirected to HTTPS requests, and the default redirect port is 443.</para>
        /// </description></item>
        /// <item><description><para><b>Https2http</b>: Integer | Optional | Specifies whether to enable the HTTP back-to-origin feature. Valid values: <b>0</b> (disabled) and <b>1</b> (enabled). Default value: <b>0</b>.</para>
        /// <para>  This setting applies when your website does not support HTTPS back-to-origin. After you enable this setting, all HTTPS requests are forwarded to the origin server over HTTP (WebSocket requests are forwarded over WebSocket), and the default back-to-origin port is 80.</para>
        /// </description></item>
        /// <item><description><para><b>Http2</b>: Integer | Optional | Specifies whether to enable HTTP/2. Valid values: <b>0</b> (disabled) and <b>1</b> (enabled). Default value: <b>0</b>.</para>
        /// <para>  After you enable this setting, the protocol version is HTTP/2.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Http2&quot;:1,&quot;Http2https&quot;:1,&quot;Https2http&quot;:1}</para>
        /// </summary>
        [NameInMap("HttpsExt")]
        [Validation(Required=false)]
        public string HttpsExt { get; set; }

        /// <summary>
        /// <para>The IDs of the Anti-DDoS Pro or Anti-DDoS Premium instances to be associated.</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public List<string> InstanceIds { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the Anti-DDoS Pro or Anti-DDoS Premium instance belongs in Resource Management. Default value: null, which indicates the default resource group.</para>
        /// <para>For more information about resource groups, see <a href="https://help.aliyun.com/document_detail/94485.html">Create a resource group</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rg-acfm2pz25js****</para>
        /// </summary>
        [NameInMap("ResourceGroupId")]
        [Validation(Required=false)]
        public string ResourceGroupId { get; set; }

        /// <summary>
        /// <para>The address type of the origin server. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: the IP address of the origin server.</description></item>
        /// <item><description><b>1</b>: the domain name of the origin server. This value is typically used when other proxy services, such as WAF, are deployed between the origin server and Anti-DDoS Pro or Anti-DDoS Premium. It specifically refers to the redirect address of the proxy service, such as the CNAME address of WAF.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RsType")]
        [Validation(Required=false)]
        public int? RsType { get; set; }

        /// <summary>
        /// <para>The detailed configuration of the forwarding rule for website services. The value is a string that represents a JSON array. Each element in the JSON array is a JSON struct that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><para><b>ProxyRules</b>: JSON array | Required | The information about the origin server, including the port number and server address. Each element in the array is a JSON struct that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>ProxyPort</b>: Integer | Required | The port number corresponding to the protocol.</description></item>
        /// <item><description><b>RealServers</b>: String array | Required | The server addresses.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para><b>ProxyType</b>: String | Required | The protocol type of the website. Valid values: <b>http</b>, <b>https</b>, <b>websocket</b>, and <b>websockets</b>.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;ProxyRules&quot;:[{&quot;ProxyPort&quot;:443,&quot;RealServers&quot;:[&quot;192.1.XX.XX&quot;]}],&quot;ProxyType&quot;:&quot;https&quot;}]</para>
        /// </summary>
        [NameInMap("Rules")]
        [Validation(Required=false)]
        public string Rules { get; set; }

    }

}
