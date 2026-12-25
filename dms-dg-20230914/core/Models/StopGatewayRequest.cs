// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_dg20230914.Models
{
    public class StopGatewayRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dg-nmz841r7b681****</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The ID of the gateway node instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dg-node-hvsGB7qVCaaW****-v-0</para>
        /// </summary>
        [NameInMap("GatewayInstanceId")]
        [Validation(Required=false)]
        public string GatewayInstanceId { get; set; }

    }

}
