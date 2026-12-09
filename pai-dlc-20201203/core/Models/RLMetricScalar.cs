// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLMetricScalar : TeaModel {
        /// <summary>
        /// <para>The source event time of this scalar in UTC RFC3339 format with second precision.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-10T06:00:00Z</para>
        /// </summary>
        [NameInMap("GmtTime")]
        [Validation(Required=false)]
        public string GmtTime { get; set; }

        /// <summary>
        /// <para>The exact and case-sensitive native metric key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>actor/ppo_kl</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The highest observed step for this metric within the effective log window, where 0 is valid. Steps for sparse metrics may vary.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("Step")]
        [Validation(Required=false)]
        public long? Step { get; set; }

        /// <summary>
        /// <para>The latest observed value. Null or non-finite values are null, without falling back to earlier finite values or defaulting to 0. The status is Available for complete reads, and a null value itself does not generate a reason code. The status remains Partial when the query is restricted or the record is corrupted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.012</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public double? Value { get; set; }

    }

}
