// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenCreate20261120.Models
{
    public class CreateViralReplicaTaskRequest : TeaModel {
        /// <summary>
        /// <para>The input materials and customization requirements for the replication task. You must provide a main reference video and product images. You can also add character materials, brand logos, other reference images, and text descriptions.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("input")]
        [Validation(Required=false)]
        public CreateViralReplicaTaskRequestInput Input { get; set; }
        public class CreateViralReplicaTaskRequestInput : TeaModel {
            /// <summary>
            /// <para>The optional brand logo image, provided through the url.</para>
            /// </summary>
            [NameInMap("logoImage")]
            [Validation(Required=false)]
            public CreateViralReplicaTaskRequestInputLogoImage LogoImage { get; set; }
            public class CreateViralReplicaTaskRequestInputLogoImage : TeaModel {
                /// <summary>
                /// <para>The public HTTP or HTTPS URL of the brand logo image. The file size must not exceed 20 MiB.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/logo.png">https://example.com/logo.png</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The optional other reference image, such as a scene image, provided through the url.</para>
            /// </summary>
            [NameInMap("otherImage")]
            [Validation(Required=false)]
            public CreateViralReplicaTaskRequestInputOtherImage OtherImage { get; set; }
            public class CreateViralReplicaTaskRequestInputOtherImage : TeaModel {
                /// <summary>
                /// <para>The public HTTP or HTTPS URL of the other reference image. The file size must not exceed 20 MiB.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/scene.jpg">https://example.com/scene.jpg</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The list of product images to be displayed in the replicated video. This parameter is required. You can specify 1 to 5 images. For each item, provide the url of the image.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("productImages")]
            [Validation(Required=false)]
            public List<CreateViralReplicaTaskRequestInputProductImages> ProductImages { get; set; }
            public class CreateViralReplicaTaskRequestInputProductImages : TeaModel {
                /// <summary>
                /// <para>The public HTTP or HTTPS URL of the product image. The size of a single image must not exceed 20 MiB.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/product.jpg">https://example.com/product.jpg</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The supplementary requirements for the replicated video, such as the product features to be highlighted. This parameter is optional and can contain up to 1,000 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Showcase the provided product</para>
            /// </summary>
            [NameInMap("prompt")]
            [Validation(Required=false)]
            public string Prompt { get; set; }

            /// <summary>
            /// <para>The optional list of character reference materials. You can specify up to 3 items in total, including at most 1 video. The remaining items can be images.</para>
            /// </summary>
            [NameInMap("roleMaterials")]
            [Validation(Required=false)]
            public List<CreateViralReplicaTaskRequestInputRoleMaterials> RoleMaterials { get; set; }
            public class CreateViralReplicaTaskRequestInputRoleMaterials : TeaModel {
                /// <summary>
                /// <para>The type of the character reference material. image indicates an image, and video indicates a video.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>image</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

                /// <summary>
                /// <para>The public HTTP or HTTPS URL of the character reference material. The size of an image must not exceed 20 MiB. The size of a video must not exceed 200 MiB, and its duration must not exceed 15 seconds.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://example.com/role.jpg">https://example.com/role.jpg</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The public HTTP or HTTPS URL of the main reference video used to guide the replication. The duration must be greater than 0 and no more than 60 seconds. The file size must not exceed 200 MiB.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/reference.mp4">https://example.com/reference.mp4</a></para>
            /// </summary>
            [NameInMap("videoUrl")]
            [Validation(Required=false)]
            public string VideoUrl { get; set; }

        }

        /// <summary>
        /// <para>The output requirements for the replicated video. You must specify the resolution, aspect ratio, language, and subtitle toggle. You can also specify the target duration.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("parameters")]
        [Validation(Required=false)]
        public CreateViralReplicaTaskRequestParameters Parameters { get; set; }
        public class CreateViralReplicaTaskRequestParameters : TeaModel {
            /// <summary>
            /// <para>Specifies whether to add an AI watermark to the output video. Set to true to enable this feature, or set to false or omit this parameter to disable it. This feature can be enabled simultaneously with brandWatermark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("aiWatermark")]
            [Validation(Required=false)]
            public bool? AiWatermark { get; set; }

            /// <summary>
            /// <para>Specifies whether to add a brand watermark to the output video. Set to true to enable this feature, or set to false or omit this parameter to disable it. This feature can be enabled simultaneously with aiWatermark.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("brandWatermark")]
            [Validation(Required=false)]
            public bool? BrandWatermark { get; set; }

            /// <summary>
            /// <para>The target video duration in seconds. Valid values: integers from 1 to 60. If this parameter is omitted, the duration of the main reference video is rounded up to the nearest whole second.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("duration")]
            [Validation(Required=false)]
            public int? Duration { get; set; }

            /// <summary>
            /// <para>The language or dialect used in the replicated video. Valid values: zh-CN, yue, dongbei, chongqing, en, ja, ko, es, pt, id, taiwan, shaanxi, sichuan, shanghai, fr, and ar.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zh-CN</para>
            /// </summary>
            [NameInMap("language")]
            [Validation(Required=false)]
            public string Language { get; set; }

            /// <summary>
            /// <para>The resolution of the output video. Valid values: 720P and 1080P.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>720P</para>
            /// </summary>
            [NameInMap("resolution")]
            [Validation(Required=false)]
            public string Resolution { get; set; }

            /// <summary>
            /// <para>The aspect ratio of the output video. Valid values: 9:16, 16:9, 3:4, 4:3, and 1:1.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9:16</para>
            /// </summary>
            [NameInMap("size")]
            [Validation(Required=false)]
            public string Size { get; set; }

            /// <summary>
            /// <para>Specifies whether to generate subtitles. Pass a JSON boolean value. true indicates that subtitles are generated, and false indicates that subtitles are not generated.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("subtitle")]
            [Validation(Required=false)]
            public bool? Subtitle { get; set; }

        }

    }

}
