// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class MultiClusterNetworksValue : TeaModel {
        /// <summary>
        /// <para>The name of the network partition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>network1</para>
        /// </summary>
        [NameInMap("Network")]
        [Validation(Required=false)]
        public string Network { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the east-west gateway for the cluster.</para>
        /// <list type="bullet">
        /// <item><description>true: The east-west gateway is enabled.</description></item>
        /// <item><description>false: The east-west gateway is disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("EnableGateway")]
        [Validation(Required=false)]
        public bool? EnableGateway { get; set; }

        /// <summary>
        /// <para>The custom endpoint of the east-west gateway. The value must be in the `ip:port` format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8.16x.1x.1x:15443</para>
        /// </summary>
        [NameInMap("CustomGatewayAddress")]
        [Validation(Required=false)]
        public string CustomGatewayAddress { get; set; }

        /// <summary>
        /// <para>The name of the east-west gateway that provides cross-cluster access.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asm-cross-network-ccb37ff104***</para>
        /// </summary>
        [NameInMap("GatewayName")]
        [Validation(Required=false)]
        public string GatewayName { get; set; }

    }

}
