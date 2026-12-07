// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class VodPackagingAsset : TeaModel {
        /// <summary>
        /// <para>The asset name. It must be unique per user, have a maximum length of 128 characters, and match the format [A-Za-z0-9_-]+.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-asset</para>
        /// </summary>
        [NameInMap("AssetName")]
        [Validation(Required=false)]
        public string AssetName { get; set; }

        /// <summary>
        /// <para>The content ID in the digital rights management (DRM) system. The format is [A-Za-z0-9_-]+, and the maximum length is 256 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-content</para>
        /// </summary>
        [NameInMap("ContentId")]
        [Validation(Required=false)]
        public string ContentId { get; set; }

        /// <summary>
        /// <para>The creation time. The format is 2024-11-21T06:45:32Z, which indicates 2024-11-21 14:45:32 in UTC+8.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2024-11-21T06:45:32Z</para>
        /// </summary>
        [NameInMap("CreateTime")]
        [Validation(Required=false)]
        public string CreateTime { get; set; }

        /// <summary>
        /// <para>The name of the packaging group to which the VOD packaging asset belongs, which is used to associate the packaging configurations and playback domain names of the group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-group</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The asset input configuration.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public VodPackagingAssetInput Input { get; set; }
        public class VodPackagingAssetInput : TeaModel {
            /// <summary>
            /// <para>The input media asset. Currently, only OSS paths are supported, such as OSS://test-bucket/video/202208/test.m3u8. Only inputs with the .m3u8 extension are supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS://test-bucket/video/202208/test.m3u8</para>
            /// </summary>
            [NameInMap("Media")]
            [Validation(Required=false)]
            public string Media { get; set; }

            /// <summary>
            /// <para>The input type. Currently, only Object Storage Service (OSS) is supported.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OSS</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

        }

    }

}
