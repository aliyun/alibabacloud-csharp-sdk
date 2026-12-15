// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateThreadResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request, which is used to locate the call during troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5B0A6B60BB6EE39764D458B5</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the newly created thread. It is used when you initiate a conversation by calling CreateChat, or when you query, modify, or delete the thread.</para>
        /// 
        /// <b>Example:</b>
        /// <para>thread-tiirv9-irwdoal8t4rm</para>
        /// </summary>
        [NameInMap("threadId")]
        [Validation(Required=false)]
        public string ThreadId { get; set; }

    }

}
