// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class TimeTrigger : TeaModel {
        /// <summary>
        /// <para>The end timestamp. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1639714800000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The period of time during which the system retries after a scheduled task fails to be triggered. Unit: seconds. Valid values: 0 to 3600.</para>
        /// 
        /// <b>Example:</b>
        /// <para>600</para>
        /// </summary>
        [NameInMap("LaunchExpirationTime")]
        [Validation(Required=false)]
        public int? LaunchExpirationTime { get; set; }

        /// <summary>
        /// <para>The time when the scaling rule is executed. This parameter is required. The value is a string in the HH:MM format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>17:30</para>
        /// </summary>
        [NameInMap("LaunchTime")]
        [Validation(Required=false)]
        public string LaunchTime { get; set; }

        /// <summary>
        /// <para>The execution type of the time-based rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>DAILY: repeats daily.</description></item>
        /// <item><description>WEEKLY: repeats weekly.</description></item>
        /// <item><description>MONTHLY: repeats monthly.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>WEEKLY</para>
        /// </summary>
        [NameInMap("RecurrenceType")]
        [Validation(Required=false)]
        public string RecurrenceType { get; set; }

        /// <summary>
        /// <para>The recurrence value of the scheduled task. The specific value depends on the RecurrenceType setting.</para>
        /// <list type="bullet">
        /// <item><description>If RecurrenceType is set to DAILY, you can specify only one value. Valid values: 1 to 31.</description></item>
        /// <item><description>If RecurrenceType is set to WEEKLY, you can specify multiple values separated by commas (,). MON, TUE, WED, THU, FRI, SAT, and SUN represent Monday through Sunday. For example, MON,FRI,SUN represents Monday, Friday, and Sunday.</description></item>
        /// <item><description>If RecurrenceType is set to MONTHLY, the format is A-B or A,B. Valid values of A and B: 1 to 31. If you use the A-B format, B must be greater than A.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MON,FRI,SUN</para>
        /// </summary>
        [NameInMap("RecurrenceValue")]
        [Validation(Required=false)]
        public string RecurrenceValue { get; set; }

        /// <summary>
        /// <para>The start timestamp. This parameter is required. Unit: milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1639714800000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

    }

}
