// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpUpdateTaskStatusResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the request. You can use the ID to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the task status has been updated. A value of true indicates that the request was successfully processed.</para>
        /// </summary>
        [NameInMap("Updated")]
        [Validation(Required=false)]
        public bool? Updated { get; set; }

    }

}
