// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class RespondAgentActionResponseBody : TeaModel {
        /// <summary>
        /// <para>The response result.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public RespondAgentActionResponseBodyData Data { get; set; }
        public class RespondAgentActionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the responded action.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exec:01J5ZKQ8M7N2P4R6T8V0W2X4Y6</para>
            /// </summary>
            [NameInMap("actionId")]
            [Validation(Required=false)]
            public string ActionId { get; set; }

            /// <summary>
            /// <para>The action category. Valid values: exec, plugin, and question.</para>
            /// 
            /// <b>Example:</b>
            /// <para>exec</para>
            /// </summary>
            [NameInMap("approvalKind")]
            [Validation(Required=false)]
            public string ApprovalKind { get; set; }

            /// <summary>
            /// <para>The conversation ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456789012****#cn-shanghai#1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
            /// </summary>
            [NameInMap("conversationId")]
            [Validation(Required=false)]
            public string ConversationId { get; set; }

            /// <summary>
            /// <para>The effective decision. For approval actions, the value is allow-once or deny. For question actions, the value is resolved.</para>
            /// 
            /// <b>Example:</b>
            /// <para>allow-once</para>
            /// </summary>
            [NameInMap("decision")]
            [Validation(Required=false)]
            public string Decision { get; set; }

            /// <summary>
            /// <para>The detailed result of the action processing. If the response fails, this field contains the failure reason. Examples include empty_answer (no answer is provided for a question action) and unsupported_decision (the approval decision is not accepted, and allowedDecisions is returned to list the valid values).</para>
            /// </summary>
            [NameInMap("response")]
            [Validation(Required=false)]
            public RespondAgentActionResponseBodyDataResponse Response { get; set; }
            public class RespondAgentActionResponseBodyDataResponse : TeaModel {
                /// <summary>
                /// <para>The action ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>exec:01J5ZKQ8M7N2P4R6T8V0W2X4Y6</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The failure reason. For example, empty_answer indicates that no option or text answer was provided for a question action, and unsupported_decision indicates that the approval decision is not within the accepted range.</para>
                /// 
                /// <b>Example:</b>
                /// <para>empty_answer</para>
                /// </summary>
                [NameInMap("reason")]
                [Validation(Required=false)]
                public string Reason { get; set; }

                /// <summary>
                /// <para>The action processing status, such as resolved.</para>
                /// 
                /// <b>Example:</b>
                /// <para>resolved</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

            }

            /// <summary>
            /// <para>The agent run ID to which the action belongs. If no run is associated, an empty string is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>9f8e7d6c5b4a39281706f5e4d3c2b1a0</para>
            /// </summary>
            [NameInMap("runId")]
            [Validation(Required=false)]
            public string RunId { get; set; }

            /// <summary>
            /// <para>Indicates whether the action was successfully responded to.</para>
            /// </summary>
            [NameInMap("success")]
            [Validation(Required=false)]
            public bool? Success { get; set; }

        }

        /// <summary>
        /// <para>The error code. This field is not returned if the call is successful. If the call fails, a specific error code is returned to help locate the cause of the error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InvalidParameter</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. This field is not returned if the call is successful. If the call fails, a human-readable error description is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified parameter is invalid.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The business status code. This field is not returned if the call is successful. If the call fails, the corresponding HTTP error code is returned, such as 400, 403, 404, or 500.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID, which uniquely identifies the request and can be used for troubleshooting and log correlation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A3F5B7C9-1D2E-4F6A-8B9C-0D1E2F3A4B5C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
