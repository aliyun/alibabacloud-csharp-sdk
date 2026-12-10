// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateAgentFileUploadResponseBody : TeaModel {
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
        /// <para>The business result of the agent file upload request.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateAgentFileUploadResponseBodyData Data { get; set; }
        public class CreateAgentFileUploadResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The upload sessions returned for each file, corresponding to the clientFileId in the request.</para>
            /// </summary>
            [NameInMap("files")]
            [Validation(Required=false)]
            public List<CreateAgentFileUploadResponseBodyDataFiles> Files { get; set; }
            public class CreateAgentFileUploadResponseBodyDataFiles : TeaModel {
                /// <summary>
                /// <para>The unique identifier assigned to the file by the caller in this batch upload, used to match the returned upload session.</para>
                /// 
                /// <b>Example:</b>
                /// <para>f1</para>
                /// </summary>
                [NameInMap("clientFileId")]
                [Validation(Required=false)]
                public string ClientFileId { get; set; }

                /// <summary>
                /// <para>The expiration time of the session or temporary address, in RFC 3339 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-11-30T02:30:00Z</para>
                /// </summary>
                [NameInMap("expiresAt")]
                [Validation(Required=false)]
                public string ExpiresAt { get; set; }

                /// <summary>
                /// <para>The temporary direct upload information for the current file, including the address, request method, request headers, and commit credentials.</para>
                /// </summary>
                [NameInMap("staging")]
                [Validation(Required=false)]
                public CreateAgentFileUploadResponseBodyDataFilesStaging Staging { get; set; }
                public class CreateAgentFileUploadResponseBodyDataFilesStaging : TeaModel {
                    /// <summary>
                    /// <para>The channel identifier used for staging upload.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>OSS_STAGING</para>
                    /// </summary>
                    [NameInMap("channel")]
                    [Validation(Required=false)]
                    public string Channel { get; set; }

                    /// <summary>
                    /// <para>The expiration time of the session or temporary address, in RFC 3339 format.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2026-11-30T02:30:00Z</para>
                    /// </summary>
                    [NameInMap("expiresAt")]
                    [Validation(Required=false)]
                    public string ExpiresAt { get; set; }

                    /// <summary>
                    /// <para>The request header key-value pairs that must be carried as-is during direct upload.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;Content-Type&quot;:&quot;application/octet-stream&quot;}</para>
                    /// </summary>
                    [NameInMap("headers")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> Headers { get; set; }

                    /// <summary>
                    /// <para>The maximum number of bytes allowed for this staging upload.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>256</para>
                    /// </summary>
                    [NameInMap("maxSize")]
                    [Validation(Required=false)]
                    public long? MaxSize { get; set; }

                    /// <summary>
                    /// <para>The staging credential for the current upload session. Pass it back as-is when submitting for publication after the file is directly uploaded.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>ref-u1</para>
                    /// </summary>
                    [NameInMap("receipt")]
                    [Validation(Required=false)]
                    public string Receipt { get; set; }

                    /// <summary>
                    /// <para>The HTTP method used for direct upload, subject to the return value of this session.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PUT</para>
                    /// </summary>
                    [NameInMap("uploadMethod")]
                    [Validation(Required=false)]
                    public string UploadMethod { get; set; }

                    /// <summary>
                    /// <para>The short-term upload URL for the current file, which must be used before expiration.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://upload.example.invalid/staging/f1">https://upload.example.invalid/staging/f1</a></para>
                    /// </summary>
                    [NameInMap("uploadUrl")]
                    [Validation(Required=false)]
                    public string UploadUrl { get; set; }

                }

                /// <summary>
                /// <para>The state of the current file upload session.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STAGING</para>
                /// </summary>
                [NameInMap("state")]
                [Validation(Required=false)]
                public string State { get; set; }

                /// <summary>
                /// <para>The asynchronous task ID. Call GetAgentFileTask in the same file space to query the progress and result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>tu1</para>
                /// </summary>
                [NameInMap("taskId")]
                [Validation(Required=false)]
                public string TaskId { get; set; }

                /// <summary>
                /// <para>The upload session ID of a single file, which is used to submit, publish, or stop the upload.</para>
                /// 
                /// <b>Example:</b>
                /// <para>u1</para>
                /// </summary>
                [NameInMap("uploadId")]
                [Validation(Required=false)]
                public string UploadId { get; set; }

            }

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
        /// <para>Indicates whether the call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
