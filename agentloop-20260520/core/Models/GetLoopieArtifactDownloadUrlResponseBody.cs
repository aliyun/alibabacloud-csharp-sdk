// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetLoopieArtifactDownloadUrlResponseBody : TeaModel {
        /// <summary>
        /// <para>The expiration time of the download URL. The value is a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1796115900</para>
        /// </summary>
        [NameInMap("expire")]
        [Validation(Required=false)]
        public long? Expire { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7B6B5D4C-3F28-4AE2-9BCF-98B4A7A3C211</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The signed temporary download URL. Use the URL within its validity period and keep it secure to prevent leakage.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example-bucket.oss-cn-beijing.aliyuncs.com/threads/thread-abc123/report.md?Expires=1796115900&Signature=">https://example-bucket.oss-cn-beijing.aliyuncs.com/threads/thread-abc123/report.md?Expires=1796115900&amp;Signature=</a>****</para>
        /// </summary>
        [NameInMap("url")]
        [Validation(Required=false)]
        public string Url { get; set; }

    }

}
