// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class ListSessionScanMessagesResponseBody : TeaModel {
        /// <summary>
        /// <para>The identifier of the reason why the operation cannot be performed currently. This parameter is empty if the operation can be performed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANALYSIS_RESULT_NOT_READY</para>
        /// </summary>
        [NameInMap("blockedReason")]
        [Validation(Required=false)]
        public string BlockedReason { get; set; }

        /// <summary>
        /// <para>Specifies whether the current execution allows a new round of follow-up questions. The value is always false for semantic optimization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("canContinue")]
        [Validation(Required=false)]
        public bool? CanContinue { get; set; }

        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A backend error code such as ERR.* or InvalidParameter.* indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>Specifies whether there are earlier messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("hasMore")]
        [Validation(Required=false)]
        public bool? HasMore { get; set; }

        /// <summary>
        /// <para>The initial report message ID of the current execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-01</para>
        /// </summary>
        [NameInMap("initialAssistantMessageId")]
        [Validation(Required=false)]
        public string InitialAssistantMessageId { get; set; }

        /// <summary>
        /// <para>The list of result messages on the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;messageId&quot;:&quot;msg-22&quot;,&quot;role&quot;:&quot;assistant&quot;,&quot;content&quot;:&quot;Summarize reasons by position&quot;,&quot;status&quot;:&quot;COMPLETED&quot;,&quot;createdAt&quot;:&quot;2026-12-14T01:00:00Z&quot;}]</para>
        /// </summary>
        [NameInMap("items")]
        [Validation(Required=false)]
        public List<ListSessionScanMessagesResponseBodyItems> Items { get; set; }
        public class ListSessionScanMessagesResponseBodyItems : TeaModel {
            /// <summary>
            /// <para>The text content. The value cannot be empty and can contain up to 20,000 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Summarize reasons by position</para>
            /// </summary>
            [NameInMap("content")]
            [Validation(Required=false)]
            public string Content { get; set; }

            /// <summary>
            /// <para>The time when the record was created. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-14T01:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The candidates and source turn returned when the user is required to select a skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;sourceTurnId&quot;:&quot;gen-01&quot;,&quot;candidates&quot;:[{&quot;skillCode&quot;:&quot;sales-report&quot;,&quot;displayName&quot;:&quot;Sales report&quot;}]}</para>
            /// </summary>
            [NameInMap("creditConfirmation")]
            [Validation(Required=false)]
            public ListSessionScanMessagesResponseBodyItemsCreditConfirmation CreditConfirmation { get; set; }
            public class ListSessionScanMessagesResponseBodyItemsCreditConfirmation : TeaModel {
                /// <summary>
                /// <para>The list of target skills available for selection.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;skillCode&quot;:&quot;sales-report&quot;,&quot;displayName&quot;:&quot;Sales report&quot;}]</para>
                /// </summary>
                [NameInMap("candidates")]
                [Validation(Required=false)]
                public List<ListSessionScanMessagesResponseBodyItemsCreditConfirmationCandidates> Candidates { get; set; }
                public class ListSessionScanMessagesResponseBodyItemsCreditConfirmationCandidates : TeaModel {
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
                /// <para>The turn ID that generated the candidates, which is used as the confirmationTurnId during confirmation.</para>
                /// 
                /// <b>Example:</b>
                /// <para>gen-01</para>
                /// </summary>
                [NameInMap("sourceTurnId")]
                [Validation(Required=false)]
                public string SourceTurnId { get; set; }

            }

            /// <summary>
            /// <para>The turn ID of the custom analysis, which is used to locate the answer within the same execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gen-01</para>
            /// </summary>
            [NameInMap("generationId")]
            [Validation(Required=false)]
            public string GenerationId { get; set; }

            /// <summary>
            /// <para>The message ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>msg-22</para>
            /// </summary>
            [NameInMap("messageId")]
            [Validation(Required=false)]
            public string MessageId { get; set; }

            /// <summary>
            /// <para>The message role. A value of user indicates the questioner, and assistant indicates the assistant.</para>
            /// 
            /// <b>Example:</b>
            /// <para>assistant</para>
            /// </summary>
            [NameInMap("role")]
            [Validation(Required=false)]
            public string Role { get; set; }

            /// <summary>
            /// <para>The message status. A value of COMPLETED indicates that the message is completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>COMPLETED</para>
            /// </summary>
            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The error description. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The cursor used to retrieve earlier failed turns.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gen-03</para>
        /// </summary>
        [NameInMap("nextBeforeFailedGenerationId")]
        [Validation(Required=false)]
        public string NextBeforeFailedGenerationId { get; set; }

        /// <summary>
        /// <para>The cursor used to retrieve earlier messages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-21</para>
        /// </summary>
        [NameInMap("nextBeforeMessageId")]
        [Validation(Required=false)]
        public string NextBeforeMessageId { get; set; }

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
        /// <para>The failed turns that are not accepted by the generation service.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;generationId&quot;:&quot;gen-01&quot;,&quot;assistantMessageId&quot;:&quot;msg-22&quot;,&quot;generationStatus&quot;:&quot;SUCCESS&quot;,&quot;submitStatus&quot;:&quot;ACCEPTED&quot;}]</para>
        /// </summary>
        [NameInMap("unacceptedGenerations")]
        [Validation(Required=false)]
        public List<ListSessionScanMessagesResponseBodyUnacceptedGenerations> UnacceptedGenerations { get; set; }
        public class ListSessionScanMessagesResponseBodyUnacceptedGenerations : TeaModel {
            /// <summary>
            /// <para>The message ID of the assistant&quot;s answer in the current turn.</para>
            /// 
            /// <b>Example:</b>
            /// <para>msg-22</para>
            /// </summary>
            [NameInMap("assistantMessageId")]
            [Validation(Required=false)]
            public string AssistantMessageId { get; set; }

            /// <summary>
            /// <para>The time when the record was created. The time is displayed in UTC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-14T01:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The public failure reason. This parameter is empty if the generation is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Analysis materials are unavailable</para>
            /// </summary>
            [NameInMap("failureReason")]
            [Validation(Required=false)]
            public string FailureReason { get; set; }

            /// <summary>
            /// <para>The turn ID of the custom analysis, which is used to locate the answer within the same execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gen-01</para>
            /// </summary>
            [NameInMap("generationId")]
            [Validation(Required=false)]
            public string GenerationId { get; set; }

            /// <summary>
            /// <para>The generation status. Valid values: QUEUED (queued), RUNNING (generating), SUCCESS (successful), FAILED (failed), and CANCELLED (canceled).</para>
            /// 
            /// <b>Example:</b>
            /// <para>SUCCESS</para>
            /// </summary>
            [NameInMap("generationStatus")]
            [Validation(Required=false)]
            public string GenerationStatus { get; set; }

            /// <summary>
            /// <para>The processing phase of the generation in the current turn.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PREPARING</para>
            /// </summary>
            [NameInMap("phase")]
            [Validation(Required=false)]
            public string Phase { get; set; }

            /// <summary>
            /// <para>The original question content, which is visible only to the original questioner.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Summarize reasons by position</para>
            /// </summary>
            [NameInMap("question")]
            [Validation(Required=false)]
            public string Question { get; set; }

            /// <summary>
            /// <para>The acceptance status of the generation request. A value of PENDING indicates pending acceptance, and ACCEPTED indicates accepted.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ACCEPTED</para>
            /// </summary>
            [NameInMap("submitStatus")]
            [Validation(Required=false)]
            public string SubmitStatus { get; set; }

        }

    }

}
