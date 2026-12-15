// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AnyTrans20250707.Models
{
    public class SubmitDocTranslateTaskRequest : TeaModel {
        /// <summary>
        /// <para>The extended parameters that control the translation feature.</para>
        /// </summary>
        [NameInMap("ext")]
        [Validation(Required=false)]
        public SubmitDocTranslateTaskRequestExt Ext { get; set; }
        public class SubmitDocTranslateTaskRequestExt : TeaModel {
            /// <summary>
            /// <para>The translation behavior configuration.</para>
            /// </summary>
            [NameInMap("config")]
            [Validation(Required=false)]
            public SubmitDocTranslateTaskRequestExtConfig Config { get; set; }
            public class SubmitDocTranslateTaskRequestExtConfig : TeaModel {
                /// <summary>
                /// <para>Specifies whether to display the document translation results bilingually.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("isBilingual")]
                [Validation(Required=false)]
                public bool? IsBilingual { get; set; }

                /// <summary>
                /// <para>Specifies whether to translate images in the PDF document.</para>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("skipImgTrans")]
                [Validation(Required=false)]
                public bool? SkipImgTrans { get; set; }

            }

            /// <summary>
            /// <para>The domain style prompt, which makes the translation conform to the expression characteristics of a specific domain.</para>
            /// 
            /// <b>Example:</b>
            /// <para>This text comes from a rigorous academic paper. Please provide a translation that complies with academic standards.</para>
            /// </summary>
            [NameInMap("domainHint")]
            [Validation(Required=false)]
            public string DomainHint { get; set; }

            /// <summary>
            /// <para>The extension parameter settings (bizUserId: the user ID at the business level, used to distinguish different business users and implement user-isolated glossary intervention without mutual interference. bizType: the business scenario type or identity, used to distinguish different scenarios and implement scenario-isolated glossary intervention without mutual interference).</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;bizUserld&quot;:&quot;123456&quot;,&quot;bizType&quot;:session&quot;}</para>
            /// </summary>
            [NameInMap("paramMap")]
            [Validation(Required=false)]
            public object ParamMap { get; set; }

            /// <summary>
            /// <para>The translation terminology library.</para>
            /// </summary>
            [NameInMap("terminologies")]
            [Validation(Required=false)]
            public List<SubmitDocTranslateTaskRequestExtTerminologies> Terminologies { get; set; }
            public class SubmitDocTranslateTaskRequestExtTerminologies : TeaModel {
                /// <summary>
                /// <para>The source text.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Machine learning</para>
                /// </summary>
                [NameInMap("src")]
                [Validation(Required=false)]
                public string Src { get; set; }

                /// <summary>
                /// <para>The translated text after intervention.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ML</para>
                /// </summary>
                [NameInMap("tgt")]
                [Validation(Required=false)]
                public string Tgt { get; set; }

            }

            /// <summary>
            /// <para>The custom pass-through data defined by the user. The translation service does not process the data and returns it as is. This is used for scenarios such as instrumentation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;traceId&quot;:&quot;trace_123456&quot;}</para>
            /// </summary>
            [NameInMap("trackingData")]
            [Validation(Required=false)]
            public string TrackingData { get; set; }

        }

        /// <summary>
        /// <para>The translation format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>text</para>
        /// </summary>
        [NameInMap("format")]
        [Validation(Required=false)]
        public string Format { get; set; }

        /// <summary>
        /// <para>The translation model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mt-flash</para>
        /// </summary>
        [NameInMap("scene")]
        [Validation(Required=false)]
        public string Scene { get; set; }

        /// <summary>
        /// <para>The source language.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("sourceLanguage")]
        [Validation(Required=false)]
        public string SourceLanguage { get; set; }

        /// <summary>
        /// <para>The target language.</para>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("targetLanguage")]
        [Validation(Required=false)]
        public string TargetLanguage { get; set; }

        /// <summary>
        /// <para>The URL of the file to be translated.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://xxx-hangzhou.aliyuncs.com/docs/tmp/%E6%A0%B7%E4%BE%8B_%E6%97%A0%E5%9B%BE.pdf">https://xxx-hangzhou.aliyuncs.com/docs/tmp/%E6%A0%B7%E4%BE%8B_%E6%97%A0%E5%9B%BE.pdf</a></para>
        /// </summary>
        [NameInMap("text")]
        [Validation(Required=false)]
        public string Text { get; set; }

        /// <summary>
        /// <para>The ID of the Model Studio workspace used for the current request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>llm-kqtrcpdee4xm29xc</para>
        /// </summary>
        [NameInMap("workspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
