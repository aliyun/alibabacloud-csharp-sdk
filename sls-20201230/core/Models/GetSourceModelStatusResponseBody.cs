// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetSourceModelStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of elements in the current model. The value is less than the final value while modeling is in progress and may be 0 when the task is initially submitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>128</para>
        /// </summary>
        [NameInMap("elementCount")]
        [Validation(Required=false)]
        public int? ElementCount { get; set; }

        /// <summary>
        /// <para>The status of the most recent modeling task. Valid values: pending (Queued), running (Generating), succeeded (Completed), failed (Failed), and none (No corresponding task exists and the model has no data).</para>
        /// 
        /// <b>Example:</b>
        /// <para>succeeded</para>
        /// </summary>
        [NameInMap("taskState")]
        [Validation(Required=false)]
        public string TaskState { get; set; }

    }

}
