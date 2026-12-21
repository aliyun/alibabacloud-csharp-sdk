// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIDeepSign20260511.Models
{
    public class ExtractTextWatermarkRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to start scanning from the beginning of the text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("FromStart")]
        [Validation(Required=false)]
        public bool? FromStart { get; set; }

        /// <summary>
        /// <para>The optional custom key. The key must be 4 to 128 characters in length and can contain letters, digits, and hyphens (-). Underscores are not allowed. If this parameter is not specified, the server automatically assigns a key based on the tenant. The same key must be used for embedding and extraction to detect the watermark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-team-key-01</para>
        /// </summary>
        [NameInMap("Subkey")]
        [Validation(Required=false)]
        public string Subkey { get; set; }

        /// <summary>
        /// <para>The Base64-encoded UTF-8 text to check. The maximum size is 260 KiB based on the decoded raw UTF-8 byte count.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5paH5q2j...</para>
        /// </summary>
        [NameInMap("Text")]
        [Validation(Required=false)]
        public string Text { get; set; }

    }

}
