// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIDeepSign20260511.Models
{
    public class EmbedMultiChannelTextWatermarkRequest : TeaModel {
        /// <summary>
        /// <para>The <b>Base64-encoded content channel</b>. At least one of the three channels must be non-empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5paH5q2j...</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The <b>Base64-encoded prompt channel</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6K+35L2c...</para>
        /// </summary>
        [NameInMap("Prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

        /// <summary>
        /// <para>The <b>Base64-encoded reasoning channel</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5oCn6YeP...</para>
        /// </summary>
        [NameInMap("ReasoningContent")]
        [Validation(Required=false)]
        public string ReasoningContent { get; set; }

    }

}
