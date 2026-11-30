// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class BatchCreateVodPackagingAssetRequest : TeaModel {
        /// <summary>
        /// <para>The list of VOD packaging asset configurations.</para>
        /// </summary>
        [NameInMap("Assets")]
        [Validation(Required=false)]
        public List<BatchCreateVodPackagingAssetRequestAssets> Assets { get; set; }
        public class BatchCreateVodPackagingAssetRequestAssets : TeaModel {
            /// <summary>
            /// <para>The name of the asset. It must be unique per user and can be up to 128 characters in length. The value must match the regular expression [A-Za-z0-9_-]+.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30min_movie</para>
            /// </summary>
            [NameInMap("AssetName")]
            [Validation(Required=false)]
            public string AssetName { get; set; }

            /// <summary>
            /// <para>The content ID in the digital rights management (DRM) system. It can be up to 256 characters in length and must match the regular expression [A-Za-z0-9_-]+.</para>
            /// 
            /// <b>Example:</b>
            /// <para>movie</para>
            /// </summary>
            [NameInMap("ContentId")]
            [Validation(Required=false)]
            public string ContentId { get; set; }

            /// <summary>
            /// <para>The asset input configuration.</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public BatchCreateVodPackagingAssetRequestAssetsInput Input { get; set; }
            public class BatchCreateVodPackagingAssetRequestAssetsInput : TeaModel {
                /// <summary>
                /// <para>The input media asset. Only Object Storage Service (OSS) paths are supported, such as OSS://test-bucket/video/202208/test.m3u8. Only inputs with the .m3u8 extension are supported.</para>
                /// </summary>
                [NameInMap("Media")]
                [Validation(Required=false)]
                public string Media { get; set; }

                /// <summary>
                /// <para>The input type. Only OSS is supported.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OSS</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

        }

        /// <summary>
        /// <para>The name of the VOD packaging group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vod_hls</para>
        /// </summary>
        [NameInMap("GroupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

    }

}
