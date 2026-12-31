// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class BeginAssetUploadShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Creates or reuses an asset upload session. The file cannot be empty. In a standard platform library, the maximum size of a document, including embedded images, is 150 MiB. The maximum size of a standalone uploaded image, audio, or video is 1 GiB.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string BodyShrink { get; set; }

        /// <summary>
        /// <para>Optional. If provided, it must be a non-blank string with a maximum length of 128 characters. It is idempotent only for the token saved by the most recent Begin operation for this asset. Subsequent Begin operations, including requests that omit the clientToken, replace the most recent request token. When a match occurs, the same canonicalized request must be used, including the sourceETag. Otherwise, an idempotency conflict is returned. If not provided, it is processed as a new upload intent, and idempotency across request retries is not guaranteed. If the assetId is also not specified, a new asset is created for each request. This is independent of source version deduplication. When an old token replaced by a subsequent Begin operation arrives again, it is processed as a new intent. To overwrite an existing asset, overwrite must be set to true. The current session can be reused according to the sourceETag rules when a stable assetId is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>asset-upload-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
