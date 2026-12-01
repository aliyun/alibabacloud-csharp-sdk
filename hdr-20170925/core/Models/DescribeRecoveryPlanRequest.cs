// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class DescribeRecoveryPlanRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the recovery plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rp-xxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("RecoveryPlanId")]
        [Validation(Required=false)]
        public string RecoveryPlanId { get; set; }

    }

}
