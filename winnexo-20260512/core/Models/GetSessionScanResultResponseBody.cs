// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetSessionScanResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The query time for the suggestion handling status, in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-14T01:10:00Z</para>
        /// </summary>
        [NameInMap("asOf")]
        [Validation(Required=false)]
        public string AsOf { get; set; }

        /// <summary>
        /// <para>The message ID of the assistant&quot;s response in the current turn.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-22</para>
        /// </summary>
        [NameInMap("assistantMessageId")]
        [Validation(Required=false)]
        public string AssistantMessageId { get; set; }

        /// <summary>
        /// <para>The identifier for the reason why the operation cannot be executed currently. This field is empty if the operation can be executed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANALYSIS_RESULT_NOT_READY</para>
        /// </summary>
        [NameInMap("blockedReason")]
        [Validation(Required=false)]
        public string BlockedReason { get; set; }

        /// <summary>
        /// <para>Indicates whether the current execution allows a new follow-up question. This value is always false for semantic optimization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("canContinue")]
        [Validation(Required=false)]
        public bool? CanContinue { get; set; }

        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A backend error code (ERR.* or InvalidParameter.*) indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The text content. This field is not empty and contains a maximum of 20,000 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Summarize the reasons by position</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The candidates and source turn returned when the user is required to select a skill.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;sourceTurnId&quot;:&quot;gen-01&quot;,&quot;candidates&quot;:[{&quot;skillCode&quot;:&quot;sales-report&quot;,&quot;displayName&quot;:&quot;Sales report&quot;}]}</para>
        /// </summary>
        [NameInMap("creditConfirmation")]
        [Validation(Required=false)]
        public GetSessionScanResultResponseBodyCreditConfirmation CreditConfirmation { get; set; }
        public class GetSessionScanResultResponseBodyCreditConfirmation : TeaModel {
            /// <summary>
            /// <para>The list of target skills available for selection.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;skillCode&quot;:&quot;sales-report&quot;,&quot;displayName&quot;:&quot;Sales report&quot;}]</para>
            /// </summary>
            [NameInMap("candidates")]
            [Validation(Required=false)]
            public List<GetSessionScanResultResponseBodyCreditConfirmationCandidates> Candidates { get; set; }
            public class GetSessionScanResultResponseBodyCreditConfirmationCandidates : TeaModel {
                /// <summary>
                /// <para>The display name of the skill.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales report</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The unique code of the skill.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales-report</para>
                /// </summary>
                [NameInMap("skillCode")]
                [Validation(Required=false)]
                public string SkillCode { get; set; }

            }

            /// <summary>
            /// <para>The turn ID that generated the candidates, used as the confirmationTurnId during confirmation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gen-01</para>
            /// </summary>
            [NameInMap("sourceTurnId")]
            [Validation(Required=false)]
            public string SourceTurnId { get; set; }

        }

        /// <summary>
        /// <para>The public failure reason. This field is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Analysis materials are unavailable</para>
        /// </summary>
        [NameInMap("failureReason")]
        [Validation(Required=false)]
        public string FailureReason { get; set; }

        /// <summary>
        /// <para>The turn ID for custom analysis, used to locate the response within the same execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gen-01</para>
        /// </summary>
        [NameInMap("generationId")]
        [Validation(Required=false)]
        public string GenerationId { get; set; }

        /// <summary>
        /// <para>The generation status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>QUEUED: Queued.</description></item>
        /// <item><description>RUNNING: Running.</description></item>
        /// <item><description>SUCCESS: Successful.</description></item>
        /// <item><description>FAILED: Failed.</description></item>
        /// <item><description>CANCELLED: Canceled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("generationStatus")]
        [Validation(Required=false)]
        public string GenerationStatus { get; set; }

        /// <summary>
        /// <para>The list of currently readable semantic suggestions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;suggestionId&quot;:&quot;81&quot;,&quot;graphName&quot;:&quot;sales&quot;,&quot;resourceName&quot;:&quot;customer&quot;,&quot;suggestionSummary&quot;:&quot;Supplement the statistical definition for active customers&quot;,&quot;riskLevel&quot;:&quot;LOW&quot;,&quot;handlingStatus&quot;:&quot;PENDING&quot;}]</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<GetSessionScanResultResponseBodyItems> Items { get; set; }
        public class GetSessionScanResultResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The technical name of the graph associated with the analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales</para>
            /// </summary>
            [NameInMap("graphName")]
            [Validation(Required=false)]
            public string GraphName { get; set; }

            /// <summary>
            /// <para>The handling status of the suggestion at the time of the query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PENDING</para>
            /// </summary>
            [NameInMap("handlingStatus")]
            [Validation(Required=false)]
            public string HandlingStatus { get; set; }

            /// <summary>
            /// <para>The technical name of the resource targeted by the suggestion.</para>
            /// 
            /// <b>Example:</b>
            /// <para>customer</para>
            /// </summary>
            [NameInMap("resourceName")]
            [Validation(Required=false)]
            public string ResourceName { get; set; }

            /// <summary>
            /// <para>The risk level of the suggestion. Valid values: LOW, MEDIUM, and HIGH.</para>
            /// 
            /// <b>Example:</b>
            /// <para>LOW</para>
            /// </summary>
            [NameInMap("riskLevel")]
            [Validation(Required=false)]
            public string RiskLevel { get; set; }

            /// <summary>
            /// <para>The ID of the readable optimization suggestions associated with this execute.</para>
            /// 
            /// <b>Example:</b>
            /// <para>81</para>
            /// </summary>
            [NameInMap("suggestionId")]
            [Validation(Required=false)]
            public string SuggestionId { get; set; }

            /// <summary>
            /// <para>The content summary of the optimization suggestions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Supplement the statistical definition for active customers</para>
            /// </summary>
            [NameInMap("suggestionSummary")]
            [Validation(Required=false)]
            public string SuggestionSummary { get; set; }

        }

        /// <summary>
        /// <para>The error description. This field is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("pageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 100. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Indicates whether partial readable results are retained despite an unsuccessful execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("partial")]
        [Validation(Required=false)]
        public bool? Partial { get; set; }

        /// <summary>
        /// <para>Indicates whether the queried content is ready. Stop polling if the status is failed or canceled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ready")]
        [Validation(Required=false)]
        public bool? Ready { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The result category. Valid values: SUGGESTIONS (semantic suggestions), REPORT (initial report), and ANSWER (response for a specified turn).</para>
        /// 
        /// <b>Example:</b>
        /// <para>REPORT</para>
        /// </summary>
        [NameInMap("resultKind")]
        [Validation(Required=false)]
        public string ResultKind { get; set; }

        /// <summary>
        /// <para>The scan status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>QUEUED: queued</description></item>
        /// <item><description>RUNNING: running</description></item>
        /// <item><description>SUCCESS: successful</description></item>
        /// <item><description>FAILED: failed</description></item>
        /// <item><description>CANCELLED: cancelled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The execution ID of a scan, which is returned by the run operation or the execution record list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SCAN-20261214-0123456789ab</para>
        /// </summary>
        [NameInMap("taskKey")]
        [Validation(Required=false)]
        public string TaskKey { get; set; }

        /// <summary>
        /// <para>The total number of records visible based on the current permissions and filter conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}
