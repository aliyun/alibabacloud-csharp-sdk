// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DeleteAlertRulesShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The list of alert rule IDs.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("alertRuleIds")]
        [Validation(Required=false)]
        public string AlertRuleIdsShrink { get; set; }

        /// <summary>
        /// <para>The partition key of the alert rules to delete. If you specify a partition key, the operation searches for and deletes the rules within the partition based on the alertRuleIds parameter. If you omit this parameter, the operation searches for the rules to delete based on the alertRuleIds parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>it-pk-20260115T093000</para>
        /// </summary>
        [NameInMap("partitionKey")]
        [Validation(Required=false)]
        public string PartitionKey { get; set; }

    }

}
