// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Starrocks20221019.Models
{
    public class DescribeTimeTriggerScalingRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the permission check failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{     &quot;PolicyType&quot;: &quot;AccountLevelIdentityBasedPolicy&quot;,     &quot;AuthPrincipalOwnerId&quot;: &quot;xxx&quot;,     &quot;EncodedDiagnosticMessage&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalType&quot;: &quot;xxx&quot;,     &quot;AuthPrincipalDisplayName&quot;: &quot;xxx&quot;,     &quot;NoPermissionType&quot;: &quot;ImplicitDeny&quot;,     &quot;AuthAction&quot;: &quot;sr:xxx&quot;   }</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DescribeTimeTriggerScalingRulesResponseBodyData> Data { get; set; }
        public class DescribeTimeTriggerScalingRulesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of elastic nodes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>3</para>
            /// </summary>
            [NameInMap("NodeNumber")]
            [Validation(Required=false)]
            public string NodeNumber { get; set; }

            /// <summary>
            /// <para>The scale-in rule.</para>
            /// </summary>
            [NameInMap("ScalingInRule")]
            [Validation(Required=false)]
            public DescribeTimeTriggerScalingRulesResponseBodyDataScalingInRule ScalingInRule { get; set; }
            public class DescribeTimeTriggerScalingRulesResponseBodyDataScalingInRule : TeaModel {
                /// <summary>
                /// <para>The day of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Day")]
                [Validation(Required=false)]
                public int? Day { get; set; }

                /// <summary>
                /// <para>The hour of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("Hour")]
                [Validation(Required=false)]
                public int? Hour { get; set; }

                /// <summary>
                /// <para>The minute of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>24</para>
                /// </summary>
                [NameInMap("Minute")]
                [Validation(Required=false)]
                public int? Minute { get; set; }

                /// <summary>
                /// <para>The month of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Month")]
                [Validation(Required=false)]
                public int? Month { get; set; }

                /// <summary>
                /// <para>The trigger interval. The semantics vary based on the RecurrenceType:</para>
                /// <list type="bullet">
                /// <item><description>DAILY: the execution interval in days</description></item>
                /// <item><description>WEEKLY: the execution interval in weeks</description></item>
                /// <item><description>MONTHLY: the execution interval in months</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RecurrenceInterval")]
                [Validation(Required=false)]
                public int? RecurrenceInterval { get; set; }

                /// <summary>
                /// <para>The trigger method. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ONCE: one-time</description></item>
                /// <item><description>DAILY: daily</description></item>
                /// <item><description>WEEKLY: weekly</description></item>
                /// <item><description>MONTHLY: monthly</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ONCE</para>
                /// </summary>
                [NameInMap("RecurrenceType")]
                [Validation(Required=false)]
                public string RecurrenceType { get; set; }

                /// <summary>
                /// <para>The trigger values. The semantics vary based on the RecurrenceType:</para>
                /// <list type="bullet">
                /// <item><description>WEEKLY: the days of the week on which the rule is executed</description></item>
                /// <item><description>MONTHLY: the days of the month on which the rule is executed</description></item>
                /// </list>
                /// </summary>
                [NameInMap("RecurrenceValues")]
                [Validation(Required=false)]
                public List<string> RecurrenceValues { get; set; }

                /// <summary>
                /// <para>The second of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("Second")]
                [Validation(Required=false)]
                public int? Second { get; set; }

                /// <summary>
                /// <para>The year of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025</para>
                /// </summary>
                [NameInMap("Year")]
                [Validation(Required=false)]
                public int? Year { get; set; }

            }

            /// <summary>
            /// <para>The scale-out rule.</para>
            /// </summary>
            [NameInMap("ScalingOutRule")]
            [Validation(Required=false)]
            public DescribeTimeTriggerScalingRulesResponseBodyDataScalingOutRule ScalingOutRule { get; set; }
            public class DescribeTimeTriggerScalingRulesResponseBodyDataScalingOutRule : TeaModel {
                /// <summary>
                /// <para>The day of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Day")]
                [Validation(Required=false)]
                public int? Day { get; set; }

                /// <summary>
                /// <para>The hour of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Hour")]
                [Validation(Required=false)]
                public int? Hour { get; set; }

                /// <summary>
                /// <para>The minute of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>30</para>
                /// </summary>
                [NameInMap("Minute")]
                [Validation(Required=false)]
                public int? Minute { get; set; }

                /// <summary>
                /// <para>The month of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12</para>
                /// </summary>
                [NameInMap("Month")]
                [Validation(Required=false)]
                public int? Month { get; set; }

                /// <summary>
                /// <para>The trigger interval. The semantics vary based on the RecurrenceType:</para>
                /// <list type="bullet">
                /// <item><description>DAILY: the execution interval in days</description></item>
                /// <item><description>WEEKLY: the execution interval in weeks</description></item>
                /// <item><description>MONTHLY: the execution interval in months</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RecurrenceInterval")]
                [Validation(Required=false)]
                public int? RecurrenceInterval { get; set; }

                /// <summary>
                /// <para>The trigger method. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>ONCE: one-time</description></item>
                /// <item><description>DAILY: daily</description></item>
                /// <item><description>WEEKLY: weekly</description></item>
                /// <item><description>MONTHLY: monthly</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ONCE</para>
                /// </summary>
                [NameInMap("RecurrenceType")]
                [Validation(Required=false)]
                public string RecurrenceType { get; set; }

                /// <summary>
                /// <para>The trigger values. The semantics vary based on the RecurrenceType:</para>
                /// <list type="bullet">
                /// <item><description>WEEKLY: the days of the week on which the rule is executed</description></item>
                /// <item><description>MONTHLY: the days of the month on which the rule is executed</description></item>
                /// </list>
                /// </summary>
                [NameInMap("RecurrenceValues")]
                [Validation(Required=false)]
                public List<string> RecurrenceValues { get; set; }

                /// <summary>
                /// <para>The second of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("Second")]
                [Validation(Required=false)]
                public int? Second { get; set; }

                /// <summary>
                /// <para>The year of the execution time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2024</para>
                /// </summary>
                [NameInMap("Year")]
                [Validation(Required=false)]
                public int? Year { get; set; }

            }

            /// <summary>
            /// <para>The ID of the scaling rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>r-d1775b776110****</para>
            /// </summary>
            [NameInMap("ScalingRuleId")]
            [Validation(Required=false)]
            public string ScalingRuleId { get; set; }

            /// <summary>
            /// <para>The elastic scaling policy name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>scale-test1</para>
            /// </summary>
            [NameInMap("ScalingRuleName")]
            [Validation(Required=false)]
            public string ScalingRuleName { get; set; }

            /// <summary>
            /// <para>The current status of the rule. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>INACTIVE: The rule is not triggered.</description></item>
            /// <item><description>ACTIVE: The rule is triggered.</description></item>
            /// <item><description>DISABLED: The rule is disabled due to an overdue payment.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>INACTIVE</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The end time of the current scale-out window in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-03T09:10:00Z</para>
            /// </summary>
            [NameInMap("currentWindowEnd")]
            [Validation(Required=false)]
            public string CurrentWindowEnd { get; set; }

            /// <summary>
            /// <para>The start time of the current scale-out window in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-03T09:00:00Z</para>
            /// </summary>
            [NameInMap("currentWindowStart")]
            [Validation(Required=false)]
            public string CurrentWindowStart { get; set; }

            /// <summary>
            /// <para>The end time of the next scale-out window in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-03T10:10:00Z</para>
            /// </summary>
            [NameInMap("nextWindowEnd")]
            [Validation(Required=false)]
            public string NextWindowEnd { get; set; }

            /// <summary>
            /// <para>The start time of the next scale-out window in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-03T10:00:00Z</para>
            /// </summary>
            [NameInMap("nextWindowStart")]
            [Validation(Required=false)]
            public string NextWindowStart { get; set; }

            /// <summary>
            /// <para>The scheduling configuration of the scheduled rule.</para>
            /// </summary>
            [NameInMap("schedule")]
            [Validation(Required=false)]
            public DescribeTimeTriggerScalingRulesResponseBodyDataSchedule Schedule { get; set; }
            public class DescribeTimeTriggerScalingRulesResponseBodyDataSchedule : TeaModel {
                /// <summary>
                /// <para>The duration of the scale-out window.</para>
                /// </summary>
                [NameInMap("duration")]
                [Validation(Required=false)]
                public DescribeTimeTriggerScalingRulesResponseBodyDataScheduleDuration Duration { get; set; }
                public class DescribeTimeTriggerScalingRulesResponseBodyDataScheduleDuration : TeaModel {
                    /// <summary>
                    /// <para>The unit of the duration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>MINUTE</para>
                    /// </summary>
                    [NameInMap("unit")]
                    [Validation(Required=false)]
                    public string Unit { get; set; }

                    /// <summary>
                    /// <para>The value of the duration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("value")]
                    [Validation(Required=false)]
                    public long? Value { get; set; }

                }

                /// <summary>
                /// <para>The execution frequency of the scheduled rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ONCE</para>
                /// </summary>
                [NameInMap("frequency")]
                [Validation(Required=false)]
                public string Frequency { get; set; }

                /// <summary>
                /// <para>The start condition of the schedule.</para>
                /// </summary>
                [NameInMap("start")]
                [Validation(Required=false)]
                public DescribeTimeTriggerScalingRulesResponseBodyDataScheduleStart Start { get; set; }
                public class DescribeTimeTriggerScalingRulesResponseBodyDataScheduleStart : TeaModel {
                    /// <summary>
                    /// <para>The local date for one-time execution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-12-03</para>
                    /// </summary>
                    [NameInMap("date")]
                    [Validation(Required=false)]
                    public string Date { get; set; }

                    /// <summary>
                    /// <para>The day of the month for monthly execution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>15</para>
                    /// </summary>
                    [NameInMap("dayOfMonth")]
                    [Validation(Required=false)]
                    public int? DayOfMonth { get; set; }

                    /// <summary>
                    /// <para>The list of days of the month for monthly execution.</para>
                    /// </summary>
                    [NameInMap("daysOfMonth")]
                    [Validation(Required=false)]
                    public List<int?> DaysOfMonth { get; set; }

                    /// <summary>
                    /// <para>The day counted backwards from the end of the month, where 1 indicates the last day.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("fromMonthEnd")]
                    [Validation(Required=false)]
                    public int? FromMonthEnd { get; set; }

                    /// <summary>
                    /// <para>The list of days counted backwards from the end of the month.</para>
                    /// </summary>
                    [NameInMap("fromMonthEnds")]
                    [Validation(Required=false)]
                    public List<int?> FromMonthEnds { get; set; }

                    /// <summary>
                    /// <para>The UTC offset corresponding to the local time.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>+08:00</para>
                    /// </summary>
                    [NameInMap("offset")]
                    [Validation(Required=false)]
                    public string Offset { get; set; }

                    /// <summary>
                    /// <para>The local start time in the HH:mm format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>17:00</para>
                    /// </summary>
                    [NameInMap("time")]
                    [Validation(Required=false)]
                    public string Time { get; set; }

                    /// <summary>
                    /// <para>The day of the week for weekly execution, where 1 indicates Monday.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1</para>
                    /// </summary>
                    [NameInMap("weekday")]
                    [Validation(Required=false)]
                    public int? Weekday { get; set; }

                    /// <summary>
                    /// <para>The list of days of the week for weekly execution.</para>
                    /// </summary>
                    [NameInMap("weekdays")]
                    [Validation(Required=false)]
                    public List<int?> Weekdays { get; set; }

                }

                /// <summary>
                /// <para>The IANA time zone used for scheduling.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Asia/Shanghai</para>
                /// </summary>
                [NameInMap("timeZone")]
                [Validation(Required=false)]
                public string TimeZone { get; set; }

            }

            /// <summary>
            /// <para>The protocol version of the scheduled scaling rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("schemaVersion")]
            [Validation(Required=false)]
            public int? SchemaVersion { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParams</para>
        /// </summary>
        [NameInMap("ErrCode")]
        [Validation(Required=false)]
        public string ErrCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid params: [instance not exists].</para>
        /// </summary>
        [NameInMap("ErrMessage")]
        [Validation(Required=false)]
        public string ErrMessage { get; set; }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>32A44F0D-BFF6-5664-999A-218BBDE7****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The list of preview windows returned in chronological order.</para>
        /// </summary>
        [NameInMap("previewWindows")]
        [Validation(Required=false)]
        public List<DescribeTimeTriggerScalingRulesResponseBodyPreviewWindows> PreviewWindows { get; set; }
        public class DescribeTimeTriggerScalingRulesResponseBodyPreviewWindows : TeaModel {
            /// <summary>
            /// <para>The end time of the preview window in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-03T09:10:00Z</para>
            /// </summary>
            [NameInMap("end")]
            [Validation(Required=false)]
            public string End { get; set; }

            /// <summary>
            /// <para>The start time of the preview window in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-03T09:00:00Z</para>
            /// </summary>
            [NameInMap("start")]
            [Validation(Required=false)]
            public string Start { get; set; }

        }

    }

}
