// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class UpdateSessionNetworkConfig : TeaModel {
        /// <summary>
        /// <para>Allowed outbound destinations. Entries may be IP addresses, CIDR blocks, exact domains, or domains with a left-most wildcard label such as *.example.com. Allow rules take precedence over deny rules.</para>
        /// </summary>
        [NameInMap("allowOut")]
        [Validation(Required=false)]
        public List<string> AllowOut { get; set; }

        /// <summary>
        /// <para>Denied outbound destinations. Entries accept the same IP, CIDR, and domain formats as allowOut. A matching allow rule takes precedence over a deny rule.</para>
        /// </summary>
        [NameInMap("denyOut")]
        [Validation(Required=false)]
        public List<string> DenyOut { get; set; }

        /// <summary>
        /// <para>Updates OAuth provider options and user identity for an existing managed identity. Supports m2mOptions, userFederationOptions, userToken and userId through oauth. Workload identity name and role settings cannot be updated.</para>
        /// </summary>
        [NameInMap("managedIdentity")]
        [Validation(Required=false)]
        public UpdateSessionManagedIdentityConfig ManagedIdentity { get; set; }

        /// <summary>
        /// <para>The request transform rules configured by exact target host. If omitted, existing rules are retained. An empty object clears the rules, and a non-empty object replaces them entirely. Null is not supported. transform.headers and transform.headerValueReplacements are supported.</para>
        /// </summary>
        [NameInMap("rules")]
        [Validation(Required=false)]
        public Dictionary<string, List<SessionNetworkRule>> Rules { get; set; }

    }

}
