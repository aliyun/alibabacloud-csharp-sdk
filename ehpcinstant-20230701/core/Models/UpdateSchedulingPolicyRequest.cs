// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class UpdateSchedulingPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The inventory allocation policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sequential</para>
        /// </summary>
        [NameInMap("AllocationPolicy")]
        [Validation(Required=false)]
        public string AllocationPolicy { get; set; }

        /// <summary>
        /// <para>The ID of the scheduling policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>policy-xxxx</para>
        /// </summary>
        [NameInMap("SchedulingPolicyId")]
        [Validation(Required=false)]
        public string SchedulingPolicyId { get; set; }

        /// <summary>
        /// <para>The timeout period for job queuing, in minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TimeOut")]
        [Validation(Required=false)]
        public int? TimeOut { get; set; }

    }

}
