// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenCreate20261120.Models
{
    public class CreateViralReplicaTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request processing. OK indicates that the call is successful, and the task progress is subject to data.taskStatus. If the call fails, the corresponding error code is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The information about the viral video replication task created in this call, including the task ID and current status. If the task has failed, this object may also contain the task error details. The value is null if the call fails.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateViralReplicaTaskResponseBodyData Data { get; set; }
        public class CreateViralReplicaTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The task-level error code. This parameter is returned when an error occurs during task processing and an error code is available. You can use this parameter together with message in the same object for troubleshooting.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InvalidParameter</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The task end time in ISO 8601 format with the UTC+8 time zone offset. This parameter is omitted if the task has not ended.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-20T20:01:00+08:00</para>
            /// </summary>
            [NameInMap("endTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The task-level error description. This parameter is returned when error details are available to explain the cause of the replication task failure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Input material URL is unavailable or expired</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The task submission time in ISO 8601 format with the UTC+8 time zone offset, such as 2026-11-19T00:00:00+08:00.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-20T20:00:00+08:00</para>
            /// </summary>
            [NameInMap("submitTime")]
            [Validation(Required=false)]
            public string SubmitTime { get; set; }

            /// <summary>
            /// <para>The task ID. When you call GetGenerationTask, pass this value as taskId to query the task progress and generation results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task_example_001</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The task status. PENDING indicates that the task is waiting to be processed. RUNNING indicates that the task is being processed. SUCCEEDED indicates that the task is successful. FAILED indicates that the task failed. CANCELED indicates that the task is canceled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FAILED</para>
            /// </summary>
            [NameInMap("taskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task type. For a viral video replication task created by this operation, the value is VIRAL_REPLICA.</para>
            /// 
            /// <b>Example:</b>
            /// <para>VIRAL_REPLICA</para>
            /// </summary>
            [NameInMap("taskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

        }

        /// <summary>
        /// <para>The result description of the API call. The value is SUCCESS if the call is successful, or the cause of the failure if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID of the API call. Provide this value when you troubleshoot call issues. To query the task progress, use data.taskId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-request-001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
