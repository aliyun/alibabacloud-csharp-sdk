// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class BatchDeleteAgentFilesResponseBody : TeaModel {
        /// <summary>
        /// <para>The service result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business result of deleting agent files or directories.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public BatchDeleteAgentFilesResponseBodyData Data { get; set; }
        public class BatchDeleteAgentFilesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The processing mode. Valid values: DONE (the deletion is completed) and TASK (the deletion is processed asynchronously).</para>
            /// 
            /// <b>Example:</b>
            /// <para>DONE</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The list of deletion results returned for each selected item.</para>
            /// </summary>
            [NameInMap("results")]
            [Validation(Required=false)]
            public List<BatchDeleteAgentFilesResponseBodyDataResults> Results { get; set; }
            public class BatchDeleteAgentFilesResponseBodyDataResults : TeaModel {
                /// <summary>
                /// <para>The service error code returned when the deletion of the item fails.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ACCESS_DENIED</para>
                /// </summary>
                [NameInMap("code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The list of paths that failed to be deleted during recursive deletion.</para>
                /// </summary>
                [NameInMap("failedPaths")]
                [Validation(Required=false)]
                public List<string> FailedPaths { get; set; }

                /// <summary>
                /// <para>The path of the item in the selected file space. A directory path must end with a forward slash (/).</para>
                /// 
                /// <b>Example:</b>
                /// <para>/data/notes.txt</para>
                /// </summary>
                [NameInMap("path")]
                [Validation(Required=false)]
                public string Path { get; set; }

                /// <summary>
                /// <para>The deletion result status of a single item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>DELETED</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The overall status of the deletion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCEEDED</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The ID of the asynchronous task. You can call the GetAgentFileTask operation in the same file space to query the progress and result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>td1</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result description of the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which can be used to locate the call record.</para>
        /// 
        /// <b>Example:</b>
        /// <para>req-example</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
