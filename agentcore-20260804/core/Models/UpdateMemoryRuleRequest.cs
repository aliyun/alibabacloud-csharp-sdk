// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateMemoryRuleRequest : TeaModel {
        /// <summary>
        /// <para>The request body for this operation.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateMemoryRuleRequestBody Body { get; set; }
        public class UpdateMemoryRuleRequestBody : TeaModel {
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
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The name of the memory rule. The name must be 1 to 128 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Long-term preferences</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The memory extraction strategy, including the strategy type and custom extraction requirements.</para>
            /// </summary>
            [NameInMap("strategy")]
            [Validation(Required=false)]
            public UpdateMemoryRuleRequestBodyStrategy Strategy { get; set; }
            public class UpdateMemoryRuleRequestBodyStrategy : TeaModel {
                /// <summary>
                /// <para>The extraction requirements to update. If omitted, the original value is retained. If an empty string is provided, the value is cleared. The auto type does not support non-empty instructions. When switching to auto, you must clear existing instructions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Retain only long-term preferences explicitly expressed by the user</para>
                /// </summary>
                [NameInMap("instruction")]
                [Validation(Required=false)]
                public string Instruction { get; set; }

                /// <summary>
                /// <para>The type of the memory extraction strategy. Valid values: auto (automatic extraction, which currently generates semantic memories), semantic (semantic memory), skill (skill memory), user_profile (user preference), and session_summary (session summary).</para>
                /// 
                /// <b>Example:</b>
                /// <para>auto</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The newly configured conditions replace the existing conditions. Extraction is triggered when any condition is met. If omitted, the original settings are retained. If {} is passed, the system default policy is restored.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("trigger")]
            [Validation(Required=false)]
            public UpdateMemoryRuleRequestBodyTrigger Trigger { get; set; }
            public class UpdateMemoryRuleRequestBodyTrigger : TeaModel {
                /// <summary>
                /// <para>Timing starts from the first new message in the same session. Extraction is triggered after the specified time elapses. Valid values: 10 to 3000.</para>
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
                /// <para>Extraction is triggered when the cumulative number of new messages in the same session reaches the specified threshold. Valid values: 1 to 50.</para>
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
                /// <para>Extraction is triggered when the cumulative number of tokens in the text of new messages within the same session reaches the specified threshold. Valid values: 100 to 500000. If the message count is not configured simultaneously, extraction is also triggered when the cumulative number of messages reaches 100.</para>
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

        }

    }

}
