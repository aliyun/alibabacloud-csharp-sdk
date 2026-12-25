// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class ImageTranslationPlusAsyncRequest : TeaModel {
        /// <summary>
        /// <para>The business order ID of the caller. This ID is recorded when the task is accepted and returned as is when you query the asynchronous task results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order-20260928-001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The custom translation style prompt, which includes the translation domain, tone, expression style, and terminology preferences. This parameter is optional. The prompt must be in English and contain no more than 200 words.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DomainHint</para>
        /// </summary>
        [NameInMap("DomainHint")]
        [Validation(Required=false)]
        public string DomainHint { get; set; }

        /// <summary>
        /// <para>The ID of the intervention glossary. You must create the glossary in the console and provide its ID. If this parameter is left empty, the translation results are not modified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>glossary_1</para>
        /// </summary>
        [NameInMap("Glossary")]
        [Validation(Required=false)]
        public string Glossary { get; set; }

        /// <summary>
        /// <para>• Image URL: The URL must be publicly accessible.<br>• Format: PNG, JPEG, JPG, BMP, or WebP.<br>• Pixels: The aspect ratio must be less than or equal to 10, and the length of a single side must be between 15 pixels and 8,000 pixels.<br>• File size: The original file size must be less than or equal to 10 MB.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.com/image.jpg">https://example.com/image.jpg</a></para>
        /// </summary>
        [NameInMap("ImageUrl")]
        [Validation(Required=false)]
        public string ImageUrl { get; set; }

        /// <summary>
        /// <para>Specifies whether to translate the text on the subject of the image. Default value: false. If you set this parameter to false, subject information such as the product name is protected from being translated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("IncludingProductArea")]
        [Validation(Required=false)]
        public bool? IncludingProductArea { get; set; }

        /// <summary>
        /// <para>The source language code. Automatic detection is supported when this parameter is set to auto. For supported language pairs, see the sections below.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("SourceLanguage")]
        [Validation(Required=false)]
        public string SourceLanguage { get; set; }

        /// <summary>
        /// <para>The target language code. For supported language pairs, see the section below.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("TargetLanguage")]
        [Validation(Required=false)]
        public string TargetLanguage { get; set; }

        /// <summary>
        /// <para>Specifies whether to translate the brand names in the image. Default value: false, which indicates that brand names are not translated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("TranslatingBrandInTheProduct")]
        [Validation(Required=false)]
        public bool? TranslatingBrandInTheProduct { get; set; }

        /// <summary>
        /// <para>Specifies whether to return layout information such as the position, font, and color of the text. If you set this parameter to true, layer information is returned, and you can connect to an image editor for secondary editing. Default value: false. If you set this parameter to true, the response additionally returns the editor protocol Data.GenFiles, which includes the source image SrcImage, editor details EditInfo, and translation results ResultList. For complete fields, refer to the image translation editor protocol.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UseImageEditor")]
        [Validation(Required=false)]
        public bool? UseImageEditor { get; set; }

    }

}
