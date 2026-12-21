// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIDeepSign20260511.Models
{
    public class EmbedStreamingTextWatermarkRequest : TeaModel {
        /// <summary>
        /// <para>The cumulative original body text up to the current point, encoded in Base64. At least one of this parameter and <c>ReasoningContent</c> must be non-empty. The total size of all decoded text must not exceed 256 KiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5paH5q2j...</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The body text cursor from the previous frame response. Set this parameter to 0 for the first frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("ContentCommittedBytes")]
        [Validation(Required=false)]
        public long? ContentCommittedBytes { get; set; }

        /// <summary>
        /// <para>Specifies whether the current frame is the final frame. Set this parameter to true for the final frame so that the algorithm finalizes and flushes all buffered content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IsFinal")]
        [Validation(Required=false)]
        public bool? IsFinal { get; set; }

        /// <summary>
        /// <para>The prompt, encoded in Base64. The size must not exceed 64 KiB. The value must be identical to that of the first frame in every subsequent frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6K+35L2c...</para>
        /// </summary>
        [NameInMap("Prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

        /// <summary>
        /// <para>Specifies whether the reasoning channel was finalized in the previous frame response. Pass this value back exactly as received in each frame. Set this parameter to false for the first frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ReasoningClosed")]
        [Validation(Required=false)]
        public bool? ReasoningClosed { get; set; }

        /// <summary>
        /// <para>The reasoning cursor from the previous frame response. Set this parameter to 0 for the first frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4096</para>
        /// </summary>
        [NameInMap("ReasoningCommittedBytes")]
        [Validation(Required=false)]
        public long? ReasoningCommittedBytes { get; set; }

        /// <summary>
        /// <para>The cumulative original reasoning text up to the current point, encoded in Base64.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5oCn6YeP...</para>
        /// </summary>
        [NameInMap("ReasoningContent")]
        [Validation(Required=false)]
        public string ReasoningContent { get; set; }

        /// <summary>
        /// <para>The cumulative watermarked body text from the previous frame response. Pass this value back exactly as received. Leave it empty for the first frame. The size must not exceed 260 KiB.</para>
        /// 
        /// <b>Example:</b>
        /// <para>...</para>
        /// </summary>
        [NameInMap("WatermarkedContent")]
        [Validation(Required=false)]
        public string WatermarkedContent { get; set; }

        /// <summary>
        /// <para>The cumulative watermarked reasoning text from the previous frame response. Pass this value back exactly as received. Leave it empty for the first frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>...</para>
        /// </summary>
        [NameInMap("WatermarkedReasoningContent")]
        [Validation(Required=false)]
        public string WatermarkedReasoningContent { get; set; }

    }

}
