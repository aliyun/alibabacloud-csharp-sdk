// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateMemoryRuleRequest : TeaModel {
        /// <summary>
        /// <para>The request body for this operation.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateMemoryRuleRequestBody Body { get; set; }
        public class CreateMemoryRuleRequestBody : TeaModel {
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
            /// <para>Specifies whether the rule is enabled. If this parameter is omitted during creation, the default value is true.</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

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
            /// <para>The memory extraction strategy, which includes the strategy type and custom extraction requirements.</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("strategy")]
            [Validation(Required=false)]
            public CreateMemoryRuleRequestBodyStrategy Strategy { get; set; }
            public class CreateMemoryRuleRequestBodyStrategy : TeaModel {
                /// <summary>
                /// <para>The custom extraction requirements used to restrict the content to be retained. If a conflict occurs with the extraction instructions of the memory store, the settings of this rule prevail. The auto type does not support non-empty instructions.</para>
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
            /// <para>If this parameter is omitted or an empty object {} is passed, the system default strategy is used. For a non-empty object, missing conditions are filled with default values (6 messages, 5,000 tokens, and 20 seconds). Extraction is triggered when any condition is met.</para>
            /// 
            /// <b>if can be null:</b>
            /// <c>false</c>
            /// </summary>
            [NameInMap("trigger")]
            [Validation(Required=false)]
            public CreateMemoryRuleRequestBodyTrigger Trigger { get; set; }
            public class CreateMemoryRuleRequestBodyTrigger : TeaModel {
                /// <summary>
                /// <para>Timing starts when the server receives the earliest pending message in the same session, and extraction is triggered when the specified interval is reached. Subsequent messages do not reset the timer. Extraction is not triggered when there are no pending messages. Unit: seconds. Valid values: 10 to 3,000. Default value: 20.</para>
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
                /// <para>Extraction is triggered when the cumulative number of pending messages in the same session reaches this threshold. Each message is counted once, regardless of the role and message type. Valid values: 1 to 50. Default value: 6.</para>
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
                /// <para>Extraction is triggered when the cumulative number of tokens in the text of pending messages in the same session reaches this threshold. Valid values: 100 to 500,000. Default value: 5,000.</para>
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
