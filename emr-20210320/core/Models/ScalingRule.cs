// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ScalingRule : TeaModel {
        /// <summary>
        /// <para>The scaling activity type. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SCALE_OUT: scale-out.</description></item>
        /// <item><description>SCALE_IN: scale-in.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SCALE_IN</para>
        /// </summary>
        [NameInMap("ActivityType")]
        [Validation(Required=false)]
        public string ActivityType { get; set; }

        /// <summary>
        /// <para>The adjustment value. This parameter is required and must be a positive number that represents the number of instances to scale out or scale in.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100</para>
        /// </summary>
        [NameInMap("AdjustmentValue")]
        [Validation(Required=false)]
        public int? AdjustmentValue { get; set; }

        /// <summary>
        /// <para>The load-based scaling description.</para>
        /// <para>
        /// </summary>
        [NameInMap("MetricsTrigger")]
        [Validation(Required=false)]
        public MetricsTrigger MetricsTrigger { get; set; }

        /// <summary>
        /// <para>The minimum delivery quantity for scale-out.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MinAdjustmentValue")]
        [Validation(Required=false)]
        public int? MinAdjustmentValue { get; set; }

        /// <summary>
        /// <para>The rule name. This parameter is required and cannot be an empty string.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>scalingByYarnMemory</para>
        /// </summary>
        [NameInMap("RuleName")]
        [Validation(Required=false)]
        public string RuleName { get; set; }

        /// <summary>
        /// <para>The time-based scaling description.</para>
        /// <para>
        /// </summary>
        [NameInMap("TimeTrigger")]
        [Validation(Required=false)]
        public TimeTrigger TimeTrigger { get; set; }

        /// <summary>
        /// <para>The scaling rule type. This parameter is required. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>TIME_TRIGGER: time-based scaling.</description></item>
        /// <item><description>METRICS_TRIGGER: load-based scaling.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TIME_TRIGGER</para>
        /// </summary>
        [NameInMap("TriggerType")]
        [Validation(Required=false)]
        public string TriggerType { get; set; }

    }

}
