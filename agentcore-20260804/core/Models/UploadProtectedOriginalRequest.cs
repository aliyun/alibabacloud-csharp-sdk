// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UploadProtectedOriginalRequest : TeaModel {
        /// <summary>
        /// <para>传输使用 Base64，解码后的原始文件为 1 字节至 50 MiB。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UploadProtectedOriginalRequestBody Body { get; set; }
        public class UploadProtectedOriginalRequestBody : TeaModel {
            /// <summary>
            /// <para>文件原始字节的标准 Base64 编码。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dGVzdA==</para>
            /// </summary>
            [NameInMap("contentBase64")]
            [Validation(Required=false)]
            public string ContentBase64 { get; set; }

            /// <summary>
            /// <para>原件名称及受支持的扩展名。</para>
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
