// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class DoubleMetric : TeaModel {
        /// <summary>
        /// <para>The unit of the metric.</para>
        /// 
        /// <b>Example:</b>
        /// <para>%</para>
        /// </summary>
        [NameInMap("Unit")]
        [Validation(Required=false)]
        public string Unit { get; set; }

        /// <summary>
        /// <para>The value of the metric.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12.5</para>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public double? Value { get; set; }

    }

}
