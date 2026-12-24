// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class AsyncTaskEvent : TeaModel {
        /// <summary>
        /// <para>The event payload content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>body</para>
        /// </summary>
        [NameInMap("eventDetail")]
        [Validation(Required=false)]
        public string EventDetail { get; set; }

        /// <summary>
        /// <para>The event ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("eventId")]
        [Validation(Required=false)]
        public long? EventId { get; set; }

        /// <summary>
        /// <para>The event execution status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>Enqueued: The asynchronous message is enqueued and waiting to be processed.</para>
        /// </description></item>
        /// <item><description><para>Succeeded: The call succeeded.</para>
        /// </description></item>
        /// <item><description><para>Failed: The call failed.</para>
        /// </description></item>
        /// <item><description><para>Running: The call is running.</para>
        /// </description></item>
        /// <item><description><para>Stopped: The call is stopped.</para>
        /// </description></item>
        /// <item><description><para>Stopping: The execution is stopping.</para>
        /// </description></item>
        /// <item><description><para>Invalid: The execution is in an invalid state because the function was deleted or for other reasons. The task was not executed.</para>
        /// </description></item>
        /// <item><description><para>Expired: A maximum queue waiting period was configured for the task. The task was discarded because it expired. The task was not executed.</para>
        /// </description></item>
        /// <item><description><para>Retrying: The asynchronous call is being retried due to an execution error.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Succeeded</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The time when the event occurred, in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1647420449721</para>
        /// </summary>
        [NameInMap("timestamp")]
        [Validation(Required=false)]
        public long? Timestamp { get; set; }

    }

}
