// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class TextModerationPlusResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The moderation result data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public TextModerationPlusResponseBodyData Data { get; set; }
        public class TextModerationPlusResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The AccountId parameter specified in the request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789</para>
            /// </summary>
            [NameInMap("AccountId")]
            [Validation(Required=false)]
            public string AccountId { get; set; }

            /// <summary>
            /// <para>The suggestion.</para>
            /// </summary>
            [NameInMap("Advice")]
            [Validation(Required=false)]
            public List<TextModerationPlusResponseBodyDataAdvice> Advice { get; set; }
            public class TextModerationPlusResponseBodyDataAdvice : TeaModel {
                /// <summary>
                /// <para>The answer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>This is a sample answer</para>
                /// </summary>
                [NameInMap("Answer")]
                [Validation(Required=false)]
                public string Answer { get; set; }

                /// <summary>
                /// <para>The matched label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>inappropriate_profanity</para>
                /// </summary>
                [NameInMap("HitLabel")]
                [Validation(Required=false)]
                public string HitLabel { get; set; }

                /// <summary>
                /// <para>The name of the matched library.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample keyword dictionary</para>
                /// </summary>
                [NameInMap("HitLibName")]
                [Validation(Required=false)]
                public string HitLibName { get; set; }

            }

            /// <summary>
            /// <para>The attack level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>none</para>
            /// </summary>
            [NameInMap("AttackLevel")]
            [Validation(Required=false)]
            public string AttackLevel { get; set; }

            /// <summary>
            /// <para>The prompt attack detection result.</para>
            /// </summary>
            [NameInMap("AttackResult")]
            [Validation(Required=false)]
            public List<TextModerationPlusResponseBodyDataAttackResult> AttackResult { get; set; }
            public class TextModerationPlusResponseBodyDataAttackResult : TeaModel {
                /// <summary>
                /// <para>The attack level.</para>
                /// 
                /// <b>Example:</b>
                /// <para>none</para>
                /// </summary>
                [NameInMap("AttackLevel")]
                [Validation(Required=false)]
                public string AttackLevel { get; set; }

                /// <summary>
                /// <para>The confidence score.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("Confidence")]
                [Validation(Required=false)]
                public float? Confidence { get; set; }

                /// <summary>
                /// <para>The description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>safe</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>safe</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

            }

            /// <summary>
            /// <para>The data ID of the moderated object.</para>
            /// <remarks>
            /// <para>If dataId is specified in the request parameters, the corresponding data ID is returned here.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>text1234</para>
            /// </summary>
            [NameInMap("DataId")]
            [Validation(Required=false)]
            public string DataId { get; set; }

            /// <summary>
            /// <para>The detected language.</para>
            /// 
            /// <b>Example:</b>
            /// <para>en</para>
            /// </summary>
            [NameInMap("DetectedLanguage")]
            [Validation(Required=false)]
            public string DetectedLanguage { get; set; }

            /// <summary>
            /// <para>The auxiliary reference information for the text.</para>
            /// </summary>
            [NameInMap("Ext")]
            [Validation(Required=false)]
            public TextModerationPlusResponseBodyDataExt Ext { get; set; }
            public class TextModerationPlusResponseBodyDataExt : TeaModel {
                /// <summary>
                /// <para>The output content of the large language model.</para>
                /// </summary>
                [NameInMap("LlmContent")]
                [Validation(Required=false)]
                public TextModerationPlusResponseBodyDataExtLlmContent LlmContent { get; set; }
                public class TextModerationPlusResponseBodyDataExtLlmContent : TeaModel {
                    /// <summary>
                    /// <para>The output content.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Normal. The text contains no risky content</para>
                    /// </summary>
                    [NameInMap("OutputText")]
                    [Validation(Required=false)]
                    public string OutputText { get; set; }

                }

            }

            /// <summary>
            /// <para>The ID of the manual moderation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>xxxxx-xxxxx</para>
            /// </summary>
            [NameInMap("ManualTaskId")]
            [Validation(Required=false)]
            public string ManualTaskId { get; set; }

            /// <summary>
            /// <para>The result.</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public List<TextModerationPlusResponseBodyDataResult> Result { get; set; }
            public class TextModerationPlusResponseBodyDataResult : TeaModel {
                /// <summary>
                /// <para>The confidence score. Valid values: 0 to 100. The score is accurate to two decimal places.</para>
                /// 
                /// <b>Example:</b>
                /// <para>81.22</para>
                /// </summary>
                [NameInMap("Confidence")]
                [Validation(Required=false)]
                public float? Confidence { get; set; }

                /// <summary>
                /// <para>The custom keyword matches.</para>
                /// </summary>
                [NameInMap("CustomizedHit")]
                [Validation(Required=false)]
                public List<TextModerationPlusResponseBodyDataResultCustomizedHit> CustomizedHit { get; set; }
                public class TextModerationPlusResponseBodyDataResultCustomizedHit : TeaModel {
                    /// <summary>
                    /// <para>The matched keywords, separated by commas.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Custom keywords</para>
                    /// </summary>
                    [NameInMap("KeyWords")]
                    [Validation(Required=false)]
                    public string KeyWords { get; set; }

                    /// <summary>
                    /// <para>The name of the library.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Test dictionary</para>
                    /// </summary>
                    [NameInMap("LibName")]
                    [Validation(Required=false)]
                    public string LibName { get; set; }

                }

                /// <summary>
                /// <para>The label description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>No risk detected</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>porn</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The position information of risk words.</para>
                /// </summary>
                [NameInMap("RiskPositions")]
                [Validation(Required=false)]
                public List<TextModerationPlusResponseBodyDataResultRiskPositions> RiskPositions { get; set; }
                public class TextModerationPlusResponseBodyDataResultRiskPositions : TeaModel {
                    /// <summary>
                    /// <para>The end position of the sensitive word.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>6</para>
                    /// </summary>
                    [NameInMap("EndPos")]
                    [Validation(Required=false)]
                    public int? EndPos { get; set; }

                    /// <summary>
                    /// <para>The violating keyword.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Word A</para>
                    /// </summary>
                    [NameInMap("RiskWord")]
                    [Validation(Required=false)]
                    public string RiskWord { get; set; }

                    /// <summary>
                    /// <para>The start position of the sensitive word.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>4</para>
                    /// </summary>
                    [NameInMap("StartPos")]
                    [Validation(Required=false)]
                    public int? StartPos { get; set; }

                }

                /// <summary>
                /// <para>The matched risk keywords.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Word A, Word B</para>
                /// </summary>
                [NameInMap("RiskWords")]
                [Validation(Required=false)]
                public string RiskWords { get; set; }

            }

            /// <summary>
            /// <para>The risk level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>high</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The score.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Score")]
            [Validation(Required=false)]
            public float? Score { get; set; }

            /// <summary>
            /// <para>The sensitivity level.</para>
            /// 
            /// <b>Example:</b>
            /// <para>S0</para>
            /// </summary>
            [NameInMap("SensitiveLevel")]
            [Validation(Required=false)]
            public string SensitiveLevel { get; set; }

            /// <summary>
            /// <para>The sensitive data detection result.</para>
            /// </summary>
            [NameInMap("SensitiveResult")]
            [Validation(Required=false)]
            public List<TextModerationPlusResponseBodyDataSensitiveResult> SensitiveResult { get; set; }
            public class TextModerationPlusResponseBodyDataSensitiveResult : TeaModel {
                /// <summary>
                /// <para>The description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Province</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The label.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234</para>
                /// </summary>
                [NameInMap("Label")]
                [Validation(Required=false)]
                public string Label { get; set; }

                /// <summary>
                /// <para>The list of sensitive data.</para>
                /// </summary>
                [NameInMap("SensitiveData")]
                [Validation(Required=false)]
                public List<string> SensitiveData { get; set; }

                /// <summary>
                /// <para>The sensitivity level.</para>
                /// 
                /// <b>Example:</b>
                /// <para>S1</para>
                /// </summary>
                [NameInMap("SensitiveLevel")]
                [Validation(Required=false)]
                public string SensitiveLevel { get; set; }

            }

            /// <summary>
            /// <para>The translated content.</para>
            /// 
            /// <b>Example:</b>
            /// <para>hello</para>
            /// </summary>
            [NameInMap("TranslatedContent")]
            [Validation(Required=false)]
            public string TranslatedContent { get; set; }

        }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAA-BBBB-CCCCC-DDDD-EEEEEEEE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
