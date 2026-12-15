// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AnyTrans20250707.Models
{
    public class TermEditRequest : TeaModel {
        /// <summary>
        /// <para>The operation type.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ADD</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The extended parameters.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("ext")]
        [Validation(Required=false)]
        public TermEditRequestExt Ext { get; set; }
        public class TermEditRequestExt : TeaModel {
            /// <summary>
            /// <para>The extension parameter settings. bizUserId: the user ID at the business level, used to distinguish different business users and implement user-isolated glossary intervention without mutual interference. bizType: the business scenario type or identity, used to distinguish different scenarios and implement scenario-isolated glossary intervention without mutual interference.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;bizUserld&quot;:&quot;123456&quot;,&quot;bizType&quot;:session&quot;}</para>
            /// </summary>
            [NameInMap("paramMap")]
            [Validation(Required=false)]
            public object ParamMap { get; set; }

            /// <summary>
            /// <para>The list of intervention terms.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("terms")]
            [Validation(Required=false)]
            public List<TermEditRequestExtTerms> Terms { get; set; }
            public class TermEditRequestExtTerms : TeaModel {
                /// <summary>
                /// <para>The source text.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>large model</para>
                /// </summary>
                [NameInMap("src")]
                [Validation(Required=false)]
                public string Src { get; set; }

                /// <summary>
                /// <para>The ID of the intervention term.</para>
                /// 
                /// <b>Example:</b>
                /// <para>92669964</para>
                /// </summary>
                [NameInMap("termId")]
                [Validation(Required=false)]
                public string TermId { get; set; }

                /// <summary>
                /// <para>The translated text after intervention.</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>LLM</para>
                /// </summary>
                [NameInMap("tgt")]
                [Validation(Required=false)]
                public string Tgt { get; set; }

            }

        }

        /// <summary>
        /// <para>The model type.</para>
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
        /// <para>en</para>
        /// </summary>
        [NameInMap("sourceLanguage")]
        [Validation(Required=false)]
        public string SourceLanguage { get; set; }

        /// <summary>
        /// <para>The target language.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("targetLanguage")]
        [Validation(Required=false)]
        public string TargetLanguage { get; set; }

        /// <summary>
        /// <para>The ID of the Model Studio workspace used for the current request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>llm-kqtrcpdee4xm29xx</para>
        /// </summary>
        [NameInMap("workspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
