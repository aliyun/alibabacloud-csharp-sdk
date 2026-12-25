// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class ListingImagesGenerationShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether the first image has a white background. This parameter takes effect only when the suite type is mainImage and no reference images are provided. If set to true, the first image is generated with a white background. If reference images are provided, this parameter does not take effect. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("FirstImageWhiteBackground")]
        [Validation(Required=false)]
        public bool? FirstImageWhiteBackground { get; set; }

        /// <summary>
        /// <para>The product image URLs. Supports multiple specifications or angles for the same product. The lite mode supports up to 2 images, and the plus mode supports up to 5 images. We recommend using white-background images. The URLs must be publicly accessible over HTTP or HTTPS. Supported formats: JPG, JPEG, PNG, BMP, and WEBP. Resolution: 256 to 2,049 pixels per side. Maximum file size: 10 MB.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;<a href="https://example.com/product.png%22%5D">https://example.com/product.png&quot;]</a></para>
        /// </summary>
        [NameInMap("ImageUrl")]
        [Validation(Required=false)]
        public string ImageUrlShrink { get; set; }

        /// <summary>
        /// <para>The generation mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>plus: The only supported value.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lite</para>
        /// </summary>
        [NameInMap("Mode")]
        [Validation(Required=false)]
        public string Mode { get; set; }

        /// <summary>
        /// <para>The product description. The length is 1 to 2,000 characters. It can include materials, specifications, usage, and actual selling points, which are used to generate the suite content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ergonomic office chair with adjustable lumbar support</para>
        /// </summary>
        [NameInMap("ProductDescription")]
        [Validation(Required=false)]
        public string ProductDescription { get; set; }

        /// <summary>
        /// <para>The product title. The length is 1 to 200 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ergonomic Office Chair</para>
        /// </summary>
        [NameInMap("ProductTitle")]
        [Validation(Required=false)]
        public string ProductTitle { get; set; }

        /// <summary>
        /// <para>The aspect ratio. Valid values: 1:1, 2:3, 3:2, 3:4, 4:3, 9:16, and 16:9. This parameter takes effect only for main images and detail images. Both A+ types use fixed sizes, so this parameter does not take effect for A+ images. Default value: 1:1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1:1</para>
        /// </summary>
        [NameInMap("Ratio")]
        [Validation(Required=false)]
        public string Ratio { get; set; }

        /// <summary>
        /// <para>The layout reference images for each page. If specified, the number of images must equal RequestedImageCount, and the images correspond to each page in array order. Currently, this parameter references the structural layout, while the overall style is provided by separate style text. Upload as many images as you need to generate. Maximum number of images: 8.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;<a href="https://example.com/reference.png%22%5D">https://example.com/reference.png&quot;]</a></para>
        /// </summary>
        [NameInMap("ReferenceImageUrl")]
        [Validation(Required=false)]
        public string ReferenceImageUrlShrink { get; set; }

        /// <summary>
        /// <para>The number of images to generate. When no reference images are provided, the valid values are integers from 4 to 8. Default value: 6.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("RequestedImageCount")]
        [Validation(Required=false)]
        public int? RequestedImageCount { get; set; }

        /// <summary>
        /// <para>The resolution. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1K: 1K resolution.</description></item>
        /// <item><description>2K: 2K resolution.
        /// This parameter is required for non-A+ suites. It does not take effect when SuiteType is set to aplus or aplusProWeb.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1K</para>
        /// </summary>
        [NameInMap("Resolution")]
        [Validation(Required=false)]
        public string Resolution { get; set; }

        /// <summary>
        /// <para>The suite image type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>mainImage: Main image.</description></item>
        /// <item><description>detailImage: Detail image.</description></item>
        /// <item><description>aplus: Standard A+ image.</description></item>
        /// <item><description>aplusProWeb: Premium A+ image for web.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mainImage</para>
        /// </summary>
        [NameInMap("SuiteType")]
        [Validation(Required=false)]
        public string SuiteType { get; set; }

        /// <summary>
        /// <para>The target language code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>zh: Chinese.</description></item>
        /// <item><description>en: English.</description></item>
        /// <item><description>de: German.</description></item>
        /// <item><description>fr: French.</description></item>
        /// <item><description>ru: Russian.</description></item>
        /// <item><description>it: Italian.</description></item>
        /// <item><description>es: Spanish.</description></item>
        /// <item><description>ko: Korean.</description></item>
        /// <item><description>th: Thai.</description></item>
        /// <item><description>pt: Portuguese.</description></item>
        /// <item><description>ms: Malay.</description></item>
        /// <item><description>nl: Dutch.</description></item>
        /// <item><description>pl: Polish.</description></item>
        /// <item><description>sv: Swedish.</description></item>
        /// <item><description>tr: Turkish.</description></item>
        /// <item><description>ja: Japanese.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("TargetLanguage")]
        [Validation(Required=false)]
        public string TargetLanguage { get; set; }

    }

}
