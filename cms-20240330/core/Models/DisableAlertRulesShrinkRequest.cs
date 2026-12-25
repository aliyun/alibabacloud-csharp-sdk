// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DisableAlertRulesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of alert rule IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("alertRuleIds")]
        [Validation(Required=false)]
        public string AlertRuleIdsShrink { get; set; }

        /// <summary>
        /// <para>The partition key of the target alert rule. If you specify a partition key, the operation searches for the rule to disable by alert rule ID and partition key. If this parameter is omitted or left empty, the operation searches for the rule by alert rule ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>it-pk-20261201T093000</para>
        /// </summary>
        [NameInMap("partitionKey")]
        [Validation(Required=false)]
        public string PartitionKey { get; set; }

    }

}
