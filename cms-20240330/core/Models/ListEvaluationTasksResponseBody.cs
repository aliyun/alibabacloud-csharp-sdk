// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEvaluationTasksResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of evaluation tasks returned in this query. Each element contains information such as the task ID, name, and status.</para>
        /// </summary>
        [NameInMap("evaluationTasks")]
        [Validation(Required=false)]
        public List<ListEvaluationTasksResponseBodyEvaluationTasks> EvaluationTasks { get; set; }
        public class ListEvaluationTasksResponseBodyEvaluationTasks : TeaModel {
            /// <summary>
            /// <para>The data source and execution configurations of the evaluation task. The key is the configuration item name, and the value is a string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;dataScope&quot;:&quot;trace&quot;}</para>
            /// </summary>
            [NameInMap("config")]
            [Validation(Required=false)]
            public Dictionary<string, string> Config { get; set; }

            /// <summary>
            /// <para>The creation time of the evaluation task, as a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1782816000</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public int? CreatedAt { get; set; }

            /// <summary>
            /// <para>The data source type of the evaluation task, such as application call traces.</para>
            /// 
            /// <b>Example:</b>
            /// <para>trace</para>
            /// </summary>
            [NameInMap("dataType")]
            [Validation(Required=false)]
            public string DataType { get; set; }

            /// <summary>
            /// <para>The description of the purpose or content of the evaluation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Evaluate the response quality of the conversation trace</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The summary of the evaluator configurations selected for the evaluation task, returned as a JSON array string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;name&quot;:&quot;answer_quality&quot;}]</para>
            /// </summary>
            [NameInMap("evaluators")]
            [Validation(Required=false)]
            public string Evaluators { get; set; }

            /// <summary>
            /// <para>The run strategy configurations of the evaluation task, returned as a JSON string. Run strategies are used to specify execution methods such as continuous evaluation or historical data evaluation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;continuous&quot;:{&quot;enabled&quot;:true,&quot;intervalUnit&quot;:&quot;HOUR&quot;,&quot;intervalValue&quot;:1,&quot;dataDelayMinutes&quot;:5}}</para>
            /// </summary>
            [NameInMap("runStrategies")]
            [Validation(Required=false)]
            public string RunStrategies { get; set; }

            /// <summary>
            /// <para>The current status of the evaluation task, such as running or completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Running</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The tag key-value pairs of the evaluation task. The key is the tag name, and the value is a string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;env&quot;:&quot;test&quot;}</para>
            /// </summary>
            [NameInMap("tags")]
            [Validation(Required=false)]
            public Dictionary<string, string> Tags { get; set; }

            /// <summary>
            /// <para>The unique identifier of the evaluation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>demo-task-27b495e163a80c2df7be4951638acdfb</para>
            /// </summary>
            [NameInMap("taskId")]
            [Validation(Required=false)]
            public string TaskId { get; set; }

            /// <summary>
            /// <para>The execution mode adopted by the evaluation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>batch</para>
            /// </summary>
            [NameInMap("taskMode")]
            [Validation(Required=false)]
            public string TaskMode { get; set; }

            /// <summary>
            /// <para>The name of the evaluation task.</para>
            /// 
            /// <b>Example:</b>
            /// <para>trace_quality_eval</para>
            /// </summary>
            [NameInMap("taskName")]
            [Validation(Required=false)]
            public string TaskName { get; set; }

            /// <summary>
            /// <para>The time when the evaluation task was last updated, as a UNIX timestamp in seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1782816600</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public int? UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of tasks per page in this paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token returned in this query for the next paging query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJsYXN0SWQiOjEwMSwib2Zmc2V0IjoyMH0=</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>12A345B6-7890-412C-A123-45D678EF9A0B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of evaluation tasks that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>25</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
