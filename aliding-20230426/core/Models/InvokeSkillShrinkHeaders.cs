// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aliding20230426.Models
{
    public class InvokeSkillShrinkHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        [NameInMap("AccountContext")]
        [Validation(Required=false)]
        public string AccountContextShrink { get; set; }

        [NameInMap("Agent-Identity-Token")]
        [Validation(Required=false)]
        public string AgentIdentityToken { get; set; }

        [NameInMap("Agent-Proof-Token")]
        [Validation(Required=false)]
        public string AgentProofToken { get; set; }

    }

}
