// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnableAlertRulesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of unique IDs of the alert rules.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("alertRuleIds")]
        [Validation(Required=false)]
        public string AlertRuleIdsShrink { get; set; }

        /// <summary>
        /// <para>The partition key to which the alert rules belong. If you specify a non-blank value, the system searches for each rule ID in alertRuleIds and matches the partition key in the rule record. If you omit this parameter or specify a blank value, the system searches only by rule ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("partitionKey")]
        [Validation(Required=false)]
        public string PartitionKey { get; set; }

    }

}
