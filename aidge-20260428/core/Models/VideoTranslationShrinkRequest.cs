// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aidge20260428.Models
{
    public class VideoTranslationShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The font business code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BizCode</para>
        /// </summary>
        [NameInMap("BizCode")]
        [Validation(Required=false)]
        public string BizCode { get; set; }

        /// <summary>
        /// <para>The list of translation capabilities. Valid values: speech and visual. You can select both. At least one capability must be specified. Duplicate values are not accepted.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Capabilities")]
        [Validation(Required=false)]
        public string CapabilitiesShrink { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable lip sync. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableLipSync")]
        [Validation(Required=false)]
        public bool? EnableLipSync { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the quality check for on-screen text processing. This parameter takes effect only when the Capabilities parameter includes visual and is explicitly set to true. If only speech is selected, this parameter is ignored. The system does not perform quality checks, return quality check fields, or report errors due to this parameter. Enabling the quality check may increase the waiting time. Do not enable it unless necessary. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EnableQualityCheck")]
        [Validation(Required=false)]
        public bool? EnableQualityCheck { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable speech clarity enhancement. Default value: false. This parameter takes effect only when Capabilities includes speech.</para>
        /// </summary>
        [NameInMap("EnhanceSpeechClarity")]
        [Validation(Required=false)]
        public bool? EnhanceSpeechClarity { get; set; }

        /// <summary>
        /// <para>Specifies whether to only erase on-screen text without translation. This parameter is valid only when the Capabilities parameter includes visual. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Erases only the on-screen text without translation.</description></item>
        /// <item><description>false: Translates the on-screen text.
        /// Default value: false.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("EraseOnly")]
        [Validation(Required=false)]
        public bool? EraseOnly { get; set; }

        /// <summary>
        /// <para>Specifies whether to erase brand logos. This parameter is valid only when the Capabilities parameter includes visual. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Erases brand logos.</description></item>
        /// <item><description>false: Retains brand logos.
        /// Default value: false. This parameter is independent of the EraseOnly parameter.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("RemoveLogo")]
        [Validation(Required=false)]
        public bool? RemoveLogo { get; set; }

        /// <summary>
        /// <para>The language of the original video (source language). For supported languages, see Language support.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("SourceLanguage")]
        [Validation(Required=false)]
        public string SourceLanguage { get; set; }

        /// <summary>
        /// <para>Specifies the subtitle processing mode. This parameter is valid only when the Capabilities parameter includes speech. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>erase: Erases only the original subtitles.</description></item>
        /// <item><description>replace: Replaces the original subtitles with translated subtitles. The original subtitles are erased and subtitles synchronized with the translated speech are added.</description></item>
        /// <item><description>If this parameter is not specified, the original subtitles are not processed. The original subtitles are not erased and no new subtitles are added.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>replace</para>
        /// </summary>
        [NameInMap("SubtitleMode")]
        [Validation(Required=false)]
        public string SubtitleMode { get; set; }

        /// <summary>
        /// <para>Required when the Capabilities parameter includes speech. If only visual is included and EraseOnly is set to true, this parameter is optional and is ignored if provided. Required in all other cases.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("TargetLanguage")]
        [Validation(Required=false)]
        public string TargetLanguage { get; set; }

        /// <summary>
        /// <para>The URL of the video (MP4/MOV, ≤ 200 MB).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://cdn.example.com/product-demo.mp4">https://cdn.example.com/product-demo.mp4</a></para>
        /// </summary>
        [NameInMap("VideoUrl")]
        [Validation(Required=false)]
        public string VideoUrl { get; set; }

    }

}
