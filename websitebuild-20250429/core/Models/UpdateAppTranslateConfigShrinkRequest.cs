// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class UpdateAppTranslateConfigShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The business ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20250731233102000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The display mode of the frontend switcher. Valid values: floating (default), selector, and preset.</para>
        /// 
        /// <b>Example:</b>
        /// <para>floating</para>
        /// </summary>
        [NameInMap("DisplayMode")]
        [Validation(Required=false)]
        public string DisplayMode { get; set; }

        /// <summary>
        /// <para>Specifies whether the translation feature is enabled.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to skip real-time translation when a crawler user agent is detected. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SkipBotTranslate")]
        [Validation(Required=false)]
        public bool? SkipBotTranslate { get; set; }

        /// <summary>
        /// <para>The standard code of the website source language, such as zh-CN. This parameter is required when translation is enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("SourceLanguage")]
        [Validation(Required=false)]
        public string SourceLanguage { get; set; }

        /// <summary>
        /// <para>The list of standard codes for enabled target languages. This parameter is required when translation is enabled and must contain at least one item.</para>
        /// </summary>
        [NameInMap("TargetLanguages")]
        [Validation(Required=false)]
        public string TargetLanguagesShrink { get; set; }

        /// <summary>
        /// <para>The target DOM CSS selector when displayMode is set to selector.</para>
        /// 
        /// <b>Example:</b>
        /// <para>#lang-switch</para>
        /// </summary>
        [NameInMap("TargetSelector")]
        [Validation(Required=false)]
        public string TargetSelector { get; set; }

    }

}
