// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.IaCService20210806.Models
{
    public class TriggerStackResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the request. You can use this ID to troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5FE84246-BB17-54BF-9F7A-F496270AC6DA</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The trigger ID of the operation. Save this ID to query the execution result or confirm the corresponding plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>event-as151av2iadc5f6c2k0****</para>
        /// </summary>
        [NameInMap("triggerId")]
        [Validation(Required=false)]
        public string TriggerId { get; set; }

    }

}
