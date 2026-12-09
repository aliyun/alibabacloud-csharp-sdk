// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class UpdateFirewallPolicyRequest : TeaModel {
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
        public List<UpdateFirewallPolicyRequestFirewallRules> FirewallRules { get; set; }
        public class UpdateFirewallPolicyRequestFirewallRules : TeaModel {
            /// <summary>
            /// <para>The description of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Rule1</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The network or transport layer protocol.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TCP</para>
            /// </summary>
            [NameInMap("IpProtocol")]
            [Validation(Required=false)]
            public string IpProtocol { get; set; }

            /// <summary>
            /// <para>The port range.</para>
            /// 
            /// <b>Example:</b>
            /// <para>22/22</para>
            /// </summary>
            [NameInMap("PortRange")]
            [Validation(Required=false)]
            public string PortRange { get; set; }

            /// <summary>
            /// <para>The source CIDR block.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.0.0.0/8</para>
            /// </summary>
            [NameInMap("SourceCidrIp")]
            [Validation(Required=false)]
            public string SourceCidrIp { get; set; }

        }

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
