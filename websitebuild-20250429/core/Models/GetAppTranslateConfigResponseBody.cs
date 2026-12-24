// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GetAppTranslateConfigResponseBody : TeaModel {
        /// <summary>
        /// <para>The access denied details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Indicates whether retries are allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>False</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The application name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dewuApp</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ERROR-oo1</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message, which is used to replace <c>%s</c> in the <b>ErrMessage</b> response parameter.</para>
        /// <remarks>
        /// <para>If <b>ErrMessage</b> returns <b>The Value of Input Parameter %s is not valid</b> and <b>DynamicMessage</b> returns <b>DtsJobId</b>, it indicates that the <b>DtsJobId</b> request parameter is invalid.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM_ERROR</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The error arguments returned.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public GetAppTranslateConfigResponseBodyModule Module { get; set; }
        public class GetAppTranslateConfigResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The translation billing pre-check information.</para>
            /// </summary>
            [NameInMap("Billing")]
            [Validation(Required=false)]
            public GetAppTranslateConfigResponseBodyModuleBilling Billing { get; set; }
            public class GetAppTranslateConfigResponseBodyModuleBilling : TeaModel {
                /// <summary>
                /// <para>The maximum number of languages. A value of null indicates no limit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("MaxLanguageCount")]
                [Validation(Required=false)]
                public int? MaxLanguageCount { get; set; }

                /// <summary>
                /// <para>The billing mode. Valid values: None, PerLanguageInspiration, and PerToken.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PerToken</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>Specifies whether actual charges apply to newly enabled and unlocked languages in this request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("ShouldCharge")]
                [Validation(Required=false)]
                public bool? ShouldCharge { get; set; }

                /// <summary>
                /// <para>The list of unlocked or exempted language codes.</para>
                /// </summary>
                [NameInMap("UnlockedLanguages")]
                [Validation(Required=false)]
                public List<string> UnlockedLanguages { get; set; }

            }

            /// <summary>
            /// <para>The display mode of the frontend switcher. Valid values: floating, selector, and preset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>floating</para>
            /// </summary>
            [NameInMap("DisplayMode")]
            [Validation(Required=false)]
            public string DisplayMode { get; set; }

            /// <summary>
            /// <para>Indicates whether the translation feature is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("Enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The catalog of supported languages.</para>
            /// </summary>
            [NameInMap("Languages")]
            [Validation(Required=false)]
            public List<GetAppTranslateConfigResponseBodyModuleLanguages> Languages { get; set; }
            public class GetAppTranslateConfigResponseBodyModuleLanguages : TeaModel {
                /// <summary>
                /// <para>The compatible legacy codes or aliases.</para>
                /// </summary>
                [NameInMap("Aliases")]
                [Validation(Required=false)]
                public List<string> Aliases { get; set; }

                /// <summary>
                /// <para>The standard BCP-47 language code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>en-US</para>
                /// </summary>
                [NameInMap("Code")]
                [Validation(Required=false)]
                public string Code { get; set; }

                /// <summary>
                /// <para>The English name of the language.</para>
                /// 
                /// <b>Example:</b>
                /// <para>English</para>
                /// </summary>
                [NameInMap("EnglishName")]
                [Validation(Required=false)]
                public string EnglishName { get; set; }

                /// <summary>
                /// <para>Indicates whether the language is commonly used.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsCommon")]
                [Validation(Required=false)]
                public bool? IsCommon { get; set; }

                /// <summary>
                /// <para>The native name of the language.</para>
                /// 
                /// <b>Example:</b>
                /// <para>English</para>
                /// </summary>
                [NameInMap("NativeName")]
                [Validation(Required=false)]
                public string NativeName { get; set; }

                /// <summary>
                /// <para>The Chinese name of the language.</para>
                /// 
                /// <b>Example:</b>
                /// <para>英语</para>
                /// </summary>
                [NameInMap("ZhName")]
                [Validation(Required=false)]
                public string ZhName { get; set; }

            }

            /// <summary>
            /// <para>Specifies whether to skip real-time translation when a crawler user agent (UA) is matched.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("SkipBotTranslate")]
            [Validation(Required=false)]
            public bool? SkipBotTranslate { get; set; }

            /// <summary>
            /// <para>The standard code of the website source language.</para>
            /// 
            /// <b>Example:</b>
            /// <para>zh-CN</para>
            /// </summary>
            [NameInMap("SourceLanguage")]
            [Validation(Required=false)]
            public string SourceLanguage { get; set; }

            /// <summary>
            /// <para>The list of standard codes for enabled target languages.</para>
            /// </summary>
            [NameInMap("TargetLanguages")]
            [Validation(Required=false)]
            public List<string> TargetLanguages { get; set; }

            /// <summary>
            /// <para>The target DOM CSS selector when the displayMode is set to selector.</para>
            /// 
            /// <b>Example:</b>
            /// <para>#lang-switch</para>
            /// </summary>
            [NameInMap("TargetSelector")]
            [Validation(Required=false)]
            public string TargetSelector { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C6B99AC-39EC-5350-874C-204128C905E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM.ERROR</para>
        /// </summary>
        [NameInMap("RootErrorCode")]
        [Validation(Required=false)]
        public string RootErrorCode { get; set; }

        /// <summary>
        /// <para>The exception message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>System exception</para>
        /// </summary>
        [NameInMap("RootErrorMsg")]
        [Validation(Required=false)]
        public string RootErrorMsg { get; set; }

        /// <summary>
        /// <para>The reserved parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}
