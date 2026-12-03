// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class CreateNetworkRulesRequest : TeaModel {
        /// <summary>
        /// <para>The IP forwarding mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>v6tov4</b>: forwards requests from IPv6 clients to IPv4 origin servers.</description></item>
        /// <item><description><b>fnat</b>: forwards requests to origin servers that use the same IP version as the clients. Specifically, requests from IPv4 clients are forwarded to IPv4 origin servers, and requests from IPv6 clients are forwarded to IPv6 origin servers.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>fnat</para>
        /// </summary>
        [NameInMap("IpMode")]
        [Validation(Required=false)]
        public string IpMode { get; set; }

        /// <summary>
        /// <para>The details of the port forwarding rules, expressed as a string in JSON format. The structure is as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>InstanceId</b>: String type, required. The Anti-DDoS Pro or Anti-DDoS Premium instance ID.</description></item>
        /// <item><description><b>Protocol</b>: String type, required. The forwarding protocol type. Valid values: <b>tcp</b> and <b>udp</b>.</description></item>
        /// <item><description><b>FrontendPort</b>: Integer type, required. The redirection port.</description></item>
        /// <item><description><b>BackendPort</b>: Integer type, required. The origin server port.</description></item>
        /// <item><description><b>RealServers</b>: JSON array type, required. The IP addresses of the origin server. A maximum of 20 IP addresses are supported.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;InstanceId&quot;:&quot;ddoscoo-cn-mp91j1ao****&quot;,&quot;Protocol&quot;:&quot;tcp&quot;,&quot;FrontendPort&quot;:8080,&quot;BackendPort&quot;:8080,&quot;RealServers&quot;:[&quot;1.1.1.1&quot;,&quot;2.2.2.2&quot;]}]</para>
        /// </summary>
        [NameInMap("NetworkRules")]
        [Validation(Required=false)]
        public string NetworkRules { get; set; }

    }

}
