// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class GetVodPackagingAssetResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the VOD packaging asset.</para>
        /// </summary>
        [NameInMap("Asset")]
        [Validation(Required=false)]
        public GetVodPackagingAssetResponseBodyAsset Asset { get; set; }
        public class GetVodPackagingAssetResponseBodyAsset : TeaModel {
            /// <summary>
            /// <para>The name of the packaging asset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>30min_movie</para>
            /// </summary>
            [NameInMap("AssetName")]
            [Validation(Required=false)]
            public string AssetName { get; set; }

            /// <summary>
            /// <para>The content ID in the Digital Rights Management (DRM) system. The format is [A-Za-z0-9_-]+, and the maximum length is 256 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>movie</para>
            /// </summary>
            [NameInMap("ContentId")]
            [Validation(Required=false)]
            public string ContentId { get; set; }

            /// <summary>
            /// <para>The time when the asset was created. The format is 2024-11-21T06:45:32Z, which indicates 2024-11-21 14:45:32 in UTC+8.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2024-11-21T06:45:32Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The list of output endpoints for asset packaging and playback. Each packaging configuration corresponds to one packaging playback endpoint.</para>
            /// </summary>
            [NameInMap("EgressEndpoints")]
            [Validation(Required=false)]
            public List<GetVodPackagingAssetResponseBodyAssetEgressEndpoints> EgressEndpoints { get; set; }
            public class GetVodPackagingAssetResponseBodyAssetEgressEndpoints : TeaModel {
                /// <summary>
                /// <para>The name of the packaging configuration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>hls_3s</para>
                /// </summary>
                [NameInMap("ConfigurationName")]
                [Validation(Required=false)]
                public string ConfigurationName { get; set; }

                /// <summary>
                /// <para>The status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Queuing: Queued for processing.</description></item>
                /// <item><description>Playable: Playable.</description></item>
                /// <item><description>Failed: Packaging failed and playback is unavailable.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Playable</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The playback URL. If asset packaging fails, the corresponding playback URL is not returned.</para>
                /// </summary>
                [NameInMap("Url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The name of the packaging group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vod_hls</para>
            /// </summary>
            [NameInMap("GroupName")]
            [Validation(Required=false)]
            public string GroupName { get; set; }

            /// <summary>
            /// <para>The input of the packaging asset.</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public GetVodPackagingAssetResponseBodyAssetInput Input { get; set; }
            public class GetVodPackagingAssetResponseBodyAssetInput : TeaModel {
                /// <summary>
                /// <para>The input media asset. Currently, only OSS paths are supported, such as OSS://test-bucket/video/202208/test.m3u8. Only inputs with the .m3u8 extension are supported.</para>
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

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0622C702-41BE-467E-AF2E-883D4517962E</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
