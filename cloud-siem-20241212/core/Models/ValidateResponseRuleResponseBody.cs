// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class ValidateResponseRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The simulation statistics and individual results.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ValidateResponseRuleResponseBodyData Data { get; set; }
        public class ValidateResponseRuleResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The hash of the rule configuration before temporary adjustments. This parameter can be empty when you simulate a new rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>67cccd8f5393d70e534061284e053768da9fd87b8d4cd8797a518695e449096f</para>
            /// </summary>
            [NameInMap("BaseContentHash")]
            [Validation(Required=false)]
            public string BaseContentHash { get; set; }

            /// <summary>
            /// <para>The time when the source snapshot is read. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1767225600000</para>
            /// </summary>
            [NameInMap("CapturedAt")]
            [Validation(Required=false)]
            public long? CapturedAt { get; set; }

            /// <summary>
            /// <para>The hash of the rule configuration used in this simulation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>79d1105872aee994c65b5a14498ce0d3888f8d5bd038ceac253788aa7413ec65</para>
            /// </summary>
            [NameInMap("ContentHash")]
            [Validation(Required=false)]
            public string ContentHash { get; set; }

            /// <summary>
            /// <para>The simulation coverage.</para>
            /// <list type="bullet">
            /// <item><description><b>COMPLETE_SELECTED_INPUT</b>: All selected inputs are covered.</description></item>
            /// <item><description><b>PARTIAL</b>: Only some inputs are covered.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE_SELECTED_INPUT</para>
            /// </summary>
            [NameInMap("Coverage")]
            [Validation(Required=false)]
            public string Coverage { get; set; }

            /// <summary>
            /// <para>The simulation engine. backend indicates the server-side rule engine.</para>
            /// 
            /// <b>Example:</b>
            /// <para>backend</para>
            /// </summary>
            [NameInMap("Engine")]
            [Validation(Required=false)]
            public string Engine { get; set; }

            /// <summary>
            /// <para>Specifies whether any samples are excluded from the simulation due to quantity limits.</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Yes.</description></item>
            /// <item><description><b>false</b>: No.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("HasMore")]
            [Validation(Required=false)]
            public bool? HasMore { get; set; }

            /// <summary>
            /// <para>The sample field parsing mode.</para>
            /// <list type="bullet">
            /// <item><description><b>PRESERVE_EXPLICIT_KEYS</b>: Retains the original field names.</description></item>
            /// <item><description><b>LEGACY_JSONPATH</b>: Parses fields by using JSONPath.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PRESERVE_EXPLICIT_KEYS</para>
            /// </summary>
            [NameInMap("InputNormalizationMode")]
            [Validation(Required=false)]
            public string InputNormalizationMode { get; set; }

            /// <summary>
            /// <para>The result type. The value is fixed as SIMULATION, which indicates simulation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SIMULATION</para>
            /// </summary>
            [NameInMap("Kind")]
            [Validation(Required=false)]
            public string Kind { get; set; }

            /// <summary>
            /// <para>The number of matched samples.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("MatchedCount")]
            [Validation(Required=false)]
            public long? MatchedCount { get; set; }

            /// <summary>
            /// <para>The number of unmatched samples.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("NotMatchedCount")]
            [Validation(Required=false)]
            public long? NotMatchedCount { get; set; }

            /// <summary>
            /// <para>The individual simulation results. An UNKNOWN record is also returned for sources without available samples.</para>
            /// </summary>
            [NameInMap("Results")]
            [Validation(Required=false)]
            public List<ValidateResponseRuleResponseBodyDataResults> Results { get; set; }
            public class ValidateResponseRuleResponseBodyDataResults : TeaModel {
                /// <summary>
                /// <para>The evaluation results of each condition.</para>
                /// </summary>
                [NameInMap("ConditionResults")]
                [Validation(Required=false)]
                public List<ValidateResponseRuleResponseBodyDataResultsConditionResults> ConditionResults { get; set; }
                public class ValidateResponseRuleResponseBodyDataResultsConditionResults : TeaModel {
                    /// <summary>
                    /// <para>The path of the condition in the expression. The array index starts from 0.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>$.conditions[0]</para>
                    /// </summary>
                    [NameInMap("Path")]
                    [Validation(Required=false)]
                    public string Path { get; set; }

                    /// <summary>
                    /// <para>The reason code for the condition evaluation.</para>
                    /// <list type="bullet">
                    /// <item><description><b>BACKEND_CONDITION_EVALUATED</b>: The evaluation is completed.</description></item>
                    /// <item><description><b>ENGINE_SHORT_CIRCUIT_OR_INPUT_UNAVAILABLE</b>: Logic short-circuit or input unavailable.</description></item>
                    /// <item><description><b>CONDITION_EVALUATION_UNAVAILABLE</b>: The condition cannot be evaluated.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>BACKEND_CONDITION_EVALUATED</para>
                    /// </summary>
                    [NameInMap("ReasonCode")]
                    [Validation(Required=false)]
                    public string ReasonCode { get; set; }

                    /// <summary>
                    /// <para>The condition evaluation result.</para>
                    /// <list type="bullet">
                    /// <item><description><b>TRUE</b>: The condition is met.</description></item>
                    /// <item><description><b>FALSE</b>: The condition is not met.</description></item>
                    /// <item><description><b>NOT_EVALUATED</b>: Not evaluated.</description></item>
                    /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TRUE</para>
                    /// </summary>
                    [NameInMap("Result")]
                    [Validation(Required=false)]
                    public string Result { get; set; }

                }

                /// <summary>
                /// <para>The evaluation result of the action execution condition.</para>
                /// <list type="bullet">
                /// <item><description><b>DRAFT_NOT_SAVED</b>: The rule is not saved.</description></item>
                /// <item><description><b>RULE_DISABLED</b>: The rule is disabled.</description></item>
                /// <item><description><b>WATCH_ONLY</b>: The rule is in the monitor pattern.</description></item>
                /// <item><description><b>EXECUTION_NOT_VERIFIED</b>: Matched, but the action execution is not authenticated.</description></item>
                /// <item><description><b>CONDITION_NOT_MATCHED</b>: The condition is not matched.</description></item>
                /// <item><description><b>CONDITION_UNKNOWN</b>: It cannot be determined whether the condition is met.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>DRAFT_NOT_SAVED</para>
                /// </summary>
                [NameInMap("Eligibility")]
                [Validation(Required=false)]
                public string Eligibility { get; set; }

                /// <summary>
                /// <para>The list of action types configured in the rule. This parameter may also be returned when the rule is not matched.</para>
                /// </summary>
                [NameInMap("IntendedActions")]
                [Validation(Required=false)]
                public List<string> IntendedActions { get; set; }

                /// <summary>
                /// <para>The reason code for the simulation.</para>
                /// <list type="bullet">
                /// <item><description><b>BACKEND_CONDITION_EVALUATED</b>: The condition evaluation is completed.</description></item>
                /// <item><description><b>ACTION_COMPATIBILITY_NOT_EVALUATED</b>: The action type is missing.</description></item>
                /// <item><description><b>REGEXP_RUNTIME_NOT_BOUNDED</b>: The regular expression is not executed during simulation.</description></item>
                /// <item><description><b>UPDATE_TRIGGER_CONTEXT_UNAVAILABLE</b>: The event update context is missing.</description></item>
                /// <item><description><b>MISSING_NORMALIZED_INPUT</b>: The sample is missing required fields.</description></item>
                /// <item><description><b>ENGINE_RESULT_UNKNOWN</b>: The engine cannot determine the result.</description></item>
                /// <item><description><b>EVALUATION_FAILED</b>: The evaluation failed.</description></item>
                /// <item><description><b>SOURCE_UNAVAILABLE</b>: The source is unavailable.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>BACKEND_CONDITION_EVALUATED</para>
                /// </summary>
                [NameInMap("ReasonCode")]
                [Validation(Required=false)]
                public string ReasonCode { get; set; }

                /// <summary>
                /// <para>The simulation result.</para>
                /// <list type="bullet">
                /// <item><description><b>MATCHED</b>: Matched.</description></item>
                /// <item><description><b>NOT_MATCHED</b>: Not matched.</description></item>
                /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>MATCHED</para>
                /// </summary>
                [NameInMap("Result")]
                [Validation(Required=false)]
                public string Result { get; set; }

                /// <summary>
                /// <para>The sample index, starting from 0. The value is -1 when the source has no available samples.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("SampleIndex")]
                [Validation(Required=false)]
                public long? SampleIndex { get; set; }

                /// <summary>
                /// <para>The source index in Sources, starting from 0. This parameter is returned only when you simulate by source ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("SourceIndex")]
                [Validation(Required=false)]
                public long? SourceIndex { get; set; }

            }

            /// <summary>
            /// <para>The ID of the saved rule. This parameter can be empty when you simulate a new rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100001</para>
            /// </summary>
            [NameInMap("RuleId")]
            [Validation(Required=false)]
            public string RuleId { get; set; }

            /// <summary>
            /// <para>The number of samples involved in the simulation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SampleCount")]
            [Validation(Required=false)]
            public long? SampleCount { get; set; }

            /// <summary>
            /// <para>The list of normalized samples. This parameter is returned only when ReturnSamples is set to true.</para>
            /// </summary>
            [NameInMap("Samples")]
            [Validation(Required=false)]
            public List<object> Samples { get; set; }

            /// <summary>
            /// <para>The sample source.</para>
            /// <list type="bullet">
            /// <item><description><b>CALLER_NORMALIZED_INPUT</b>: Normalized samples passed by the caller.</description></item>
            /// <item><description><b>CURRENT_STORED_SNAPSHOT</b>: Current snapshot read by source ID.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CALLER_NORMALIZED_INPUT</para>
            /// </summary>
            [NameInMap("SourceState")]
            [Validation(Required=false)]
            public string SourceState { get; set; }

            /// <summary>
            /// <para>The list of results for retrieving samples by source ID.</para>
            /// </summary>
            [NameInMap("Sources")]
            [Validation(Required=false)]
            public List<ValidateResponseRuleResponseBodyDataSources> Sources { get; set; }
            public class ValidateResponseRuleResponseBodyDataSources : TeaModel {
                /// <summary>
                /// <para>The reason code for sample retrieval.</para>
                /// <list type="bullet">
                /// <item><description><b>PRODUCTION_INPUT_PREPARATION</b>: Prepares samples in the same way as during rule execution.</description></item>
                /// <item><description><b>BOUNDED_SAMPLE_LIMIT</b>: The maximum number of samples is reached.</description></item>
                /// <item><description><b>SOURCE_UNAVAILABLE</b>: The source is unavailable.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>PRODUCTION_INPUT_PREPARATION</para>
                /// </summary>
                [NameInMap("ReasonCode")]
                [Validation(Required=false)]
                public string ReasonCode { get; set; }

                /// <summary>
                /// <para>The number of samples provided by the source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("RecordCount")]
                [Validation(Required=false)]
                public long? RecordCount { get; set; }

                /// <summary>
                /// <para>The alert ID or event ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>siem_0123456789abcdef0123456789abcdef</para>
                /// </summary>
                [NameInMap("SourceId")]
                [Validation(Required=false)]
                public string SourceId { get; set; }

                /// <summary>
                /// <para>The availability status of the sample.</para>
                /// <list type="bullet">
                /// <item><description><b>AVAILABLE</b>: Available.</description></item>
                /// <item><description><b>PARTIAL</b>: Partially available.</description></item>
                /// <item><description><b>UNAVAILABLE</b>: Unavailable.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>AVAILABLE</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The number of results that cannot be determined, including sources that failed to provide samples.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("UnknownCount")]
            [Validation(Required=false)]
            public long? UnknownCount { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
