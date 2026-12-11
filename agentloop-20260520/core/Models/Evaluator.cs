// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class Evaluator : TeaModel {
        /// <summary>
        /// <para>The runtime configuration of the evaluator. For inline LLM evaluators, configurations such as prompt must be included. This parameter is usually not specified when referencing an existing evaluator, unless runtime parameters such as the version need to be specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;version&quot;:&quot;1.0.0&quot;}</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, object> Config { get; set; }

        /// <summary>
        /// <para>The reference name of a registered evaluator. If specified, the evaluator definition is loaded based on this reference first. Both built-in and custom evaluators are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Builtin.agent_task_completion</para>
        /// </summary>
        [NameInMap("evaluatorRef")]
        [Validation(Required=false)]
        public string EvaluatorRef { get; set; }

        /// <summary>
        /// <para>The evaluator-level data filtering conditions. These conditions take effect together with the task-level dataFilter.query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;query&quot;:&quot;serviceName=&quot;checkout-service&quot;&quot;}</para>
        /// </summary>
        [NameInMap("filters")]
        [Validation(Required=false)]
        public Dictionary<string, object> Filters { get; set; }

        /// <summary>
        /// <para>The name of the evaluator. This parameter is required for inline evaluators when evaluatorRef is not specified. The evaluatorRef or name must be unique within the same task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agent_task_completion</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The field name of the evaluation result. This parameter is required for inline evaluators. If not specified when referencing an existing evaluator, the metricName in the evaluator definition is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agent_task_completion</para>
        /// </summary>
        [NameInMap("resultName")]
        [Validation(Required=false)]
        public string ResultName { get; set; }

        /// <summary>
        /// <para>The type of the evaluation result. This parameter is required for inline evaluators. If not specified when referencing an existing evaluator, the default value is score.</para>
        /// 
        /// <b>Example:</b>
        /// <para>score</para>
        /// </summary>
        [NameInMap("resultType")]
        [Validation(Required=false)]
        public string ResultType { get; set; }

        /// <summary>
        /// <para>The type of the evaluator. Default value: LLM. Inline CODE evaluators are not supported. For the CODE type, reference an existing evaluator by using evaluatorRef.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AGENT</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>The mapping relationship of variable extraction rules, which maps evaluator variables to a portion of the evaluation data field content. This is applicable when the variable value is a small segment of the field content rather than the entire field. This parameter shares the same variable name key space with variableMapping. You can only choose one of them for the same variable. Duplicate configurations cause an error. When referencing an existing evaluator, the variable names must exist in the evaluator definition. You can call ListTraceFieldExtractionsPreview to run a test and verify the configuration before saving it.</para>
        /// </summary>
        [NameInMap("variableExtractorMapping")]
        [Validation(Required=false)]
        public Dictionary<string, EvaluatorVariableExtractorMappingValue> VariableExtractorMapping { get; set; }

        /// <summary>
        /// <para>The variable mapping relationship, which maps evaluator variables to evaluation data fields. This parameter is required for inline LLM or AGENT evaluators. When referencing an existing evaluator, the variable names must exist in the evaluator definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;input&quot;:&quot;trace.input&quot;,&quot;output&quot;:&quot;trace.output&quot;,&quot;agent_trajectory&quot;:&quot;trace.agent_trajectory&quot;}</para>
        /// </summary>
        [NameInMap("variableMapping")]
        [Validation(Required=false)]
        public Dictionary<string, string> VariableMapping { get; set; }

        /// <summary>
        /// <para>The fixed literal mapping of evaluator variables. The key is the variable name declared in the variables of the evaluator configuration, and the value is the string passed directly to the evaluator. For multi-select variables, encode the values of the selected options as a JSON array string, such as <c>{&quot;check_items&quot;:&quot;[\&quot;PIC-01\&quot;,\&quot;DLG-02\&quot;]&quot;}</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;check_items&quot;:&quot;[&quot;PIC-01&quot;,&quot;DLG-02&quot;]&quot;}</para>
        /// </summary>
        [NameInMap("variableValueMapping")]
        [Validation(Required=false)]
        public Dictionary<string, string> VariableValueMapping { get; set; }

    }

}
