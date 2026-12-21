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
        /// <para>The Base64-encoded UTF-8 text to be detected. The maximum size is 260 KiB based on the decoded raw UTF-8 byte count.</para>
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
