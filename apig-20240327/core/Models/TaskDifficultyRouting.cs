// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class TaskDifficultyRouting : TeaModel {
        /// <summary>
        /// <para>The target percentages for the economy, standard, and premium tiers. When specified, all three values must be provided and sum to 100. If omitted, the percentage is equally distributed among the three tiers.</para>
        /// </summary>
        [NameInMap("tierShares")]
        [Validation(Required=false)]
        public TaskDifficultyRoutingTierShares TierShares { get; set; }
        public class TaskDifficultyRoutingTierShares : TeaModel {
            /// <summary>
            /// <para>The target percentage for the economy tier. Valid values: integers from 0 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30</para>
            /// </summary>
            [NameInMap("economy")]
            [Validation(Required=false)]
            public int? Economy { get; set; }

            /// <summary>
            /// <para>The target percentage for the premium tier. Valid values: integers from 0 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>50</para>
            /// </summary>
            [NameInMap("premium")]
            [Validation(Required=false)]
            public int? Premium { get; set; }

            /// <summary>
            /// <para>The target percentage for the standard tier. Valid values: integers from 0 to 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("standard")]
            [Validation(Required=false)]
            public int? Standard { get; set; }

        }

    }

}
