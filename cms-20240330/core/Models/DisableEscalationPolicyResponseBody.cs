// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DisableEscalationPolicyResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>01A2BC34-56DE-4789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>7c4f2a19b6e84d50a3f18c2790d5e6ba</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
