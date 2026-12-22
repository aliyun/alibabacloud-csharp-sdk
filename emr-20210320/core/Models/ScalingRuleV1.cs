// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ScalingRuleV1 : TeaModel {
        /// <summary>
        /// <para>The adjustment type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QUANTITY_CHANGE_IN_CAPACITY</para>
        /// </summary>
        [NameInMap("AdjustmentType")]
        [Validation(Required=false)]
        public string AdjustmentType { get; set; }

        /// <summary>
        /// <para>The adjustment value. A positive value indicates scale-out, and a negative value indicates scale-in.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AdjustmentValue")]
        [Validation(Required=false)]
        public int? AdjustmentValue { get; set; }

        /// <summary>
        /// <para>The cooldown time in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4</para>
        /// </summary>
        [NameInMap("CoolDownTime")]
        [Validation(Required=false)]
        public int? CoolDownTime { get; set; }

        /// <summary>
        /// <para>The rule name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tule1</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

        /// <summary>
        /// <para>The rule parameters.</para>
        /// </summary>
        [NameInMap("RuleParam")]
        [Validation(Required=false)]
        public ScalingRuleV1RuleParam RuleParam { get; set; }
        public class ScalingRuleV1RuleParam : TeaModel {
            /// <summary>
            /// <para>[Load trigger parameter] The comparison operator.</para>
            /// 
            /// <b>Example:</b>
            /// <remarks>
            /// </remarks>
            /// </summary>
            [NameInMap("ComparisonOperator")]
            [Validation(Required=false)]
            public string ComparisonOperator { get; set; }

            /// <summary>
            /// <para>[Load trigger parameter] The evaluation count.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("EvaluationCount")]
            [Validation(Required=false)]
            public int? EvaluationCount { get; set; }

            /// <summary>
            /// <para>[Time scheduling parameter] The recurrence expiration time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("LaunchExpirationTime")]
            [Validation(Required=false)]
            public int? LaunchExpirationTime { get; set; }

            /// <summary>
            /// <para>[Time scheduling parameter] The start time of the period.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-09-15T04:02Z</para>
            /// </summary>
            [NameInMap("LaunchTime")]
            [Validation(Required=false)]
            public string LaunchTime { get; set; }

            /// <summary>
            /// <para>[Load trigger parameter] The metric name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>YarnRootAvailableVCores</para>
            /// </summary>
            [NameInMap("MetricName")]
            [Validation(Required=false)]
            public string MetricName { get; set; }

            /// <summary>
            /// <para>[Load trigger parameter] The statistical period in minutes.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Period")]
            [Validation(Required=false)]
            public int? Period { get; set; }

            /// <summary>
            /// <para>[Time scheduling parameter] The end time of the recurrence.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-09-16T05:02Z</para>
            /// </summary>
            [NameInMap("RecurrenceEndTime")]
            [Validation(Required=false)]
            public string RecurrenceEndTime { get; set; }

            /// <summary>
            /// <para>[Time scheduling parameter] The recurrence type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Daily</para>
            /// </summary>
            [NameInMap("RecurrenceType")]
            [Validation(Required=false)]
            public string RecurrenceType { get; set; }

            /// <summary>
            /// <para>[Time scheduling parameter] The recurrence value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("RecurrenceValue")]
            [Validation(Required=false)]
            public string RecurrenceValue { get; set; }

            /// <summary>
            /// <para>[Load trigger parameter] The statistical method.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Average</para>
            /// </summary>
            [NameInMap("Statistics")]
            [Validation(Required=false)]
            public string Statistics { get; set; }

            /// <summary>
            /// <para>[Load trigger parameter] The threshold.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Threshold")]
            [Validation(Required=false)]
            public int? Threshold { get; set; }

        }

        /// <summary>
        /// <para>The rule type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BY_LOAD</para>
        /// </summary>
        [NameInMap("RuleType")]
        [Validation(Required=false)]
        public string RuleType { get; set; }

        /// <summary>
        /// <para>The ID of the elastic scaling rule configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SCB-DCD96BCCFED1****</para>
        /// </summary>
        [NameInMap("ScalingConfigBizId")]
        [Validation(Required=false)]
        public string ScalingConfigBizId { get; set; }

    }

}
