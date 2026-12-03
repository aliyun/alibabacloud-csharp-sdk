// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetSpeedRequest : TeaModel {
        /// <summary>
        /// <para>The end time for statistics collection. If interval is set to DAY, statistics are collected by date, and the first 10 characters of the value must be in the yyyy-MM-dd format. If interval is set to HOUR, the value must be in the yyyy-MM-ddTHH:mm:ss format, with the date and time separated by the letter T.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-01-20T00:00:00</para>
        /// </summary>
        [NameInMap("end")]
        [Validation(Required=false)]
        public string End { get; set; }

        /// <summary>
        /// <para>The statistical granularity. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DAY: Collects statistics by day.</description></item>
        /// <item><description>HOUR: Collects statistics by hour.
        /// Default value: DAY. The value is case-insensitive.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DAY</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public string Interval { get; set; }

        /// <summary>
        /// <para>The start time for statistics collection. If interval is set to DAY, statistics are collected by date, and the first 10 characters of the value must be in the yyyy-MM-dd format. If interval is set to HOUR, the value must be in the yyyy-MM-ddTHH:mm:ss format, with the date and time separated by the letter T.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2025-01-01T00:00:00</para>
        /// </summary>
        [NameInMap("start")]
        [Validation(Required=false)]
        public string Start { get; set; }

    }

}
