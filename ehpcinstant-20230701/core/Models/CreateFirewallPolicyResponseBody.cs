// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class CreateFirewallPolicyResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the firewall policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fw-xxx</para>
        /// </summary>
        [NameInMap("FirewallPolicyId")]
        [Validation(Required=false)]
        public string FirewallPolicyId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>04F0F334-1335-436C-A1D7-6C044FE7****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
