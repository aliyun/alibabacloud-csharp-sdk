// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DeleteGatewayRequest : TeaModel {
        /// <summary>
        /// <para>The gateway ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-0001xv7je3580031****</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The detailed reason for deleting the gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Gateway testing completed, no longer needed</para>
        /// </summary>
        [NameInMap("ReasonDetail")]
        [Validation(Required=false)]
        public string ReasonDetail { get; set; }

        /// <summary>
        /// <para>The reason for deleting the gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>REASON1: The gateway costs are too high.</description></item>
        /// <item><description>REASON2: The gateway was used for testing and is no longer needed.</description></item>
        /// <item><description>REASON3: The features or performance of the gateway do not meet business requirements.</description></item>
        /// <item><description>REASON4: You want to request new features for the gateway.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>REASON2</para>
        /// </summary>
        [NameInMap("ReasonType")]
        [Validation(Required=false)]
        public string ReasonType { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
