// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class CreateFirewallPolicyShrinkRequest : TeaModel {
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
        /// <para>The array of firewall rules.</para>
        /// </summary>
        [NameInMap("FirewallRules")]
        [Validation(Required=false)]
        public string FirewallRulesShrink { get; set; }

        /// <summary>
        /// <para>The firewall Policy Name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>firewall1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
