// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class CancelOperatorTaskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the database cluster, which is the AnalyticDB for MySQL Data Lakehouse Edition instance to which the online operator service belongs. It must be the same as the one used when the task was submitted.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp19aaaaaa****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The JSON string of the array of item IDs to cancel. A maximum of 50 items are supported, and each ID must match the regular expression ^[a-zA-Z0-9_-]{1,64}$. If this parameter is omitted, all items of the task are canceled. If the array contains unknown IDs that do not belong to the task, the business error INVALID_ARGUMENT is returned and no cancellation is performed. Duplicate IDs are automatically deduplicated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;item_0&quot;,&quot;item_b&quot;]</para>
        /// </summary>
        [NameInMap("ItemIds")]
        [Validation(Required=false)]
        public string ItemIds { get; set; }

        /// <summary>
        /// <para>The ID of the task. It must be 1 to 64 characters in length and is obtained from the Data.TaskId returned by InvokeOperator, in the format of op_ followed by a 32-character hexadecimal string. If the task does not exist, an HTTP 200 business error TASK_NOT_FOUND is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>op_9f1c2b3a4d5e6f708192a3b4c5d6e7f8</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
