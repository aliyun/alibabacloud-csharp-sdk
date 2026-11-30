// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenEduAiSuite20261102.Models
{
    public class CreateEduHomeworkCorrectSubmitResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code. If the request is processed normally, the value is SUCCESS. If the request fails, the value is a specific error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The result data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateEduHomeworkCorrectSubmitResponseBodyData Data { get; set; }
        public class CreateEduHomeworkCorrectSubmitResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The clockwise rotation angle of the image, in degrees.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("angle")]
            [Validation(Required=false)]
            public long? Angle { get; set; }

            /// <summary>
            /// <para>The URL of the corrected image, which serves as the baseline for all result coordinates. If dewarp is set to false, this may be the URL of the rotated original image.</para>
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
            public List<CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResults> QuestionResults { get; set; }
            public class CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResults : TeaModel {
                /// <summary>
                /// <para>The answer points and grading results.</para>
                /// </summary>
                [NameInMap("answerResults")]
                [Validation(Required=false)]
                public List<CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsAnswerResults> AnswerResults { get; set; }
                public class CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsAnswerResults : TeaModel {
                    /// <summary>
                    /// <para>The coordinate group of the user&quot;s answer area. It generally contains four vertex coordinates, arranged in the following order: top-left, top-right, bottom-right, and bottom-left.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>[{&quot;x&quot;:411,&quot;y&quot;:257},{&quot;x&quot;:572,&quot;y&quot;:257},{&quot;x&quot;:572,&quot;y&quot;:293},{&quot;x&quot;:411,&quot;y&quot;:293}]</para>
                    /// </summary>
                    [NameInMap("answerPoints")]
                    [Validation(Required=false)]
                    public List<CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsAnswerResultsAnswerPoints> AnswerPoints { get; set; }
                    public class CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsAnswerResultsAnswerPoints : TeaModel {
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
                    public CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsAnswerResultsCheckPoint CheckPoint { get; set; }
                    public class CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsAnswerResultsCheckPoint : TeaModel {
                        /// <summary>
                        /// <para>The X-axis coordinate.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>120</para>
                        /// </summary>
                        [NameInMap("x")]
                        [Validation(Required=false)]
                        public long? X { get; set; }

                        /// <summary>
                        /// <para>The Y-axis coordinate.</para>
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
                    /// <para>2</para>
                    /// </summary>
                    [NameInMap("standardAnswer")]
                    [Validation(Required=false)]
                    public string StandardAnswer { get; set; }

                    /// <summary>
                    /// <para>The student&quot;s answer.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2</para>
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
                /// <para>The text content of the question, which can include LaTeX, line breaks, and whitespace.</para>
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
                /// <para>The coordinates of the question area, represented as a two-dimensional array. Each block contains four {x,y} points, arranged in the following order: top-left, top-right, bottom-right, and bottom-left.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[[{&quot;x&quot;:65,&quot;y&quot;:303},{&quot;x&quot;:464,&quot;y&quot;:304},{&quot;x&quot;:464,&quot;y&quot;:440},{&quot;x&quot;:64,&quot;y&quot;:440}]]</para>
                /// </summary>
                [NameInMap("questionPoints")]
                [Validation(Required=false)]
                public List<List<CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsQuestionPoints>> QuestionPoints { get; set; }
                public class CreateEduHomeworkCorrectSubmitResponseBodyDataQuestionResultsQuestionPoints : TeaModel {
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
                /// <para>Mental arithmetic</para>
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
            /// <para>The task status. The submission operation always returns running. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>running</b>: The task is running.</description></item>
            /// <item><description><b>success</b>: The task is successful.</description></item>
            /// <item><description><b>failed</b>: The task failed.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>running/ success / failed</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The unique identifier of the task, which must be included in subsequent queries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>task-20261116-abc123</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

        }

        /// <summary>
        /// <para>The error message. If the request is successful, the value is success. If the request fails, the value is the error description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID provided by the caller.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3f1c9a52-1e2b-4c77-9a30-8f2e1d4b0a11</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
