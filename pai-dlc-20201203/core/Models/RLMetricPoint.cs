// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLMetricPoint : TeaModel {
        /// <summary>
        /// <para>The source event time in UTC RFC3339 format with second precision. Aggregation buckets use the time of the last valid source point, which does not indicate when the extreme value occurred.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-09-10T06:00:00Z</para>
        /// </summary>
        [NameInMap("GmtTime")]
        [Validation(Required=false)]
        public string GmtTime { get; set; }

        /// <summary>
        /// <para>The number of valid source points after deduplication and the exclusion of non-finite values. The value is a positive integer. This field is returned only for aggregation buckets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("SampleCount")]
        [Validation(Required=false)]
        public long? SampleCount { get; set; }

        /// <summary>
        /// <para>The minimum step of valid points within the bucket, inclusive. This field is returned only for aggregation buckets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("StartStep")]
        [Validation(Required=false)]
        public long? StartStep { get; set; }

        /// <summary>
        /// <para>The non-negative framework step, where 0 is valid. Aggregation buckets use the step of the last valid source point.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Step")]
        [Validation(Required=false)]
        public long? Step { get; set; }

        /// <summary>
        /// <para>The raw finite value or bucket aggregation result. Non-finite points are omitted, and missing intervals are not padded with points or filled with zeros.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.012</para>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public double? Value { get; set; }

    }

}
