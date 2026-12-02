// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Milvus20231012.Models
{
    public class ScalingRule : TeaModel {
        /// <summary>
        /// <para>The list of target resource configurations for each component.</para>
        /// </summary>
        [NameInMap("adjustInfos")]
        [Validation(Required=false)]
        public List<ScalingRuleAdjustInfos> AdjustInfos { get; set; }
        public class ScalingRuleAdjustInfos : TeaModel {
            /// <summary>
            /// <para>index  query data proxy streaming mix_coordinator</para>
            /// 
            /// <b>Example:</b>
            /// <para>query</para>
            /// </summary>
            [NameInMap("componentType")]
            [Validation(Required=false)]
            public string ComponentType { get; set; }

            /// <summary>
            /// <para>The target number of nodes for the component after the rule is executed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("targetValue")]
            [Validation(Required=false)]
            public string TargetValue { get; set; }

        }

        /// <summary>
        /// <para>The cron expression that defines when the rule runs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0 0 8 * * ?</para>
        /// </summary>
        [NameInMap("cronStr")]
        [Validation(Required=false)]
        public string CronStr { get; set; }

        /// <summary>
        /// <para>Indicates whether the rule is disabled.</para>
        /// </summary>
        [NameInMap("disabled")]
        [Validation(Required=false)]
        public bool? Disabled { get; set; }

        /// <summary>
        /// <para>The end time of the effective period for the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794268800000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The ID of the elastic scaling rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asr-7f3a2c186c474eb7a6bb8432a394a620</para>
        /// </summary>
        [NameInMap("ruleId")]
        [Validation(Required=false)]
        public string RuleId { get; set; }

        /// <summary>
        /// <para>The name of the elastic scaling rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rule1</para>
        /// </summary>
        [NameInMap("scalingRuleName")]
        [Validation(Required=false)]
        public string ScalingRuleName { get; set; }

        /// <summary>
        /// <para>The start time of the effective period for the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794182400000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The time zone used to schedule the rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Asia/Shanghai</para>
        /// </summary>
        [NameInMap("timeZone")]
        [Validation(Required=false)]
        public string TimeZone { get; set; }

    }

}
