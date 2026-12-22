// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class AutoScalingConstraints : TeaModel {
        /// <summary>
        /// <para>The load-based scaling metric unit descriptions.</para>
        /// </summary>
        [NameInMap("AutoScalingMetricUnits")]
        [Validation(Required=false)]
        public List<MetricUnitValue> AutoScalingMetricUnits { get; set; }

        /// <summary>
        /// <para>The list of default load-based elastic scaling rules.</para>
        /// </summary>
        [NameInMap("DefaultMetricTriggeredRules")]
        [Validation(Required=false)]
        public List<ScalingRule> DefaultMetricTriggeredRules { get; set; }

        /// <summary>
        /// <para>The maximum number of nodes adjusted per scaling activity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("MaxAdjustmentValue")]
        [Validation(Required=false)]
        public int? MaxAdjustmentValue { get; set; }

        /// <summary>
        /// <para>The maximum number of load-based rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxByLoadRuleCount")]
        [Validation(Required=false)]
        public int? MaxByLoadRuleCount { get; set; }

        /// <summary>
        /// <para>The maximum number of time-based rules.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxByTimeRuleCount")]
        [Validation(Required=false)]
        public int? MaxByTimeRuleCount { get; set; }

        /// <summary>
        /// <para>The list of supported load-based elastic scaling metric tags.</para>
        /// </summary>
        [NameInMap("SupportMetricTags")]
        [Validation(Required=false)]
        public List<AutoScalingConstraintsSupportMetricTags> SupportMetricTags { get; set; }
        public class AutoScalingConstraintsSupportMetricTags : TeaModel {
            /// <summary>
            /// <para>The metric name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>YarnRootAvailableMemoryUsage</para>
            /// </summary>
            [NameInMap("MetricName")]
            [Validation(Required=false)]
            public string MetricName { get; set; }

            /// <summary>
            /// <para>The metric tag.</para>
            /// </summary>
            [NameInMap("Tags")]
            [Validation(Required=false)]
            public List<Tag> Tags { get; set; }

        }

        /// <summary>
        /// <para>The list of supported load-based elastic scaling metrics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;YarnRootAvailableMemoryUsage&quot;,&quot;YarnRootAvailableVcores&quot;]</para>
        /// </summary>
        [NameInMap("SupportMetrics")]
        [Validation(Required=false)]
        public List<string> SupportMetrics { get; set; }

        /// <summary>
        /// <para>The supported elastic scaling rule types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;TIME_TRIGGER&quot;,&quot;METRICS_TRIGGER&quot;]</para>
        /// </summary>
        [NameInMap("SupportRuleTypes")]
        [Validation(Required=false)]
        public List<string> SupportRuleTypes { get; set; }

    }

}
