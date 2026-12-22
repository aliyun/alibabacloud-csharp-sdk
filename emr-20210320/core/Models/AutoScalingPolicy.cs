// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class AutoScalingPolicy : TeaModel {
        /// <summary>
        /// <para>The maximum and minimum value constraints.</para>
        /// </summary>
        [NameInMap("Constraints")]
        [Validation(Required=false)]
        public AutoScalingPolicyConstraints Constraints { get; set; }
        public class AutoScalingPolicyConstraints : TeaModel {
            /// <summary>
            /// <para>The maximum value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000</para>
            /// </summary>
            [NameInMap("MaxCapacity")]
            [Validation(Required=false)]
            public int? MaxCapacity { get; set; }

            /// <summary>
            /// <para>The minimum value.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("MinCapacity")]
            [Validation(Required=false)]
            public int? MinCapacity { get; set; }

        }

        /// <summary>
        /// <para>The list of elastic scaling rules.</para>
        /// </summary>
        [NameInMap("ScalingRules")]
        [Validation(Required=false)]
        public List<ScalingRule> ScalingRules { get; set; }

    }

}
