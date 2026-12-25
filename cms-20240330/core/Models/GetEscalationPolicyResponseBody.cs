// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEscalationPolicyResponseBody : TeaModel {
        [NameInMap("escalationPolicy")]
        [Validation(Required=false)]
        public IncidentEscalationPolicyForView EscalationPolicy { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1D000-2A3B-1C4D-8E5F-0123456789AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
