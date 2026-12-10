// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateAgentFileDownloadResponseBody : TeaModel {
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
        /// <para>The business result of the agent file download request.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateAgentFileDownloadResponseBodyData Data { get; set; }
        public class CreateAgentFileDownloadResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The information about the downloadable file or archive, including the temporary URL, file name, size, and expiration time.</para>
            /// </summary>
            [NameInMap("download")]
            [Validation(Required=false)]
            public CreateAgentFileDownloadResponseBodyDataDownload Download { get; set; }
            public class CreateAgentFileDownloadResponseBodyDataDownload : TeaModel {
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
                /// <para>The recommended file name for the download.</para>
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
            /// <para>The download mode. DIRECT indicates that the download URL is returned directly for a single file. TASK indicates that an archive task is returned for packaged downloads.</para>
            /// 
            /// <b>Example:</b>
            /// <para>DIRECT</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The ID of the asynchronous task. You can call the GetAgentFileTask operation in the same file space to query the progress and result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ta1</para>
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
