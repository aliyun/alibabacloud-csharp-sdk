// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CancelAgentFileUploadResponseBody : TeaModel {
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
        /// <para>The business result of stopping the agent file upload.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CancelAgentFileUploadResponseBodyData Data { get; set; }
        public class CancelAgentFileUploadResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The state of the current file upload session.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PUBLISHING</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The ID of the asynchronous task. You can call the GetAgentFileTask operation in the same file space to query the progress and result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>tu1</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The ID of the upload session for a single file, used to submit and publish or stop the upload.</para>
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
        /// <para>The description of the call result.</para>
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
