// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class StartAIDiffAnalysisRequest : TeaModel {
        /// <summary>
        /// <para>The task1 parameters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>task1 parameters</para>
        /// </summary>
        [NameInMap("task1")]
        [Validation(Required=false)]
        public StartAIDiffAnalysisRequestTask1 Task1 { get; set; }
        public class StartAIDiffAnalysisRequestTask1 : TeaModel {
            /// <summary>
            /// <para>The AI analysis ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16896fa8-37f6-4c70-bb32-67fa9817d426</para>
            /// </summary>
            [NameInMap("analysisId")]
            [Validation(Required=false)]
            public string AnalysisId { get; set; }

            /// <summary>
            /// <para>The process IDs of the AI job. You can specify multiple IDs separated by commas.</para>
            /// </summary>
            [NameInMap("pids")]
            [Validation(Required=false)]
            public List<string> Pids { get; set; }

            /// <summary>
            /// <para>The end time of the step, calculated based on the selected step number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4660551334179.955</para>
            /// </summary>
            [NameInMap("step_end")]
            [Validation(Required=false)]
            public float? StepEnd { get; set; }

            /// <summary>
            /// <para>The start time of the step, calculated based on the selected step number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4660550379415.497</para>
            /// </summary>
            [NameInMap("step_start")]
            [Validation(Required=false)]
            public float? StepStart { get; set; }

        }

        /// <summary>
        /// <para>The task2 parameters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>task2 parameters. Currently, only comparisons with the same analysisId and PID are supported</para>
        /// </summary>
        [NameInMap("task2")]
        [Validation(Required=false)]
        public StartAIDiffAnalysisRequestTask2 Task2 { get; set; }
        public class StartAIDiffAnalysisRequestTask2 : TeaModel {
            /// <summary>
            /// <para>The AI analysis ID.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>16896fa8-37f6-4c70-bb32-67fa9817d426</para>
            /// </summary>
            [NameInMap("analysisId")]
            [Validation(Required=false)]
            public string AnalysisId { get; set; }

            /// <summary>
            /// <para>The process IDs of the AI job. You can specify multiple IDs separated by commas.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>452651:python3 ./test.py</para>
            /// </summary>
            [NameInMap("pids")]
            [Validation(Required=false)]
            public List<string> Pids { get; set; }

            /// <summary>
            /// <para>The end time of the step, calculated based on the selected step number.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4660551334179.955</para>
            /// </summary>
            [NameInMap("step_end")]
            [Validation(Required=false)]
            public float? StepEnd { get; set; }

            /// <summary>
            /// <para>The start time of the step, calculated based on the selected step number.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4660550379415.497</para>
            /// </summary>
            [NameInMap("step_start")]
            [Validation(Required=false)]
            public float? StepStart { get; set; }

        }

    }

}
