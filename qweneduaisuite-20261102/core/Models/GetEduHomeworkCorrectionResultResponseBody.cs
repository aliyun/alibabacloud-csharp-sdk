// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenEduAiSuite20261102.Models
{
    public class GetEduHomeworkCorrectionResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code. A value of SUCCESS indicates normal processing. A specific error code indicates a failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The business data. This field is usually empty when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;requestId&quot;: &quot;3f1c9a52-1e2b-4c77-9a30-8f2e1d4b0a11&quot;,
        ///   &quot;code&quot;: &quot;SUCCESS&quot;,
        ///   &quot;message&quot;: &quot;success&quot;,
        ///   &quot;data&quot;: {
        ///     &quot;taskId&quot;: &quot;5a77ddee890c4f3abfe95319628d45f6&quot;,
        ///     &quot;status&quot;: &quot;running&quot;,
        ///     &quot;dewarpUrl&quot;: &quot;<a href="https://cdn.example.com/dewarp/0aa71449.jpg?Expires=1789999999&Signature=">https://cdn.example.com/dewarp/0aa71449.jpg?Expires=1789999999&amp;Signature=</a>...&quot;,
        ///     &quot;angle&quot;: 0,
        ///     &quot;questionResults&quot;: [
        ///       {
        ///         &quot;questionId&quot;: &quot;bf880a1500573dc39d7ad16900e6008b&quot;,
        ///         &quot;questionType&quot;: &quot;Fill-in-the-blank question&quot;,
        ///         &quot;questionContent&quot;: &quot;Calculate and fill in the blanks: 350+1=( ), 2800+30=( ).&quot;,
        ///         &quot;finish&quot;: true,
        ///         &quot;questionPoints&quot;: [
        ///           [
        ///             { &quot;x&quot;: 65, &quot;y&quot;: 303 },
        ///             { &quot;x&quot;: 464, &quot;y&quot;: 304 },
        ///             { &quot;x&quot;: 464, &quot;y&quot;: 440 },
        ///             { &quot;x&quot;: 64, &quot;y&quot;: 440 }
        ///           ]
        ///         ],
        ///         &quot;answerResults&quot;: [
        ///           {
        ///             &quot;answerPoints&quot;: [
        ///               { &quot;x&quot;: 300, &quot;y&quot;: 330 },
        ///               { &quot;x&quot;: 450, &quot;y&quot;: 330 },
        ///               { &quot;x&quot;: 450, &quot;y&quot;: 400 },
        ///               { &quot;x&quot;: 300, &quot;y&quot;: 400 }
        ///             ],
        ///             &quot;userAnswer&quot;: &quot;351&quot;,
        ///             &quot;standardAnswer&quot;: &quot;351&quot;,
        ///             &quot;checkResult&quot;: &quot;true&quot;,
        ///             &quot;checkPoint&quot;: { &quot;x&quot;: 425, &quot;y&quot;: 350 }
        ///           },
        ///           {
        ///             &quot;answerPoints&quot;: [
        ///               { &quot;x&quot;: 300, &quot;y&quot;: 330 },
        ///               { &quot;x&quot;: 450, &quot;y&quot;: 330 },
        ///               { &quot;x&quot;: 450, &quot;y&quot;: 400 },
        ///               { &quot;x&quot;: 300, &quot;y&quot;: 400 }
        ///             ],
        ///             &quot;userAnswer&quot;: &quot;283&quot;,
        ///             &quot;standardAnswer&quot;: &quot;2830&quot;,
        ///             &quot;checkResult&quot;: &quot;false&quot;,
        ///             &quot;checkPoint&quot;: { &quot;x&quot;: 425, &quot;y&quot;: 390 }
        ///           }
        ///         ],
        ///         &quot;solution&quot;: &quot;350+1=351; 2800+30=2830.&quot;
        ///       },
        ///       {
        ///         &quot;questionId&quot;: &quot;9f1cad5bc12b34a69eec437060235b35&quot;,
        ///         &quot;finish&quot;: false,
        ///         &quot;questionPoints&quot;: [
        ///           [
        ///             { &quot;x&quot;: 66, &quot;y&quot;: 740 },
        ///             { &quot;x&quot;: 465, &quot;y&quot;: 741 },
        ///             { &quot;x&quot;: 465, &quot;y&quot;: 870 },
        ///             { &quot;x&quot;: 65, &quot;y&quot;: 870 }
        ///           ]
        ///         ]
        ///       }
        ///     ]
        ///   }
        /// }</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetEduHomeworkCorrectionResultResponseBodyData Data { get; set; }
        public class GetEduHomeworkCorrectionResultResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The image rotation angle in the clockwise direction, in degrees.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("angle")]
            [Validation(Required=false)]
            public long? Angle { get; set; }

            /// <summary>
            /// <para>The URL of the corrected image, which serves as the baseline for all result coordinates. If dewarp is set to false, this may be the rotated original image.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example.com/dewarp.jpg">https://example.com/dewarp.jpg</a></para>
            /// </summary>
            [NameInMap("dewarpUrl")]
            [Validation(Required=false)]
            public string DewarpUrl { get; set; }

            /// <summary>
            /// <para>The question recognition and grading results.</para>
            /// </summary>
            [NameInMap("questionResults")]
            [Validation(Required=false)]
            public List<GetEduHomeworkCorrectionResultResponseBodyDataQuestionResults> QuestionResults { get; set; }
            public class GetEduHomeworkCorrectionResultResponseBodyDataQuestionResults : TeaModel {
                /// <summary>
                /// <para>The answer points and grading results.</para>
                /// </summary>
                [NameInMap("answerResults")]
                [Validation(Required=false)]
                public List<GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsAnswerResults> AnswerResults { get; set; }
                public class GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsAnswerResults : TeaModel {
                    /// <summary>
                    /// <para>The coordinate group of the user answer area. It generally contains four vertex coordinates, arranged in the order of top-left, top-right, bottom-right, and bottom-left.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[{&quot;x&quot;:411,&quot;y&quot;:257},{&quot;x&quot;:572,&quot;y&quot;:257},{&quot;x&quot;:572,&quot;y&quot;:293},{&quot;x&quot;:411,&quot;y&quot;:293}]</para>
                    /// </summary>
                    [NameInMap("answerPoints")]
                    [Validation(Required=false)]
                    public List<GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsAnswerResultsAnswerPoints> AnswerPoints { get; set; }
                    public class GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsAnswerResultsAnswerPoints : TeaModel {
                        /// <summary>
                        /// <para>The X-axis coordinate value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>120</para>
                        /// </summary>
                        [NameInMap("x")]
                        [Validation(Required=false)]
                        public long? X { get; set; }

                        /// <summary>
                        /// <para>The Y-axis coordinate value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>980</para>
                        /// </summary>
                        [NameInMap("y")]
                        [Validation(Required=false)]
                        public long? Y { get; set; }

                    }

                    /// <summary>
                    /// <para>The coordinates of the grading mark point.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{ &quot;x&quot;: 316, &quot;y&quot;: 267 }</para>
                    /// </summary>
                    [NameInMap("checkPoint")]
                    [Validation(Required=false)]
                    public GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsAnswerResultsCheckPoint CheckPoint { get; set; }
                    public class GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsAnswerResultsCheckPoint : TeaModel {
                        /// <summary>
                        /// <para>The X-axis coordinate value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>120</para>
                        /// </summary>
                        [NameInMap("x")]
                        [Validation(Required=false)]
                        public long? X { get; set; }

                        /// <summary>
                        /// <para>The Y-axis coordinate value.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>980</para>
                        /// </summary>
                        [NameInMap("y")]
                        [Validation(Required=false)]
                        public long? Y { get; set; }

                    }

                    /// <summary>
                    /// <para>The grading result. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>true</b>: Correct.</description></item>
                    /// <item><description><b>false</b>: Incorrect.</description></item>
                    /// <item><description><b>unknown</b>: Unable to determine.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("checkResult")]
                    [Validation(Required=false)]
                    public string CheckResult { get; set; }

                    /// <summary>
                    /// <para>The ground truth.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>120</para>
                    /// </summary>
                    [NameInMap("standardAnswer")]
                    [Validation(Required=false)]
                    public string StandardAnswer { get; set; }

                    /// <summary>
                    /// <para>The student answer.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>980</para>
                    /// </summary>
                    [NameInMap("userAnswer")]
                    [Validation(Required=false)]
                    public string UserAnswer { get; set; }

                }

                /// <summary>
                /// <para>Specifies whether the task is completed. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: The task is completed.</description></item>
                /// <item><description><b>false</b>: The task is not completed.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("finish")]
                [Validation(Required=false)]
                public bool? Finish { get; set; }

                /// <summary>
                /// <para>The question content text, which can include LaTeX, line breaks, and whitespace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Calculate and fill in the blanks: 350+1=( ), 2800+30=( )</para>
                /// </summary>
                [NameInMap("questionContent")]
                [Validation(Required=false)]
                public string QuestionContent { get; set; }

                /// <summary>
                /// <para>The question ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>9f1cad5bc12b34a69eec437060235b35</para>
                /// </summary>
                [NameInMap("questionId")]
                [Validation(Required=false)]
                public string QuestionId { get; set; }

                /// <summary>
                /// <para>The coordinate group of the question area. It generally contains four vertex coordinates, arranged in the order of top-left, top-right, bottom-right, and bottom-left.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[[{&quot;x&quot;:65,&quot;y&quot;:303},{&quot;x&quot;:464,&quot;y&quot;:304},{&quot;x&quot;:464,&quot;y&quot;:440},{&quot;x&quot;:64,&quot;y&quot;:440}]]</para>
                /// </summary>
                [NameInMap("questionPoints")]
                [Validation(Required=false)]
                public List<List<GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsQuestionPoints>> QuestionPoints { get; set; }
                public class GetEduHomeworkCorrectionResultResponseBodyDataQuestionResultsQuestionPoints : TeaModel {
                    /// <summary>
                    /// <para>The X-axis coordinate value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>120</para>
                    /// </summary>
                    [NameInMap("x")]
                    [Validation(Required=false)]
                    public long? X { get; set; }

                    /// <summary>
                    /// <para>The Y-axis coordinate value.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>980</para>
                    /// </summary>
                    [NameInMap("y")]
                    [Validation(Required=false)]
                    public long? Y { get; set; }

                }

                /// <summary>
                /// <para>The question type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Multiple-choice question</para>
                /// </summary>
                [NameInMap("questionType")]
                [Validation(Required=false)]
                public string QuestionType { get; set; }

                /// <summary>
                /// <para>The question analysis and solution.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Question analysis and solution</para>
                /// </summary>
                [NameInMap("solution")]
                [Validation(Required=false)]
                public string Solution { get; set; }

            }

            /// <summary>
            /// <para>The task status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>running</b>: The task is running.</description></item>
            /// <item><description><b>success</b>: The task is successful.</description></item>
            /// <item><description><b>failed</b>: The task failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>running / success / failed</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The unique identifier of the task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task-20261116-abc123</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The token usage, returned after the task is completed.</para>
            /// </summary>
            [NameInMap("usage")]
            [Validation(Required=false)]
            public GetEduHomeworkCorrectionResultResponseBodyDataUsage Usage { get; set; }
            public class GetEduHomeworkCorrectionResultResponseBodyDataUsage : TeaModel {
                /// <summary>
                /// <para>The number of output tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("completionTokens")]
                [Validation(Required=false)]
                public int? CompletionTokens { get; set; }

                /// <summary>
                /// <para>The number of input tokens.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// </summary>
                [NameInMap("promptTokens")]
                [Validation(Required=false)]
                public int? PromptTokens { get; set; }

            }

        }

        /// <summary>
        /// <para>The error message. A value of success indicates a successful request. An error description indicates a failed request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which can be used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3f1c9a52-1e2b-4c77-9a30-8f2e1d4b0a11</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
