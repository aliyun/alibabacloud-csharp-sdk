// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AnyTrans20250707.Models
{
    public class BatchTranslateResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public BatchTranslateResponseBodyData Data { get; set; }
        public class BatchTranslateResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The batch translation results.</para>
            /// </summary>
            [NameInMap("translationList")]
            [Validation(Required=false)]
            public List<BatchTranslateResponseBodyDataTranslationList> TranslationList { get; set; }
            public class BatchTranslateResponseBodyDataTranslationList : TeaModel {
                /// <summary>
                /// <para>The response status code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>200</para>
                /// </summary>
                [NameInMap("code")]
                [Validation(Required=false)]
                public long? Code { get; set; }

                /// <summary>
                /// <para>The automatically detected source language code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>zh</para>
                /// </summary>
                [NameInMap("detectedLang")]
                [Validation(Required=false)]
                public string DetectedLang { get; set; }

                /// <summary>
                /// <para>The index of the translation result.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("index")]
                [Validation(Required=false)]
                public string Index { get; set; }

                /// <summary>
                /// <para>The response message.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OK</para>
                /// </summary>
                [NameInMap("message")]
                [Validation(Required=false)]
                public string Message { get; set; }

                /// <summary>
                /// <para>The translation result corresponding to the index.</para>
                /// 
                /// <b>Example:</b>
                /// <para>What will the weather be like tomorrow?</para>
                /// </summary>
                [NameInMap("translation")]
                [Validation(Required=false)]
                public string Translation { get; set; }

                /// <summary>
                /// <para>The token usage.</para>
                /// </summary>
                [NameInMap("usage")]
                [Validation(Required=false)]
                public BatchTranslateResponseBodyDataTranslationListUsage Usage { get; set; }
                public class BatchTranslateResponseBodyDataTranslationListUsage : TeaModel {
                    /// <summary>
                    /// <para>The number of input tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>53</para>
                    /// </summary>
                    [NameInMap("inputTokens")]
                    [Validation(Required=false)]
                    public long? InputTokens { get; set; }

                    /// <summary>
                    /// <para>The number of output tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>8</para>
                    /// </summary>
                    [NameInMap("outputTokens")]
                    [Validation(Required=false)]
                    public long? OutputTokens { get; set; }

                    /// <summary>
                    /// <para>The total number of tokens.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>61</para>
                    /// </summary>
                    [NameInMap("totalTokens")]
                    [Validation(Required=false)]
                    public long? TotalTokens { get; set; }

                }

            }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public string HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID used to trace the API call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3BE338D3-16B1-513F-8DD2-57C8528DEAAA</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
