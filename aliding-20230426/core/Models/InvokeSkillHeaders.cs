// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aliding20230426.Models
{
    public class InvokeSkillHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        [NameInMap("AccountContext")]
        [Validation(Required=false)]
        public InvokeSkillHeadersAccountContext AccountContext { get; set; }
        public class InvokeSkillHeadersAccountContext : TeaModel {
            /// <summary>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>012345</para>
            /// </summary>
            [NameInMap("accountId")]
            [Validation(Required=false)]
            public string AccountId { get; set; }

            [NameInMap("alidingSsoTicket")]
            [Validation(Required=false)]
            public string AlidingSsoTicket { get; set; }

            [NameInMap("ssoTicket")]
            [Validation(Required=false)]
            public string SsoTicket { get; set; }

        }

        [NameInMap("Agent-Identity-Token")]
        [Validation(Required=false)]
        public string AgentIdentityToken { get; set; }

        [NameInMap("Agent-Proof-Token")]
        [Validation(Required=false)]
        public string AgentProofToken { get; set; }

    }

}
