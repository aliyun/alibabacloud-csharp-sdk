// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpCreateTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the detection task returned after the task is created. If the task already exists, the ID of the existing task is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>452801</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public long? Content { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to query the call history.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
