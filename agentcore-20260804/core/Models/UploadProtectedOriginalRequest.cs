// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalRequest : TeaModel {
        /// <summary>
        /// <para>The content is transmitted in Base64 encoding. The decoded original file size ranges from 1 byte to 8 MiB.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UploadProtectedOriginalRequestBody Body { get; set; }
        public class UploadProtectedOriginalRequestBody : TeaModel {
            /// <summary>
            /// <para>The standard Base64 encoding of the original bytes of the file.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dGVzdA==</para>
            /// </summary>
            [NameInMap("contentBase64")]
            [Validation(Required=false)]
            public string ContentBase64 { get; set; }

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

        }

    }

}
