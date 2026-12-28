// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateEvaluationTaskRequest : TeaModel {
        /// <summary>
        /// <para>The source channel of the evaluation task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>console</para>
        /// </summary>
        [NameInMap("channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

        /// <summary>
        /// <para>The configuration items of the evaluation task, passed as key-value pairs. The value of a configuration item is a string. In the example, <c>dataScope</c> indicates the level of trace evaluation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dataScope&quot;:&quot;trace&quot;}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, string> Config { get; set; }

        /// <summary>
        /// <para>Filters the data to be evaluated to limit the scope of data involved in the current evaluation. Trace evaluation can be filtered by service name. The example is represented as a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;query&quot;:&quot;serviceName=&quot;checkout-service&quot;&quot;,&quot;maxRecords&quot;:10,&quot;samplingRate&quot;:100}</para>
        /// </summary>
        [NameInMap("dataFilter")]
        [Validation(Required=false)]
        public string DataFilter { get; set; }

        /// <summary>
        /// <para>The type of data to be evaluated. <c>trace</c> indicates application trace data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>trace</para>
        /// </summary>
        [NameInMap("dataType")]
        [Validation(Required=false)]
        public string DataType { get; set; }

        /// <summary>
        /// <para>The description of the evaluation task, which can be used to record the evaluation purpose.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Evaluate the response quality of customer service Q&amp;A</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of evaluators to execute the current evaluation. Each element configures one evaluator.</para>
        /// </summary>
        [NameInMap("evaluators")]
        [Validation(Required=false)]
        public List<Evaluator> Evaluators { get; set; }

        /// <summary>
        /// <para>The run strategies of the evaluation task, used to configure when to evaluate the selected data. Continuous evaluation processes new data at configured intervals. The example is represented as a JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;continuous&quot;:{&quot;enabled&quot;:true,&quot;intervalUnit&quot;:&quot;HOUR&quot;,&quot;intervalValue&quot;:1,&quot;dataDelayMinutes&quot;:5}}</para>
        /// </summary>
        [NameInMap("runStrategies")]
        [Validation(Required=false)]
        public string RunStrategies { get; set; }

        /// <summary>
        /// <para>The tags of the evaluation task, passed as key-value pairs with string values. For example, you can use the key <c>env</c> and the value <c>dev</c> to indicate the development environment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;env&quot;:&quot;dev&quot;}</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public Dictionary<string, string> Tags { get; set; }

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
        /// <para>The name of the evaluation task, used to identify the task in the task list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>support-qa-quality</para>
        /// </summary>
        [NameInMap("taskName")]
        [Validation(Required=false)]
        public string TaskName { get; set; }

    }

}
