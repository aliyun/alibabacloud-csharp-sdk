// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class UpdateFirewallPolicyShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The description of the firewall policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>firewall1</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The firewall policy ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fw-xxx</para>
        /// </summary>
        [NameInMap("FirewallPolicyId")]
        [Validation(Required=false)]
        public string FirewallPolicyId { get; set; }

        /// <summary>
        /// <para>The array of firewall policy rules.</para>
        /// </summary>
        [NameInMap("FirewallRules")]
        [Validation(Required=false)]
        public string FirewallRulesShrink { get; set; }

        /// <summary>
        /// <para>The firewall policy name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>firewall1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
