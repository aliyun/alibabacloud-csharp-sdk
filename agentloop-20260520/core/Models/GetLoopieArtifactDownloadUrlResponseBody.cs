// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetLoopieArtifactDownloadUrlResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>1796115900</para>
        /// </summary>
        [NameInMap("expire")]
        [Validation(Required=false)]
        public long? Expire { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-beijing.aliyuncs.com/threads/thread-abc123/report.md?Expires=1796115900&Signature=">https://example-bucket.oss-cn-beijing.aliyuncs.com/threads/thread-abc123/report.md?Expires=1796115900&amp;Signature=</a>****</para>
        /// </summary>
        [NameInMap("url")]
        [Validation(Required=false)]
        public string Url { get; set; }

    }

}
