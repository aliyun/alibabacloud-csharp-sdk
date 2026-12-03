// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class ModifyWebRuleRequest : TeaModel {
        /// <summary>
        /// <para>The domain name of the website service.</para>
        /// <remarks>
        /// <para>The domain name must have forwarding rules configured. You can call <a href="https://help.aliyun.com/document_detail/91724.html">DescribeDomains</a> to query all domain names that have forwarding rules configured.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com">www.aliyun.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The advanced HTTPS settings. These settings take effect only when the website protocol type supports HTTPS (<b>ProxyType</b> includes <b>https</b>). The value is a JSON struct converted to a string. The JSON struct contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Http2https</b>: Integer | Optional | Specifies whether to enable the force redirect feature for HTTPS. Valid values: <b>0</b> (disable) and <b>1</b> (enable). Default value: <b>0</b>.</para>
        /// <para>  This setting applies when your website supports both HTTP and HTTPS. After you enable this setting, all HTTP requests are forcibly redirected to HTTPS, and the default redirect port is 443.</para>
        /// </description></item>
        /// <item><description><para><b>Https2http</b>: Integer | Optional | Specifies whether to enable back-to-origin over HTTP. Valid values: <b>0</b> (disable) and <b>1</b> (enable). Default value: <b>0</b>.</para>
        /// <para>  This setting applies when your website does not support back-to-origin over HTTPS. After you enable this setting, all HTTPS requests are forwarded to the origin server over HTTP (WebSocket requests are forwarded over WebSocket), and the default back-to-origin port is 80.</para>
        /// </description></item>
        /// <item><description><para><b>Http2</b>: Integer | Optional | Specifies whether to enable HTTP/2. Valid values: <b>0</b> (disable) and <b>1</b> (enable). Default value: <b>0</b>.</para>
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
        /// <para>The IDs of the Anti-DDoS Pro or Anti-DDoS Premium instances to associate. You can associate up to 100 instances.</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public List<string> InstanceIds { get; set; }

        /// <summary>
        /// <para>The protocol information of the forwarding rules for the website service. The value is a JSON array converted to a string. Each element in the JSON array is a JSON struct that contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>ProxyType</b>: String | Required | The protocol type of the website. Valid values: <b>http</b>, <b>https</b>, <b>websocket</b>, and <b>websockets</b>.</description></item>
        /// <item><description><b>ProxyPorts</b>: Array | Required | The port numbers corresponding to the protocol.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;ProxyType&quot;:&quot;https&quot;,&quot;ProxyPorts&quot;:[443]}]</para>
        /// </summary>
        [NameInMap("ProxyTypes")]
        [Validation(Required=false)]
        public string ProxyTypes { get; set; }

        /// <summary>
        /// <para>The list of origin server addresses.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RealServers")]
        [Validation(Required=false)]
        public List<string> RealServers { get; set; }

        /// <summary>
        /// <para>The ID of the resource group to which the Anti-DDoS Pro or Anti-DDoS Premium instance belongs in Resource Management. Default value: empty, which indicates the default resource group.</para>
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
        /// <item><description><b>0</b>: IP address of the origin server.</description></item>
        /// <item><description><b>1</b>: Domain name of the origin server. This value is typically used when another proxy service, such as WAF, is deployed between the origin server and the Anti-DDoS Pro or Anti-DDoS Premium instance. It specifies the redirect address of the proxy service, such as the CNAME address of WAF.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("RsType")]
        [Validation(Required=false)]
        public int? RsType { get; set; }

    }

}
