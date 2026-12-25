// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DeployGatewayRequest : TeaModel {
        /// <summary>
        /// <para>The gateway class. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Basic</description></item>
        /// <item><description>Standard</description></item>
        /// <item><description>Enhanced</description></item>
        /// <item><description>Advanced</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Basic</para>
        /// </summary>
        [NameInMap("GatewayClass")]
        [Validation(Required=false)]
        public string GatewayClass { get; set; }

        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-0001xv7je3580031y***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
