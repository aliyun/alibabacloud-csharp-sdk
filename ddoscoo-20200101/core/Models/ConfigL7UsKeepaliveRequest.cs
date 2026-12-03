// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ddoscoo20200101.Models
{
    public class ConfigL7UsKeepaliveRequest : TeaModel {
        /// <summary>
        /// <para>The domain name of the website.</para>
        /// <remarks>
        /// <para>A traffic forwarding rule must be configured for the domain name. You can call the <a href="https://help.aliyun.com/document_detail/91724.html">DescribeDomains</a> operation to query all domain names.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para><a href="http://www.aliyun.com">www.aliyun.com</a></para>
        /// </summary>
        [NameInMap("Domain")]
        [Validation(Required=false)]
        public string Domain { get; set; }

        /// <summary>
        /// <para>The idle timeout period for the keep-alive connection between the client and Anti-DDoS Proxy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>60</para>
        /// </summary>
        [NameInMap("DownstreamKeepalive")]
        [Validation(Required=false)]
        public string DownstreamKeepalive { get; set; }

        /// <summary>
        /// <para>The back-to-origin keep-alive settings for Anti-DDoS Proxy. The settings are specified as a JSON string. The JSON struct contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: Boolean | Required | Specifies whether to enable the back-to-origin keep-alive feature.</description></item>
        /// <item><description><b>keepalive_requests</b>: Integer | Required | The number of requests that can be reused over a keep-alive connection.</description></item>
        /// <item><description><b>keepalive_timeout</b>: Integer | Required | The idle timeout period for a keep-alive connection.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;enabled&quot;: true, &quot;keepalive_requests&quot;: 1000,&quot;keepalive_timeout&quot;: 30}</para>
        /// </summary>
        [NameInMap("UpstreamKeepalive")]
        [Validation(Required=false)]
        public string UpstreamKeepalive { get; set; }

    }

}
