// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class SetGatewaySMBSecurityStrategyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the gateway.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-0001xv7je3580031***</para>
        /// </summary>
        [NameInMap("GatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>The security level. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ClientNegotiated: client negotiation</description></item>
        /// <item><description>EnforceSigning: enforced signing</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EnforceSigning</para>
        /// </summary>
        [NameInMap("SecurityStrategy")]
        [Validation(Required=false)]
        public string SecurityStrategy { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

        /// <summary>
        /// <para>The SMB encryption level. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ClientNegotiated: client negotiation</description></item>
        /// <item><description>EnforceEncryption: enforced encryption (AES-128-CCM)</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EnforceEncryption</para>
        /// </summary>
        [NameInMap("SmbEncryptStrategy")]
        [Validation(Required=false)]
        public string SmbEncryptStrategy { get; set; }

    }

}
