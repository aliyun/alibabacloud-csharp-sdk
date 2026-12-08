// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GymAsset : TeaModel {
        /// <summary>
        /// <para>The asset ID in the snapshot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prompt-system</para>
        /// </summary>
        [NameInMap("assetId")]
        [Validation(Required=false)]
        public string AssetId { get; set; }

        /// <summary>
        /// <para>Indicates whether the asset is available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("available")]
        [Validation(Required=false)]
        public bool? Available { get; set; }

        /// <summary>
        /// <para>The size of the asset, in bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("byteSize")]
        [Validation(Required=false)]
        public long? ByteSize { get; set; }

        /// <summary>
        /// <para>Indicates whether the asset content can be previewed in the current response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("canPreview")]
        [Validation(Required=false)]
        public bool? CanPreview { get; set; }

        /// <summary>
        /// <para>The snapshot content, which is omitted when preview is unavailable or the return budget is exceeded.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Please answer the user&quot;s question</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The SHA-256 digest of the asset content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("digest")]
        [Validation(Required=false)]
        public string Digest { get; set; }

        /// <summary>
        /// <para>The asset name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>system.md</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The reason why the asset cannot be selected.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The file is too large</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>The relative path of the asset in the snapshot.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prompts/system.md</para>
        /// </summary>
        [NameInMap("relativePath")]
        [Validation(Required=false)]
        public string RelativePath { get; set; }

        /// <summary>
        /// <para>Indicates whether the asset can be selected as an optimization target.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("selectable")]
        [Validation(Required=false)]
        public bool? Selectable { get; set; }

        /// <summary>
        /// <para>The optimization target identifier, preferring the asset relative path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prompts/system.md</para>
        /// </summary>
        [NameInMap("targetId")]
        [Validation(Required=false)]
        public string TargetId { get; set; }

        /// <summary>
        /// <para>The skill version, applicable only to skill assets.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.0.0</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
