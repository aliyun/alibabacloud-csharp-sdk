// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class CreateSessionNetworkConfig : TeaModel {
        /// <summary>
        /// <para>Allowed outbound destinations. Entries may be IP addresses, CIDR blocks, exact domains, or domains with a left-most wildcard label such as *.example.com. Allow rules take precedence over deny rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;api.example.com&quot;,&quot;10.0.0.0/8&quot;]</para>
        /// </summary>
        [NameInMap("allowOut")]
        [Validation(Required=false)]
        public List<string> AllowOut { get; set; }

        /// <summary>
        /// <para>Specifies whether unauthenticated public traffic is allowed on the session ingress path. This parameter can only be set during creation. If omitted, the server default is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("allowPublicTraffic")]
        [Validation(Required=false)]
        public bool? AllowPublicTraffic { get; set; }

        /// <summary>
        /// <para>Denied outbound destinations. Entries accept the same IP, CIDR, and domain formats as allowOut. A matching allow rule takes precedence over a deny rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;blocked.example.com&quot;,&quot;192.168.0.0/16&quot;]</para>
        /// </summary>
        [NameInMap("denyOut")]
        [Validation(Required=false)]
        public List<string> DenyOut { get; set; }

        /// <summary>
        /// <para>Managed identity configuration supplied at session creation, including the workload identity, signing settings, and optional OAuth configuration. This declaration is not echoed in Session responses.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workloadIdentityName&quot;:&quot;example-workload&quot;,&quot;role&quot;:{&quot;failStrategy&quot;:&quot;Block&quot;,&quot;domains&quot;:[&quot;*.aliyuncs.com&quot;]}}</para>
        /// </summary>
        [NameInMap("managedIdentity")]
        [Validation(Required=false)]
        public CreateSessionManagedIdentityConfig ManagedIdentity { get; set; }

        /// <summary>
        /// <para>The literal Host header value used when forwarding incoming requests to the sandbox. This parameter can only be set during creation. If omitted or left empty, the Host header remains unchanged. Variable placeholders are not supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>app.example.com</para>
        /// </summary>
        [NameInMap("maskRequestHost")]
        [Validation(Required=false)]
        public string MaskRequestHost { get; set; }

        /// <summary>
        /// <para>Current effective, non-sensitive OAuth options returned by Session read APIs. This field is read-only.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;m2mOptions&quot;:{&quot;example-m2m-provider&quot;:{&quot;scopes&quot;:[&quot;read&quot;]}},&quot;userFederationOptions&quot;:{}}</para>
        /// </summary>
        [NameInMap("resourceCredentialOptions")]
        [Validation(Required=false)]
        public SessionResourceCredentialOptions ResourceCredentialOptions { get; set; }

        /// <summary>
        /// <para>The request transformation rules configured for exact target hosts. It supports transform.headers and transform.headerValueReplacements.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;api.example.com&quot;:[{&quot;transform&quot;:{&quot;headers&quot;:{&quot;X-Example&quot;:&quot;example-value&quot;}}}]}</para>
        /// </summary>
        [NameInMap("rules")]
        [Validation(Required=false)]
        public Dictionary<string, List<SessionNetworkRule>> Rules { get; set; }

    }

}
