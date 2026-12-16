// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalPartRequest : TeaModel {
        /// <summary>
        /// <para>Each part is 4 MiB in size, except for the last part, which can be smaller than 4 MiB. Parts with the same asset ID and file checksum can be uploaded out of order and retried.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UploadProtectedOriginalPartRequestBody Body { get; set; }
        public class UploadProtectedOriginalPartRequestBody : TeaModel {
            /// <summary>
            /// <para>The standard Base64-encoded string of the raw bytes of the current part.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dGVzdA==</para>
            /// </summary>
            [NameInMap("contentBase64")]
            [Validation(Required=false)]
            public string ContentBase64 { get; set; }

            /// <summary>
            /// <para>The SHA-256 hash of the raw bytes of the complete file, represented as a 64-character lowercase hexadecimal string.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("fileSha256")]
            [Validation(Required=false)]
            public string FileSha256 { get; set; }

            /// <summary>
            /// <para>The total number of bytes after decoding. Valid values: 1 to 52428800.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4</para>
            /// </summary>
            [NameInMap("fileSize")]
            [Validation(Required=false)]
            public long? FileSize { get; set; }

            /// <summary>
            /// <para>The sequence number of the part, starting from 1. A maximum of 13 parts are supported.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("partNumber")]
            [Validation(Required=false)]
            public int? PartNumber { get; set; }

            /// <summary>
            /// <para>The SHA-256 hash of the raw bytes of the current part, represented as a 64-character lowercase hexadecimal string.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f86d081884c7d659a2feaa0c55ad015a3bf4f1b2b0b822cd15d6c15b0f00a08</para>
            /// </summary>
            [NameInMap("partSha256")]
            [Validation(Required=false)]
            public string PartSha256 { get; set; }

        }

    }

}
