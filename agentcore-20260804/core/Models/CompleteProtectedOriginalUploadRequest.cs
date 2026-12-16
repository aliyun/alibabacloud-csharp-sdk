// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CompleteProtectedOriginalUploadRequest : TeaModel {
        /// <summary>
        /// <para>The original document information. You must use the same asset ID, file size, and checksum as those used when uploading the chunks.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CompleteProtectedOriginalUploadRequestBody Body { get; set; }
        public class CompleteProtectedOriginalUploadRequestBody : TeaModel {
            /// <summary>
            /// <para>The name and supported extension of the original document.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>guide.txt</para>
            /// </summary>
            [NameInMap("fileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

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

        }

    }

}
