// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GetResolveGitConflictResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of the asynchronous Git conflict resolution operation.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetResolveGitConflictResultResponseBodyData Data { get; set; }
        public class GetResolveGitConflictResultResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of errors that occur when applying changes to the draft after conflict resolution.</para>
            /// </summary>
            [NameInMap("applyChangeDataErrors")]
            [Validation(Required=false)]
            public List<GetResolveGitConflictResultResponseBodyDataApplyChangeDataErrors> ApplyChangeDataErrors { get; set; }
            public class GetResolveGitConflictResultResponseBodyDataApplyChangeDataErrors : TeaModel {
                /// <summary>
                /// <para>The error message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Failed to update the draft file</para>
                /// </summary>
                [NameInMap("message")]
                [Validation(Required=false)]
                public string Message { get; set; }

                /// <summary>
                /// <para>The path of the file where the error occurred.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sql/my_job.sql</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

            }

            /// <summary>
            /// <para>The message about the conflict resolution operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Current ticket status is EXECUTING, please wait</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>Indicates whether the conflict resolution operation is successful.</para>
            /// </summary>
            [NameInMap("resolveConflictSuccess")]
            [Validation(Required=false)]
            public bool? ResolveConflictSuccess { get; set; }

            /// <summary>
            /// <para>The ticket status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>EXECUTING: The execution is in progress.</description></item>
            /// <item><description>FINISHED: The execution is completed.</description></item>
            /// <item><description>FAILED: The execution failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTING</para>
            /// </summary>
            [NameInMap("ticketStatus")]
            [Validation(Required=false)]
            public string TicketStatus { get; set; }

        }

        /// <summary>
        /// <para>The business error code. This parameter is not empty when success is false, and is empty when success is true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The business error message. This parameter is not empty when success is false, and is empty when success is true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The business status code, which is always 200. The success field indicates whether the business request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CBC799F0-AS7S-1D30-8A4F-882ED4DD****</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the business request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
