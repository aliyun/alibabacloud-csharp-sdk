// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenCreate20261120.Models
{
    public class CreateVideoTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request processing. <c>OK</c> indicates that the call is successful, and the task progress is subject to data.taskStatus. If the call fails, the corresponding error code is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The video generation task information, including the task ID, task type, current status, and submission time. The value is <c>null</c> if the call fails.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateVideoTaskResponseBodyData Data { get; set; }
        public class CreateVideoTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The error code when the task execution fails, which is used to locate the cause of the task failure. The top-level code indicates the result of the API call. For the task status, see data.taskStatus.</para>
            /// 
            /// <b>Example:</b>
            /// <para>InvalidParameter</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The task end time in ISO 8601 format with the time zone offset, such as <c>2026-11-20T20:01:00+08:00</c>. This parameter can be empty if the task has not ended.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-20T20:01:00+08:00</para>
            /// </summary>
            [NameInMap("endTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The cause description when the task execution fails. You can use this parameter together with data.code for troubleshooting. The top-level message describes the result of the API call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Input material URL is unavailable or expired</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The task submission time in ISO 8601 format with the UTC+8 time zone offset, such as <c>2026-11-19T00:00:00+08:00</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-19T00:00:00+08:00</para>
            /// </summary>
            [NameInMap("submitTime")]
            [Validation(Required=false)]
            public string SubmitTime { get; set; }

            /// <summary>
            /// <para>The task ID. When calling GetGenerationTask, pass this value as taskId to query the task progress and generation results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tsk_8a7247f39b2c4d80a6e51c70fd93b142</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The task status. Valid values: <c>PENDING</c> for waiting to be processed, <c>RUNNING</c> for processing, <c>SUCCEEDED</c> for success, <c>FAILED</c> for failure, and <c>CANCELED</c> for canceled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FAILED</para>
            /// </summary>
            [NameInMap("taskStatus")]
            [Validation(Required=false)]
            public string TaskStatus { get; set; }

            /// <summary>
            /// <para>The task type. For video generation tasks created by this operation, the value is <c>VIDEO_GENERATION</c>.</para>
            /// 
            /// <b>Example:</b>
            /// <para>VIDEO_GENERATION</para>
            /// </summary>
            [NameInMap("taskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

        }

        /// <summary>
        /// <para>The result description of the API call. The value is <c>SUCCESS</c> if the call is successful, or the cause of failure if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID of the API call. Provide this value when troubleshooting call issues. To query the task progress, use data.taskId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-request-001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
