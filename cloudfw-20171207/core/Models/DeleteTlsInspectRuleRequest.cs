// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudfw20171207.Models
{
    public class DeleteTlsInspectRuleRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the TLS inspection policy.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tir-ed0db721f*****ab262</para>
        /// </summary>
        [NameInMap("TlsInspectRuleId")]
        [Validation(Required=false)]
        public string TlsInspectRuleId { get; set; }

    }

}
