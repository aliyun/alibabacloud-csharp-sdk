// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateIdentityProviderSyncJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code for the current API request. SUCCESS indicates that the current request is successful, but does not indicate that the asynchronous synchronization task is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business data returned for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;taskId&quot;:&quot;12345678-1234-4234-8234-123456789abc&quot;,&quot;status&quot;:&quot;PENDING&quot;}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateIdentityProviderSyncJobResponseBodyData Data { get; set; }
        public class CreateIdentityProviderSyncJobResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The current execution stage of the AgentCore asynchronous task. This field may not be returned if the task has not started.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SYNC</para>
            /// </summary>
            [NameInMap("currentStep")]
            [Validation(Required=false)]
            public string CurrentStep { get; set; }

            /// <summary>
            /// <para>The failure summary of the asynchronous task. This field is not returned if no failure information is available. You can use this field together with taskId and requestId for troubleshooting.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The identity provider synchronization job failed.</para>
            /// </summary>
            [NameInMap("failureReason")]
            [Validation(Required=false)]
            public string FailureReason { get; set; }

            /// <summary>
            /// <para>The status of the synchronization task. Valid values: PENDING: To be executed. RUNNING: In progress. PAUSED: Paused. SUCCESS: Successful. FAILED: Failed. CANCELED: Canceled. The first three values represent non-terminal states, and the last three represent terminal states. Query the status until a terminal state is reached to determine the result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The number of user entries that have been locally read and written or updated, including existing users. This does not represent the number of newly added users or the synchronization percentage. This field is not returned when no statistics are available.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12</para>
            /// </summary>
            [NameInMap("syncedUserCount")]
            [Validation(Required=false)]
            public int? SyncedUserCount { get; set; }

            /// <summary>
            /// <para>The downstream AgentIdentity synchronization task ID. This field is not returned if the task has not been created. You cannot use this ID in place of taskId to call GetIdentityProviderSyncJob.</para>
            /// 
            /// <b>Example:</b>
            /// <para>syncjob_0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("synchronizationJobId")]
            [Validation(Required=false)]
            public string SynchronizationJobId { get; set; }

            /// <summary>
            /// <para>The local AgentCore task ID returned by CreateIdentityProviderSyncJob. This is not the synchronizationJobId of AgentIdentity. You must use the same workspace and identity provider when querying.</para>
            /// 
            /// <b>Example:</b>
            /// <para>12345678-1234-4234-8234-123456789abc</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code for the current API request. This does not indicate the execution result of the asynchronous task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The response message for the current API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this value when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01234567-89AB-CDEF-0123-456789ABCDEF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the current API request is successful. To determine whether the asynchronous task is complete, query the task status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
