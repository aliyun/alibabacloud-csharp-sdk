// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GetGitStatusResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of the Git status asynchronous operation.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetGitStatusResultResponseBodyData Data { get; set; }
        public class GetGitStatusResultResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The diff content between the local and remote repositories. The key is the diff type (ADD, MODIFY, DELETE, RENAME, or COPY), and the value is the list of diff files of this type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;ADD&quot;: []}</para>
            /// </summary>
            [NameInMap("diffs")]
            [Validation(Required=false)]
            public Dictionary<string, List<DataDiffsValue>> Diffs { get; set; }

            /// <summary>
            /// <para>The status operation message.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Current ticket status is EXECUTING, please wait</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>Indicates whether the Git status query is successful.</para>
            /// </summary>
            [NameInMap("statusSuccess")]
            [Validation(Required=false)]
            public bool? StatusSuccess { get; set; }

            /// <summary>
            /// <para>The ticket status. Valid values: EXECUTING, FINISHED, and FAILED.</para>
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
        /// <para>The business status code, which is always 200. The success parameter indicates whether the business request is successful.</para>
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
