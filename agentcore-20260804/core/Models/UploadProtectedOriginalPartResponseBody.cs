// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalPartResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. Returns SUCCESS if the request succeeds, or the corresponding error code if the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>Confirms only that the current part is saved. Submit the original file after all parts are uploaded.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UploadProtectedOriginalPartResponseBodyData Data { get; set; }
        public class UploadProtectedOriginalPartResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The SHA-256 hash of the raw bytes of the complete file, represented as a 64-character lowercase hexadecimal string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("fileSha256")]
            [Validation(Required=false)]
            public string FileSha256 { get; set; }

            /// <summary>
            /// <para>The total number of bytes after decoding. Valid values: 1 to 52428800.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("fileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>The total number of parts calculated based on a size of 4 MiB per part. The last part can be smaller.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("partCount")]
            [Validation(Required=false)]
            public int? PartCount { get; set; }

            /// <summary>
            /// <para>The sequence number of the part, starting from 1. A maximum of 13 parts are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("partNumber")]
            [Validation(Required=false)]
            public int? PartNumber { get; set; }

            /// <summary>
            /// <para>The SHA-256 hash of the raw bytes of the current part, represented as a 64-character lowercase hexadecimal string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("partSha256")]
            [Validation(Required=false)]
            public string PartSha256 { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The processing result of the request. If the request fails, you can check the cause based on the code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this ID when you troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A4B61D85-7B55-4CE2-A1AC-117D60F34026</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. A value of true indicates that the current part is saved. After all parts are uploaded, call CompleteProtectedOriginalUpload to merge the original file.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
