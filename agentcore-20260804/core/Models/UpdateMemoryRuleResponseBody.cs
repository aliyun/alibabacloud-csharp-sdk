// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateMemoryRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The code returned for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The processing result of the request.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateMemoryRuleResponseBodyData Data { get; set; }
        public class UpdateMemoryRuleResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The creation time in RFC 3339 format with a time zone.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-23T10:00:00Z</para>
            /// </summary>
            [NameInMap("createdAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The description of the memory rule. The description can be up to 1,024 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Extract long-term preferences explicitly expressed by the user</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>Specifies whether the rule is enabled.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The unique identifier of the memory store.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ms-2f5f9c5a8d0e4c3b</para>
            /// </summary>
            [NameInMap("memoryStoreId")]
            [Validation(Required=false)]
            public string MemoryStoreId { get; set; }

            /// <summary>
            /// <para>The name of the memory rule. The name must be 1 to 128 characters in length.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Long-term preferences</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The unique ID of the memory rule.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rule-2f5f9c5a8d0e4c3b</para>
            /// </summary>
            [NameInMap("ruleId")]
            [Validation(Required=false)]
            public string RuleId { get; set; }

            /// <summary>
            /// <para>The memory extraction strategy, including the strategy type and custom extraction requirements.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("strategy")]
            [Validation(Required=false)]
            public UpdateMemoryRuleResponseBodyDataStrategy Strategy { get; set; }
            public class UpdateMemoryRuleResponseBodyDataStrategy : TeaModel {
                /// <summary>
                /// <para>The custom extraction requirements used to limit the content to be retained. If a conflict occurs with the memory store extraction instruction, this rule takes precedence. Non-empty instructions are not supported for the auto type.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Retain only long-term preferences explicitly expressed by the user</para>
                /// </summary>
                [NameInMap("instruction")]
                [Validation(Required=false)]
                public string Instruction { get; set; }

                /// <summary>
                /// <para>The type of the memory extraction strategy. Valid values: auto (automatic extraction, which currently generates semantic memories), semantic (semantic memory), skill (skill memory), user_profile (user preference), and session_summary (session summary).</para>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>auto</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The custom conditions returned after default values are populated. Extraction is triggered when any condition is met. This field is not returned when the system default policy is used.</para>
            /// </summary>
            [NameInMap("trigger")]
            [Validation(Required=false)]
            public UpdateMemoryRuleResponseBodyDataTrigger Trigger { get; set; }
            public class UpdateMemoryRuleResponseBodyDataTrigger : TeaModel {
                /// <summary>
                /// <para>The time interval after which extraction is triggered. Timing starts when the server receives the earliest message to be extracted in the same session. Subsequent messages do not reset the timer. Extraction is not triggered if there are no messages to be extracted. Unit: seconds. Valid values: 10 to 3,000. Default value: 20.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>false</c>
                /// </summary>
                [NameInMap("intervalSeconds")]
                [Validation(Required=false)]
                public int? IntervalSeconds { get; set; }

                /// <summary>
                /// <para>The threshold for the cumulative number of messages to be extracted in the same session. Each message is counted once, regardless of the role and message type. Valid values: 1 to 50. Default value: 6.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>false</c>
                /// </summary>
                [NameInMap("messageCount")]
                [Validation(Required=false)]
                public int? MessageCount { get; set; }

                /// <summary>
                /// <para>The threshold for the cumulative number of tokens in the text of messages to be extracted in the same session. Valid values: 100 to 500,000. Default value: 5,000.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1024</para>
                /// 
                /// <b>if can be null:</b>
                /// <c>false</c>
                /// </summary>
                [NameInMap("tokenCount")]
                [Validation(Required=false)]
                public int? TokenCount { get; set; }

            }

            /// <summary>
            /// <para>The last update time in RFC 3339 format with a time zone.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-09-23T10:00:00Z</para>
            /// </summary>
            [NameInMap("updatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code returned for the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The description of the request processing result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request. Provide this value when troubleshooting API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A00000-0000-0000-0000-000000000001</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
