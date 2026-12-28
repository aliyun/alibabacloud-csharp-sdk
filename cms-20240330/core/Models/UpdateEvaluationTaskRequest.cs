// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateEvaluationTaskRequest : TeaModel {
        /// <summary>
        /// <para>The channel identifier associated with the evaluation task, which corresponds to the channel filter field in list queries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>console</para>
        /// </summary>
        [NameInMap("channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

        /// <summary>
        /// <para>The configuration items of the evaluation task. The key is the configuration item name and the value is a string. In the example, <c>dataScope</c> is set to <c>trace</c>, indicating that the entire call chain is used as the evaluation scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dataScope&quot;:&quot;trace&quot;}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, string> Config { get; set; }

        /// <summary>
        /// <para>The filter conditions for the evaluation data, used to limit the scope of data included in the evaluation. Passed as a JSON string. The example filters by service name and specifies the maximum number of records and the sampling ratio.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;query&quot;:&quot;serviceName=&quot;checkout-service&quot;&quot;,&quot;maxRecords&quot;:10,&quot;samplingRate&quot;:100}</para>
        /// </summary>
        [NameInMap("dataFilter")]
        [Validation(Required=false)]
        public string DataFilter { get; set; }

        /// <summary>
        /// <para>The description of the evaluation task, used to record the purpose of the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Evaluate the quality of customer service Q&amp;A responses</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of evaluators used by the evaluation task. Each item is the configuration of an evaluator.</para>
        /// </summary>
        [NameInMap("evaluators")]
        [Validation(Required=false)]
        public List<Evaluator> Evaluators { get; set; }

        /// <summary>
        /// <para>The run strategies for the evaluation task, used to set the execution method of the task. Passed as a JSON string. The example performs continuous evaluation on new data every hour with a data delay of 5 minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;continuous&quot;:{&quot;enabled&quot;:true,&quot;intervalUnit&quot;:&quot;HOUR&quot;,&quot;intervalValue&quot;:1,&quot;dataDelayMinutes&quot;:5}}</para>
        /// </summary>
        [NameInMap("runStrategies")]
        [Validation(Required=false)]
        public string RunStrategies { get; set; }

        /// <summary>
        /// <para>The status of the evaluation task. The example value <c>Terminated</c> indicates that the task is manually terminated. Confirm your intent to terminate the task before passing this value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Terminated</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The tags of the evaluation task. The key is the tag name and the value is a string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;scenario&quot;:&quot;customer-support&quot;}</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public Dictionary<string, string> Tags { get; set; }

    }

}
