// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RdsAi20250507.Models
{
    public class ChatMessagesTaskStopRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the connection flow bound to the scheduled task. Pass this parameter together with ScheduleId when accessing the session of a scheduled task run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>flow-0bf1640de8714271a2d5</para>
        /// </summary>
        [NameInMap("FlowId")]
        [Validation(Required=false)]
        public string FlowId { get; set; }

        /// <summary>
        /// <para>The UUID of the scheduled task. Pass this parameter together with FlowId when accessing the session of a scheduled task run.</para>
        /// 
        /// <b>Example:</b>
        /// <para>68c91a09-59e0-4050-b477-5188653c82d4</para>
        /// </summary>
        [NameInMap("ScheduleId")]
        [Validation(Required=false)]
        public string ScheduleId { get; set; }

        /// <summary>
        /// <para>The unique identifier of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>09a81048-0528-4de5-9dbd-12c8a12b****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The ContextDB workspace ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("WorkspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
