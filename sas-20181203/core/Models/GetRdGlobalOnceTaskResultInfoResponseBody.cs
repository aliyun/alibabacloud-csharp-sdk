// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetRdGlobalOnceTaskResultInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The start time of the task. The value is a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1671184531000</para>
        /// </summary>
        [NameInMap("CollectTime")]
        [Validation(Required=false)]
        public long? CollectTime { get; set; }

        /// <summary>
        /// <para>The number of completed subtasks for member accounts.</para>
        /// 
        /// <b>Example:</b>
        /// <para>47</para>
        /// </summary>
        [NameInMap("FinishCount")]
        [Validation(Required=false)]
        public int? FinishCount { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CE500770-42D3-442E-9DDD-156E0F9F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the global task (root task). The value is a 32-character hexadecimal string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9dfa3a7eb9547781632785b49003****</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The task information object.</para>
        /// </summary>
        [NameInMap("TaskInfo")]
        [Validation(Required=false)]
        public GetRdGlobalOnceTaskResultInfoResponseBodyTaskInfo TaskInfo { get; set; }
        public class GetRdGlobalOnceTaskResultInfoResponseBodyTaskInfo : TeaModel {
            /// <summary>
            /// <para>The status of the root task. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>INIT</b>: Pending.</description></item>
            /// <item><description><b>START</b>: Started.</description></item>
            /// <item><description><b>PUSH_SUCCESS</b>: Delivered.</description></item>
            /// <item><description><b>SUCCESS</b>: Completed.</description></item>
            /// <item><description><b>FAIL</b>: Failed.</description></item>
            /// <item><description><b>TIMEOUT</b>: Timed out.</description></item>
            /// <item><description><b>CANCEL</b>: Canceled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The total number of subtasks for the global task, which is the number of managed member accounts covered by the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>44</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
