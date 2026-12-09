// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class DescribeFirewallPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the firewall policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fw-xxx</para>
        /// </summary>
        [NameInMap("FirewallPolicyId")]
        [Validation(Required=false)]
        public string FirewallPolicyId { get; set; }

    }

}
