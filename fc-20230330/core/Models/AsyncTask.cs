// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class AsyncTask : TeaModel {
        /// <summary>
        /// <para>The number of retries after the asynchronous task fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("alreadyRetriedTimes")]
        [Validation(Required=false)]
        public long? AlreadyRetriedTimes { get; set; }

        /// <summary>
        /// <para>The final status of the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Succeeded</para>
        /// </summary>
        [NameInMap("destinationStatus")]
        [Validation(Required=false)]
        public string DestinationStatus { get; set; }

        /// <summary>
        /// <para>The execution duration of the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("durationMs")]
        [Validation(Required=false)]
        public long? DurationMs { get; set; }

        /// <summary>
        /// <para>The end time of the asynchronous task, in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1633449590000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The list of asynchronous task events.</para>
        /// </summary>
        [NameInMap("events")]
        [Validation(Required=false)]
        public List<AsyncTaskEvent> Events { get; set; }

        /// <summary>
        /// <para>The function resource identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:fc:cn-shanghai:1234/functions/my-func</para>
        /// </summary>
        [NameInMap("functionArn")]
        [Validation(Required=false)]
        public string FunctionArn { get; set; }

        /// <summary>
        /// <para>The ID of the instance corresponding to the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D4-*******9FD1-882707E</para>
        /// </summary>
        [NameInMap("instanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The version or alias of the function.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prod</para>
        /// </summary>
        [NameInMap("qualifier")]
        [Validation(Required=false)]
        public string Qualifier { get; set; }

        /// <summary>
        /// <para>The request ID corresponding to the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e026ae92-61e5-472f-b32d-1c9e3c4e****</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The response content after the asynchronous task execution is complete. The size limit is 1 MB. This field is currently in closed beta. To use it, <a href="https://help.aliyun.com/document_detail/2513733.html">contact us</a> to request access.</para>
        /// 
        /// <b>Example:</b>
        /// <para>result</para>
        /// </summary>
        [NameInMap("returnPayload")]
        [Validation(Required=false)]
        public string ReturnPayload { get; set; }

        /// <summary>
        /// <para>The start time of the asynchronous task, in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1633449590000</para>
        /// </summary>
        [NameInMap("startedTime")]
        [Validation(Required=false)]
        public long? StartedTime { get; set; }

        /// <summary>
        /// <para>The execution status of the asynchronous task. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Enqueued: The asynchronous message is enqueued and waiting to be processed.</description></item>
        /// <item><description>Succeeded: The invocation succeeded.</description></item>
        /// <item><description>Failed: The invocation failed.</description></item>
        /// <item><description>Running: The invocation is running.</description></item>
        /// <item><description>Stopped: The invocation was stopped.</description></item>
        /// <item><description>Stopping: The invocation is being stopped.</description></item>
        /// <item><description>Invalid: The invocation is in an invalid state because the function was deleted or for other reasons. The task was not executed.</description></item>
        /// <item><description>Expired: A maximum queue waiting period was configured for the task, and the task was discarded due to expiration. The task was not executed.</description></item>
        /// <item><description>Retrying: The asynchronous invocation is being retried due to an execution error.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The error message for the asynchronous task failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>UnhandledInvocationError</para>
        /// </summary>
        [NameInMap("taskErrorMessage")]
        [Validation(Required=false)]
        public string TaskErrorMessage { get; set; }

        /// <summary>
        /// <para>The ID of the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e026ae92-61e5-472f-b32d-1c9e3c4e****</para>
        /// </summary>
        [NameInMap("taskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The input payload during the execution of the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>body</para>
        /// </summary>
        [NameInMap("taskPayload")]
        [Validation(Required=false)]
        public string TaskPayload { get; set; }

    }

}
