// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DeleteRecoveryPlanRequest : TeaModel {
        /// <summary>
        /// <para>The recovery plan ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-xxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("RecoveryPlanId")]
        [Validation(Required=false)]
        public string RecoveryPlanId { get; set; }

    }

}
