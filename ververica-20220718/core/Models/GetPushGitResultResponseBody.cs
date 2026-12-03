// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GetPushGitResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of the asynchronous Git push operation.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetPushGitResultResponseBodyData Data { get; set; }
        public class GetPushGitResultResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The latest commit ID after the push operation is completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>a1b2c3d4e5f6a7b8c9d0e1f2a3b4c5d6e7f8****</para>
            /// </summary>
            [NameInMap("latestCommitId")]
            [Validation(Required=false)]
            public string LatestCommitId { get; set; }

            /// <summary>
            /// <para>The push operation information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Current ticket status is EXECUTING, please wait</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>Indicates whether the push operation is successful.</para>
            /// </summary>
            [NameInMap("pushSuccess")]
            [Validation(Required=false)]
            public bool? PushSuccess { get; set; }

            /// <summary>
            /// <para>The ticket status. Valid values: EXECUTING (executing), FINISHED (finished), and FAILED (failed).</para>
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
        /// <para>The business status code, which is uniformly set to 200. The success field indicates whether the business request is successful.</para>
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
