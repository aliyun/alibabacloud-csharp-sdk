// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class GeneralImageGenerationShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The task type. Select the generation method. Valid values:   </para>
        /// <list type="bullet">
        /// <item><description>text_to_image: Generates an image using only text descriptions.   </description></item>
        /// <item><description>image_to_image: Generates or edits an image based on an existing image.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>text_to_image</para>
        /// </summary>
        [NameInMap("JobType")]
        [Validation(Required=false)]
        public string JobType { get; set; }

        /// <summary>
        /// <para>The generation mode. The lite mode is faster and more cost-effective. The plus mode produces finer image effects and supports more reference images.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lite</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The number of images generated per call. Valid values: 1 to 4. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("N")]
        [Validation(Required=false)]
        public int? N { get; set; }

        /// <summary>
        /// <para>The specific operation for image generation or editing. Only one operation can be selected. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>For the general scenario:<list type="bullet">
        /// <item><description>general_generate: General generation.</description></item>
        /// <item><description>outpaint: AI outpainting.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>For the product_ecommerce scenario:<list type="bullet">
        /// <item><description>scene_generate: Scene image generation.</description></item>
        /// <item><description>product_replace: Product replacement.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>For the cloth_ecommerce scenario:<list type="bullet">
        /// <item><description>model_generate: Model image generation.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description>For both the product_ecommerce and cloth_ecommerce scenarios:<list type="bullet">
        /// <item><description>detail_generate: Detail image generation.</description></item>
        /// <item><description>selling_point_generate: Selling point image generation.</description></item>
        /// <item><description>scene_variation: Scene variation.</description></item>
        /// <item><description>subject_extract: Subject extraction.</description></item>
        /// <item><description>recolor: Recolor.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>generate_generate</para>
        /// </summary>
        [NameInMap("Operation")]
        [Validation(Required=false)]
        public string Operation { get; set; }

        /// <summary>
        /// <para>The content of the image you want to generate. Enter only one prompt, up to 5,000 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A white ceramic cup placed in a simple studio background</para>
        /// </summary>
        [NameInMap("Prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

        /// <summary>
        /// <para>Specifies whether automatic optimization is enabled for the entered prompt. When enabled, image details are completed to make the generation effect closer to the description. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("PromptExtend")]
        [Validation(Required=false)]
        public bool? PromptExtend { get; set; }

        /// <summary>
        /// <para>The aspect ratio of the image. Valid values: 1:1, 2:3, 3:2, 4:3, 3:4, 16:9, and 9:16. Default value: 1:1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1:1</para>
        /// </summary>
        [NameInMap("Ratio")]
        [Validation(Required=false)]
        public string Ratio { get; set; }

        /// <summary>
        /// <para>The URLs of the reference images. Enter publicly accessible URLs.
        /// This parameter is used only when generating images from images. It is not supported for generating images from text.
        /// The number of images that can be uploaded varies by mode: up to 3 images in lite mode, and up to 9 images in plus mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;<a href="https://example.com/referece.jpg%22%5D">https://example.com/referece.jpg&quot;]</a></para>
        /// </summary>
        [NameInMap("ReferenceUrl")]
        [Validation(Required=false)]
        public string ReferenceUrlShrink { get; set; }

        /// <summary>
        /// <para>The resolution of the output image. Valid values: 1K and 2K. Default value: 1K.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1K</para>
        /// </summary>
        [NameInMap("Resolution")]
        [Validation(Required=false)]
        public string Resolution { get; set; }

        /// <summary>
        /// <para>The scenario. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>general: General scenario.</description></item>
        /// <item><description>product_ecommerce: General product scenario.</description></item>
        /// <item><description>cloth_ecommerce: Apparel and accessories scenario.
        /// Only one scenario can be selected.</description></item>
        /// <item><description>If the task type is text_to_image, only general is supported.</description></item>
        /// <item><description>If the task type is image_to_image, general, product_ecommerce, and cloth_ecommerce are supported.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>general</para>
        /// </summary>
        [NameInMap("Scene")]
        [Validation(Required=false)]
        public string Scene { get; set; }

        /// <summary>
        /// <para>Specifies whether to add a watermark to the generated image. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("Watermark")]
        [Validation(Required=false)]
        public bool? Watermark { get; set; }

    }

}
