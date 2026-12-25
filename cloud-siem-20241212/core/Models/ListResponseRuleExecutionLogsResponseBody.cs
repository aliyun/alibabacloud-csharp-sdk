// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class ListResponseRuleExecutionLogsResponseBody : TeaModel {
        /// <summary>
        /// <para>A compatibility field. The number of entries per page is subject to PageSize.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>A compatibility field. Use PageNumber to turn pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAUqc****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The current page number, starting from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of entries returned per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000002</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The execution logs on the current page.</para>
        /// </summary>
        [NameInMap("ResponseRuleExecutionLogs")]
        [Validation(Required=false)]
        public List<ListResponseRuleExecutionLogsResponseBodyResponseRuleExecutionLogs> ResponseRuleExecutionLogs { get; set; }
        public class ListResponseRuleExecutionLogsResponseBodyResponseRuleExecutionLogs : TeaModel {
            /// <summary>
            /// <para>The completeness of condition details. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>COMPLETE</b>: Complete.</description></item>
            /// <item><description><b>PARTIAL</b>: Only some conditions are recorded.</description></item>
            /// <item><description><b>UNAVAILABLE</b>: No details are available.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETE</para>
            /// </summary>
            [NameInMap("ConditionCoverage")]
            [Validation(Required=false)]
            public string ConditionCoverage { get; set; }

            /// <summary>
            /// <para>The evaluation results of each condition.</para>
            /// </summary>
            [NameInMap("ConditionResults")]
            [Validation(Required=false)]
            public List<ListResponseRuleExecutionLogsResponseBodyResponseRuleExecutionLogsConditionResults> ConditionResults { get; set; }
            public class ListResponseRuleExecutionLogsResponseBodyResponseRuleExecutionLogsConditionResults : TeaModel {
                /// <summary>
                /// <para>The actual value recorded during evaluation. For the value stage, see ValueStage.</para>
                /// 
                /// <b>Example:</b>
                /// <para>other</para>
                /// </summary>
                [NameInMap("Actual")]
                [Validation(Required=false)]
                public object Actual { get; set; }

                /// <summary>
                /// <para>The expected value set by the rule.</para>
                /// 
                /// <b>Example:</b>
                /// <para>malware</para>
                /// </summary>
                [NameInMap("Expected")]
                [Validation(Required=false)]
                public object Expected { get; set; }

                /// <summary>
                /// <para>The index of the input record, starting from 0.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("InputIndex")]
                [Validation(Required=false)]
                public int? InputIndex { get; set; }

                /// <summary>
                /// <para>The ID of the condition item.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ItemId")]
                [Validation(Required=false)]
                public int? ItemId { get; set; }

                /// <summary>
                /// <para>The name of the field referenced by the condition.</para>
                /// 
                /// <b>Example:</b>
                /// <para>alert_type</para>
                /// </summary>
                [NameInMap("Key")]
                [Validation(Required=false)]
                public string Key { get; set; }

                /// <summary>
                /// <para>The comparison operator. &quot;equals&quot; indicates equality.</para>
                /// 
                /// <b>Example:</b>
                /// <para>equals</para>
                /// </summary>
                [NameInMap("Operator")]
                [Validation(Required=false)]
                public string Operator { get; set; }

                /// <summary>
                /// <para>Specifies whether the condition details are desensitized. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Sensitive content is masked.</description></item>
                /// <item><description><b>false</b>: Sensitive content is not masked.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Redacted")]
                [Validation(Required=false)]
                public bool? Redacted { get; set; }

                /// <summary>
                /// <para>The condition evaluation result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>TRUE</b>: The condition is met.</description></item>
                /// <item><description><b>FALSE</b>: The condition is not met.</description></item>
                /// <item><description><b>NOT_EVALUATED</b>: Not evaluated.</description></item>
                /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
                /// <item><description><b>ERROR</b>: Evaluation error.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>FALSE</para>
                /// </summary>
                [NameInMap("Result")]
                [Validation(Required=false)]
                public string Result { get; set; }

                /// <summary>
                /// <para>Specifies whether the condition details are truncated. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>true</b>: Truncated.</description></item>
                /// <item><description><b>false</b>: Not truncated.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>false</para>
                /// </summary>
                [NameInMap("Truncated")]
                [Validation(Required=false)]
                public bool? Truncated { get; set; }

                /// <summary>
                /// <para>The value stage. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>NORMALIZED_INPUT</b>: The normalized input value.</description></item>
                /// <item><description><b>ENGINE_OPERAND</b>: The actual value compared by the engine.</description></item>
                /// <item><description><b>NOT_EVALUATED</b>: The condition was not evaluated.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>ENGINE_OPERAND</para>
                /// </summary>
                [NameInMap("ValueStage")]
                [Validation(Required=false)]
                public string ValueStage { get; set; }

            }

            /// <summary>
            /// <para>The time when the log was generated. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1767311940000</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            /// <summary>
            /// <para>The unique identifier of a single evaluation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>8b706bde-f9fb-4cf0-b4af-a1eb2c980ac7</para>
            /// </summary>
            [NameInMap("EvaluationId")]
            [Validation(Required=false)]
            public string EvaluationId { get; set; }

            /// <summary>
            /// <para>The execution mode during evaluation. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>EXECUTE</b>: Formal execution.</description></item>
            /// <item><description><b>WATCH</b>: Records only the evaluation results without executing actions.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>EXECUTE</para>
            /// </summary>
            [NameInMap("ExecutionMode")]
            [Validation(Required=false)]
            public string ExecutionMode { get; set; }

            /// <summary>
            /// <para>The summary of action configurations planned to be executed when matched. A maximum of 10 items are included. This list is empty when not matched.</para>
            /// </summary>
            [NameInMap("IntendedActionDetails")]
            [Validation(Required=false)]
            public List<object> IntendedActionDetails { get; set; }

            /// <summary>
            /// <para>The list of action types planned to be executed when matched. This list is empty when not matched.</para>
            /// </summary>
            [NameInMap("IntendedActions")]
            [Validation(Required=false)]
            public List<string> IntendedActions { get; set; }

            /// <summary>
            /// <para>The match result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>MATCHED</b>: Matched.</description></item>
            /// <item><description><b>NOT_MATCHED</b>: Not matched.</description></item>
            /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
            /// <item><description><b>ERROR</b>: Evaluation error.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>NOT_MATCHED</para>
            /// </summary>
            [NameInMap("MatchResult")]
            [Validation(Required=false)]
            public string MatchResult { get; set; }

            /// <summary>
            /// <para>The evaluation reason code. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>CONDITION_TRUE</b>: The condition is met.</description></item>
            /// <item><description><b>CONDITION_FALSE</b>: The condition is not met.</description></item>
            /// <item><description><b>DEDUP_SUPPRESSED</b>: Blocked due to deduplication and counted as not matched.</description></item>
            /// <item><description><b>EVALUATION_FAILED</b>: The evaluation failed.</description></item>
            /// <item><description><b>MISSING_TRIGGER_CONTEXT</b>: The trigger context is missing.</description></item>
            /// <item><description><b>UNKNOWN</b>: The reason is unknown.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>CONDITION_FALSE</para>
            /// </summary>
            [NameInMap("ReasonCode")]
            [Validation(Required=false)]
            public string ReasonCode { get; set; }

            /// <summary>
            /// <para>The ID of the automatic response rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100001</para>
            /// </summary>
            [NameInMap("ResponseRuleId")]
            [Validation(Required=false)]
            public long? ResponseRuleId { get; set; }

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
            /// <para>The trigger type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>alert</b>: An alert occurred.</description></item>
            /// <item><description><b>event</b>: An event occurred.</description></item>
            /// <item><description><b>event_update</b>: An event was updated.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>alert</para>
            /// </summary>
            [NameInMap("TriggerType")]
            [Validation(Required=false)]
            public string TriggerType { get; set; }

        }

        /// <summary>
        /// <para>The statistics of all entries that meet the query conditions, including all pages.</para>
        /// </summary>
        [NameInMap("Summary")]
        [Validation(Required=false)]
        public ListResponseRuleExecutionLogsResponseBodySummary Summary { get; set; }
        public class ListResponseRuleExecutionLogsResponseBodySummary : TeaModel {
            /// <summary>
            /// <para>The number of evaluations in the formal execution mode, including mismatched records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("ExecuteCount")]
            [Validation(Required=false)]
            public long? ExecuteCount { get; set; }

            /// <summary>
            /// <para>The number of matches.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("Matched")]
            [Validation(Required=false)]
            public long? Matched { get; set; }

            /// <summary>
            /// <para>The number of mismatches, excluding records with evaluation errors or unknown results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("NotMatched")]
            [Validation(Required=false)]
            public long? NotMatched { get; set; }

            /// <summary>
            /// <para>The total number of evaluations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

            /// <summary>
            /// <para>The number of evaluations in the monitor pattern.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("WatchCount")]
            [Validation(Required=false)]
            public long? WatchCount { get; set; }

        }

        /// <summary>
        /// <para>The total number of entries that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
