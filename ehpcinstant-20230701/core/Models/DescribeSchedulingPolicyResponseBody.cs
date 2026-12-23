// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class DescribeSchedulingPolicyResponseBody : TeaModel {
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
        /// <para>The creation time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-04-17 13:38:37</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The name of the scheduling policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>policy1</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>04F0F334-1335-436C-A1D7-6C044FE73368</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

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
        /// <para>The job queue timeout period, in minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TimeOut")]
        [Validation(Required=false)]
        public int? TimeOut { get; set; }

    }

}
