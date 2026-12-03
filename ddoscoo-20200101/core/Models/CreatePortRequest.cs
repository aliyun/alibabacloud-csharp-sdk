// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class CreatePortRequest : TeaModel {
        /// <summary>
        /// <para>The origin server port. Valid values: <b>0</b> to <b>65535</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55</para>
        /// </summary>
        [NameInMap("BackendPort")]
        [Validation(Required=false)]
        public string BackendPort { get; set; }

        /// <summary>
        /// <para>The redirection port. Valid values: <b>0</b> to <b>65535</b>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55</para>
        /// </summary>
        [NameInMap("FrontendPort")]
        [Validation(Required=false)]
        public string FrontendPort { get; set; }

        /// <summary>
        /// <para>The forwarding protocol type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>tcp</b>: TCP</description></item>
        /// <item><description><b>udp</b>: UDP</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tcp</para>
        /// </summary>
        [NameInMap("FrontendProtocol")]
        [Validation(Required=false)]
        public string FrontendProtocol { get; set; }

        /// <summary>
        /// <para>The ID of the Anti-DDoS Pro or Anti-DDoS Premium instance to which the port forwarding rule belongs.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/157459.html">DescribeInstanceIds</a> operation to query the IDs of all Anti-DDoS Pro or Anti-DDoS Premium instances.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ddoscoo-cn-st21zbyq****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The IP forwarding mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>v6tov4</b>: The IP versions of the origin server and the client are the same. IPv4 client requests are forwarded to an IPv4 origin server, and IPv6 client requests are forwarded to an IPv6 origin server.</description></item>
        /// <item><description><b>fnat</b>: IPv6 client requests are forwarded to an IPv4 origin server.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>fnat</para>
        /// </summary>
        [NameInMap("IpMode")]
        [Validation(Required=false)]
        public string IpMode { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable traffic redirection. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disabled</description></item>
        /// <item><description><b>1</b>: enabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("ProxyEnable")]
        [Validation(Required=false)]
        public long? ProxyEnable { get; set; }

        /// <summary>
        /// <para>The list of origin IP addresses.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RealServers")]
        [Validation(Required=false)]
        public List<string> RealServers { get; set; }

    }

}
