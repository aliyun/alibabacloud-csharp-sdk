// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AIDeepSign20260511.Models
{
    public class EmbedStreamingTextWatermarkResponseBody : TeaModel {
        /// <summary>
        /// <para>The business error code. A value of &quot;OK&quot; is returned if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The cumulative watermarked body text, encoded in Base64. Use this text to completely replace the published text.</para>
        /// 
        /// <b>Example:</b>
        /// <para>...</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The new body text cursor. Pass this value back exactly as received in the next frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("ContentCommittedBytes")]
        [Validation(Required=false)]
        public long? ContentCommittedBytes { get; set; }

        /// <summary>
        /// <para>The HTTP status code. A value of 200 is returned if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public string HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The request-level description or error cause.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Indicates whether the reasoning channel is finalized. Pass this value back exactly as received in the next frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ReasoningClosed")]
        [Validation(Required=false)]
        public bool? ReasoningClosed { get; set; }

        /// <summary>
        /// <para>The new reasoning cursor. Pass this value back exactly as received in the next frame.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4096</para>
        /// </summary>
        [NameInMap("ReasoningCommittedBytes")]
        [Validation(Required=false)]
        public long? ReasoningCommittedBytes { get; set; }

        /// <summary>
        /// <para>The cumulative watermarked reasoning text, encoded in Base64.</para>
        /// 
        /// <b>Example:</b>
        /// <para>...</para>
        /// </summary>
        [NameInMap("ReasoningContent")]
        [Validation(Required=false)]
        public string ReasoningContent { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-7890-ABCD-EF1234567890</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
