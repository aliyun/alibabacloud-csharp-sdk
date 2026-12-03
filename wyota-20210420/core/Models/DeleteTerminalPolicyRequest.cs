// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class DeleteTerminalPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the endpoint policy to delete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tp-********************</para>
        /// </summary>
        [NameInMap("TerminalPolicyId")]
        [Validation(Required=false)]
        public string TerminalPolicyId { get; set; }

    }

}
