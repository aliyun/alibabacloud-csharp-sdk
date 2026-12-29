// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpBatchCreateTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of buckets for which task creation failed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("FailedCount")]
        [Validation(Required=false)]
        public int? FailedCount { get; set; }

        /// <summary>
        /// <para>The processing results of each bucket, returned in the same order as the input in BucketList.</para>
        /// </summary>
        [NameInMap("Items")]
        [Validation(Required=false)]
        public List<SddpBatchCreateTasksResponseBodyItems> Items { get; set; }
        public class SddpBatchCreateTasksResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The name of the OSS bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-archive</para>
            /// </summary>
            [NameInMap("BucketName")]
            [Validation(Required=false)]
            public string BucketName { get; set; }

            /// <summary>
            /// <para>The error code returned when the bucket fails to be processed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>oss_task_create_failed</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The error message returned when the bucket fails to be processed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The OSS task could not be created. Please retry.</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>Indicates whether the bucket was successfully processed. A value of true indicates that a task ID is returned. A value of false indicates that the processing failed.</para>
            /// </summary>
            [NameInMap("Success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

            /// <summary>
            /// <para>The task ID returned when the processing is successful. You can use it to query or manage the task for the bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>452801</para>
            /// </summary>
            [NameInMap("TaskId")]
            [Validation(Required=false)]
            public long? TaskId { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to query the call history.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The number of buckets that were successfully processed, including buckets for which an existing task ID is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SuccessCount")]
        [Validation(Required=false)]
        public int? SuccessCount { get; set; }

    }

}
