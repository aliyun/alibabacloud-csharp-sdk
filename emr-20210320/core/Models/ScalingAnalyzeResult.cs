// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ScalingAnalyzeResult : TeaModel {
        /// <summary>
        /// <para>The actual resource utilization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.12</para>
        /// </summary>
        [NameInMap("ActualUsage")]
        [Validation(Required=false)]
        public float? ActualUsage { get; set; }

        /// <summary>
        /// <para>The ideal resource usage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.12</para>
        /// </summary>
        [NameInMap("IdealUsage")]
        [Validation(Required=false)]
        public float? IdealUsage { get; set; }

        /// <summary>
        /// <para>The number of released cores for fixed resources (non-master).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ReleaseCores")]
        [Validation(Required=false)]
        public int? ReleaseCores { get; set; }

        /// <summary>
        /// <para>The number of reserved cores for fixed resources (non-master).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ReservedCores")]
        [Validation(Required=false)]
        public int? ReservedCores { get; set; }

    }

}
