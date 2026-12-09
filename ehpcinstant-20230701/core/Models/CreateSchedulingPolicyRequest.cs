// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class CreateSchedulingPolicyRequest : TeaModel {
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
        /// <para>The scheduling policy name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>policy1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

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
