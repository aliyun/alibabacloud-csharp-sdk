// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateSessionScanTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The identifier of the reason why the current operation cannot be performed. This field is empty when the operation is allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANALYSIS_RESULT_NOT_READY</para>
        /// </summary>
        [NameInMap("blockedReason")]
        [Validation(Required=false)]
        public string BlockedReason { get; set; }

        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A failure returns a backend error code, such as ERR.* or InvalidParameter.*.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The task definition ID. This ID is returned by the create or list tasks operation and is a positive integer in string format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("definitionId")]
        [Validation(Required=false)]
        public string DefinitionId { get; set; }

        /// <summary>
        /// <para>The initial execution information returned when the task is created and run immediately.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;taskKey&quot;:&quot;SCAN-20261214-0123456789ab&quot;,&quot;status&quot;:&quot;SUCCESS&quot;,&quot;dispatchStatus&quot;:&quot;SUBMITTED&quot;}</para>
        /// </summary>
        [NameInMap("execution")]
        [Validation(Required=false)]
        public CreateSessionScanTaskResponseBodyExecution Execution { get; set; }
        public class CreateSessionScanTaskResponseBodyExecution : TeaModel {
            /// <summary>
            /// <para>The scheduling and delivery status. This status changes asynchronously after the request is accepted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUBMITTED</para>
            /// </summary>
            [NameInMap("dispatchStatus")]
            [Validation(Required=false)]
            public string DispatchStatus { get; set; }

            /// <summary>
            /// <para>The scan status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>QUEUED: The scan is queued.</description></item>
            /// <item><description>RUNNING: The scan is running.</description></item>
            /// <item><description>SUCCESS: The scan is successful.</description></item>
            /// <item><description>FAILED: The scan failed.</description></item>
            /// <item><description>CANCELLED: The scan is canceled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The execution ID of a scan. This ID is returned by the run operation or the execution record list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SCAN-20261214-0123456789ab</para>
            /// </summary>
            [NameInMap("taskKey")]
            [Validation(Required=false)]
            public string TaskKey { get; set; }

        }

        /// <summary>
        /// <para>The error description. This field is empty when the operation is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The next scheduled execution time in UTC. This field is empty when the schedule is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-21T01:00:00Z</para>
        /// </summary>
        [NameInMap("nextRunAt")]
        [Validation(Required=false)]
        public string NextRunAt { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the schedule is enabled. Scheduled executions are not triggered when the schedule is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("scheduleEnabled")]
        [Validation(Required=false)]
        public bool? ScheduleEnabled { get; set; }

        /// <summary>
        /// <para>The current task version. Pass the version number returned by the most recent query when you update the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public int? Version { get; set; }

    }

}
