// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLMetricSeries : TeaModel {
        /// <summary>
        /// <para>The effective aggregation policy, returned even if no downsampling is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Last</para>
        /// </summary>
        [NameInMap("Aggregation")]
        [Validation(Required=false)]
        public string Aggregation { get; set; }

        /// <summary>
        /// <para>Specifies whether equal-width step bucketing is applied to meet the maximum number of points.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Downsampled")]
        [Validation(Required=false)]
        public bool? Downsampled { get; set; }

        /// <summary>
        /// <para>The exact metric key for the current query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>actor/ppo_kl</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The finite data points or aggregation buckets sorted by step in ascending order. For the same step, the latest source event is used. Returns [] instead of null when no finite points are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Step&quot;:1,&quot;GmtTime&quot;:&quot;2026-09-10T06:00:00Z&quot;,&quot;Value&quot;:0.012}]</para>
        /// </summary>
        [NameInMap("Points")]
        [Validation(Required=false)]
        public List<RLMetricPoint> Points { get; set; }

    }

}
