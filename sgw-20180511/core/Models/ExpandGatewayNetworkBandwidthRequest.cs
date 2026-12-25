// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class ExpandGatewayNetworkBandwidthRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-000eg44nmxbsfwbv****</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The new network bandwidth. Unit: Mbit/s. Valid values: a value that is greater than the current bandwidth up to 200.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>This parameter is required.</description></item>
        /// <item><description>The peak bandwidth is for reference only and does not indicate a service level agreement (SLA). It specifies the upper limit of the bandwidth.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("NewNetworkBandwidth")]
        [Validation(Required=false)]
        public int? NewNetworkBandwidth { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
