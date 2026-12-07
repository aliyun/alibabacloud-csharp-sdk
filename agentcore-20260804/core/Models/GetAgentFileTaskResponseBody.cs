// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class GetAgentFileTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The business result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business result of querying the agent file task.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAgentFileTaskResponseBodyData Data { get; set; }
        public class GetAgentFileTaskResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The information about the downloadable file or archive, including the temporary URL, file name, size, and expiration time.</para>
            /// </summary>
            [NameInMap("download")]
            [Validation(Required=false)]
            public GetAgentFileTaskResponseBodyDataDownload Download { get; set; }
            public class GetAgentFileTaskResponseBodyDataDownload : TeaModel {
                /// <summary>
                /// <para>The expiration time of the session or temporary URL, in RFC 3339 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-30T02:30:00Z</para>
                /// </summary>
                [NameInMap("expiresAt")]
                [Validation(Required=false)]
                public string ExpiresAt { get; set; }

                /// <summary>
                /// <para>The recommended file name for downloading.</para>
                /// 
                /// <b>Example:</b>
                /// <para>notes.txt</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The size of the file, in bytes.</para>
                /// 
                /// <b>Example:</b>
                /// <para>256</para>
                /// </summary>
                [NameInMap("sizeBytes")]
                [Validation(Required=false)]
                public long? SizeBytes { get; set; }

                /// <summary>
                /// <para>The short-term download URL of the file or archive.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://files.example.invalid/d/f1">https://files.example.invalid/d/f1</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The business error code returned when the task fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACCESS_DENIED</para>
            /// </summary>
            [NameInMap("errorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>The number of bytes published to the destination space. This parameter is empty when the progress is unknown.</para>
            /// 
            /// <b>Example:</b>
            /// <para>128</para>
            /// </summary>
            [NameInMap("publishedBytes")]
            [Validation(Required=false)]
            public long? PublishedBytes { get; set; }

            /// <summary>
            /// <para>The list of deletion results returned for the selected items.</para>
            /// </summary>
            [NameInMap("results")]
            [Validation(Required=false)]
            public List<GetAgentFileTaskResponseBodyDataResults> Results { get; set; }
            public class GetAgentFileTaskResponseBodyDataResults : TeaModel {
                /// <summary>
                /// <para>The business error code returned when the deletion of the item fails.</para>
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
                /// <para>The path of the item in the selected file space. Directory paths end with a forward slash (/).</para>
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
            /// <para>The execution status of the current task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PUBLISHING</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The ID of the asynchronous task. Call GetAgentFileTask in the same file space to query the progress and results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tu1</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The task type, which is used to distinguish between file upload, archive download, and recursive deletion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>UPLOAD</para>
            /// </summary>
            [NameInMap("taskType")]
            [Validation(Required=false)]
            public string TaskType { get; set; }

            /// <summary>
            /// <para>The total number of bytes of the files in the upload task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>256</para>
            /// </summary>
            [NameInMap("totalBytes")]
            [Validation(Required=false)]
            public long? TotalBytes { get; set; }

            /// <summary>
            /// <para>The upload session ID of a single file, which is used to commit and publish or stop the upload.</para>
            /// 
            /// <b>Example:</b>
            /// <para>u1</para>
            /// </summary>
            [NameInMap("uploadId")]
            [Validation(Required=false)]
            public string UploadId { get; set; }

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
        /// <para>The result message of the call.</para>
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
