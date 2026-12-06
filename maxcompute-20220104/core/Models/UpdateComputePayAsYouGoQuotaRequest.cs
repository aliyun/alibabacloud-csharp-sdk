// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateComputePayAsYouGoQuotaRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable job priority scheduling. Valid values: true and false.</para>
        /// </summary>
        [NameInMap("enablePriority")]
        [Validation(Required=false)]
        public bool? EnablePriority { get; set; }

        /// <summary>
        /// <para>The parameters that can be modified for pay-as-you-go.</para>
        /// </summary>
        [NameInMap("forceReservedMin")]
        [Validation(Required=false)]
        public bool? ForceReservedMin { get; set; }

        /// <summary>
        /// <para>The name of the sub-quota to be updated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_subquota</para>
        /// </summary>
        [NameInMap("nickname")]
        [Validation(Required=false)]
        public string Nickname { get; set; }

        /// <summary>
        /// <para>The scheduling policy. Valid values: Fifo (first-in, first-out) and Fair (fair scheduling).</para>
        /// 
        /// <b>Example:</b>
        /// <para>Fifo</para>
        /// </summary>
        [NameInMap("schedulerType")]
        [Validation(Required=false)]
        public string SchedulerType { get; set; }

        /// <summary>
        /// <para>The maximum number of compute units (CUs) that a single job can use.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("singleJobCULimit")]
        [Validation(Required=false)]
        public long? SingleJobCULimit { get; set; }

    }

}
