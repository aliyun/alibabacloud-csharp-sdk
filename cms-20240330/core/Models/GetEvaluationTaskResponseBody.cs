// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetEvaluationTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The channel identifier of the evaluation task, which can be used to filter the evaluation task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>console</para>
        /// </summary>
        [NameInMap("channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

        /// <summary>
        /// <para>The configuration items of the evaluation task, returned as a map of configuration keys to string values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dataScope&quot;:&quot;trace&quot;}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, string> Config { get; set; }

        /// <summary>
        /// <para>The creation time of the evaluation task, represented as a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1782816000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public int? CreatedAt { get; set; }

        /// <summary>
        /// <para>The conditions used to filter the data to be evaluated, returned as a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;query&quot;:&quot;serviceName=&quot;checkout-service&quot;&quot;,&quot;maxRecords&quot;:10,&quot;samplingRate&quot;:100}</para>
        /// </summary>
        [NameInMap("dataFilter")]
        [Validation(Required=false)]
        public string DataFilter { get; set; }

        /// <summary>
        /// <para>The data type processed by the evaluation task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>trace</para>
        /// </summary>
        [NameInMap("dataType")]
        [Validation(Required=false)]
        public string DataType { get; set; }

        /// <summary>
        /// <para>The description provided by the user for the evaluation task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Evaluate the accuracy and relevance of answers in customer service Q&amp;A</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of evaluators used by the task.</para>
        /// </summary>
        [NameInMap("evaluators")]
        [Validation(Required=false)]
        public List<Evaluator> Evaluators { get; set; }

        /// <summary>
        /// <para>The ID of the region where the evaluation task resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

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
        /// <para>The run strategies of the evaluation task, returned as a JSON string, which describes how the task continuously evaluates new data or retrospectively evaluates historical data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;continuous&quot;:{&quot;enabled&quot;:true,&quot;intervalUnit&quot;:&quot;HOUR&quot;,&quot;intervalValue&quot;:1,&quot;dataDelayMinutes&quot;:5}}</para>
        /// </summary>
        [NameInMap("runStrategies")]
        [Validation(Required=false)]
        public string RunStrategies { get; set; }

        /// <summary>
        /// <para>The current execution status of the evaluation task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Running</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The tags of the evaluation task, returned as a map of tag keys to string values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;test&quot;}</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public Dictionary<string, string> Tags { get; set; }

        /// <summary>
        /// <para>The ID of the evaluation task.</para>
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
        /// <para>Customer service Q&amp;A quality evaluation</para>
        /// </summary>
        [NameInMap("taskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

        /// <summary>
        /// <para>The time when the evaluation task was last modified, represented as a UNIX timestamp in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1782816600</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public int? UpdatedAt { get; set; }

        /// <summary>
        /// <para>The name of the workspace to which the evaluation task belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ai-evaluation-demo</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
