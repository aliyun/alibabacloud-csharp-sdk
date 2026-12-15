// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class CreateTlsInspectRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0DC783F1-B3A7-578D-8A63-*****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the TLS inspection policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tir-ed0db721f9*****ab262</para>
        /// </summary>
        [NameInMap("TlsInspectRuleId")]
        [Validation(Required=false)]
        public string TlsInspectRuleId { get; set; }

    }

}
