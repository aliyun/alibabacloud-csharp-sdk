// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateSessionScanTaskRequest : TeaModel {
        /// <summary>
        /// <para>The technical names of the positions. An empty array indicates no restrictions on positions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sales&quot;]</para>
        /// </summary>
        [NameInMap("agents")]
        [Validation(Required=false)]
        public List<string> Agents { get; set; }

        /// <summary>
        /// <para>Specifies whether to select all positions. Default value: true when no positions are specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("allPositions")]
        [Validation(Required=false)]
        public bool? AllPositions { get; set; }

        /// <summary>
        /// <para>The analysis configuration. Required for custom analysis. Disabled for semantic optimization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;scenario&quot;:&quot;FEEDBACK&quot;,&quot;prompt&quot;:&quot;Summarize the reasons for user thumbs-down&quot;}</para>
        /// </summary>
        [NameInMap("analysis")]
        [Validation(Required=false)]
        public CreateSessionScanTaskRequestAnalysis Analysis { get; set; }
        public class CreateSessionScanTaskRequestAnalysis : TeaModel {
            /// <summary>
            /// <para>The model tier. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>LIGHT: Lightweight.</description></item>
            /// <item><description>STANDARD: Standard (default).</description></item>
            /// <item><description>FLAGSHIP: Flagship.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>STANDARD</para>
            /// </summary>
            [NameInMap("modelTier")]
            [Validation(Required=false)]
            public string ModelTier { get; set; }

            /// <summary>
            /// <para>The analysis prompt. This parameter cannot be empty and can contain up to 20,000 characters.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Summarize the reasons for user thumbs-down</para>
            /// </summary>
            [NameInMap("prompt")]
            [Validation(Required=false)]
            public string Prompt { get; set; }

            /// <summary>
            /// <para>The IDs of the accessible reference files. Maximum: 20.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;file-01&quot;]</para>
            /// </summary>
            [NameInMap("referenceFileIds")]
            [Validation(Required=false)]
            public List<string> ReferenceFileIds { get; set; }

            /// <summary>
            /// <para>The analysis scenario. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>GENERAL: General analysis (default).</description></item>
            /// <item><description>FEEDBACK: Thumbs-up/thumbs-down analysis.</description></item>
            /// <item><description>CREDIT: Actual deduction analysis.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FEEDBACK</para>
            /// </summary>
            [NameInMap("scenario")]
            [Validation(Required=false)]
            public string Scenario { get; set; }

            /// <summary>
            /// <para>The ordered text and skill reference segments. Maximum: 100.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;type&quot;:&quot;text&quot;,&quot;content&quot;:&quot;Summarize the reasons by position&quot;}]</para>
            /// </summary>
            [NameInMap("segments")]
            [Validation(Required=false)]
            public List<CreateSessionScanTaskRequestAnalysisSegments> Segments { get; set; }
            public class CreateSessionScanTaskRequestAnalysisSegments : TeaModel {
                /// <summary>
                /// <para>The text content. This parameter cannot be empty and can contain up to 20,000 characters.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Summarize the reasons by position</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <para>The display name of the skill reference segment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sales report</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The unique code of the skill.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sales-report</para>
                /// </summary>
                [NameInMap("skillCode")]
                [Validation(Required=false)]
                public string SkillCode { get; set; }

                /// <summary>
                /// <para>The reference segment type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>text: Text.</description></item>
                /// <item><description>skill: Skill.</description></item>
                /// </list>
                /// <para>This parameter is required.</para>
                /// 
                /// <b>Example:</b>
                /// <para>text</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The referenced skill codes. Maximum: 20. Must be consistent with the ordered reference segments.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;sales-report&quot;]</para>
            /// </summary>
            [NameInMap("skillCodes")]
            [Validation(Required=false)]
            public List<string> SkillCodes { get; set; }

            /// <summary>
            /// <para>The skill code to be analyzed. Can only be specified for CREDIT analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales-report</para>
            /// </summary>
            [NameInMap("targetSkillCode")]
            [Validation(Required=false)]
            public string TargetSkillCode { get; set; }

        }

        /// <summary>
        /// <para>The analysis type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SEMANTIC: Semantic optimization.</description></item>
        /// <item><description>CUSTOM_ANALYSIS: Custom analysis.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CUSTOM_ANALYSIS</para>
        /// </summary>
        [NameInMap("analysisType")]
        [Validation(Required=false)]
        public string AnalysisType { get; set; }

        /// <summary>
        /// <para>The platform application token issued by the console. If specified, the task is executed as the user identified by opsUserId or opsUserCode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>wn_app_xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("appToken")]
        [Validation(Required=false)]
        public string AppToken { get; set; }

        /// <summary>
        /// <para>The execution mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MANUAL: Manual.</description></item>
        /// <item><description>SCHEDULED: Scheduled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MANUAL</para>
        /// </summary>
        [NameInMap("executionMode")]
        [Validation(Required=false)]
        public string ExecutionMode { get; set; }

        /// <summary>
        /// <para>The fixed time window. Required for manual tasks. The interval between the start and end time must be greater than zero and no more than 30 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;start&quot;:&quot;2026-12-12T00:00:00Z&quot;,&quot;end&quot;:&quot;2026-12-13T00:00:00Z&quot;}</para>
        /// </summary>
        [NameInMap("fixedWindow")]
        [Validation(Required=false)]
        public CreateSessionScanTaskRequestFixedWindow FixedWindow { get; set; }
        public class CreateSessionScanTaskRequestFixedWindow : TeaModel {
            /// <summary>
            /// <para>The exclusive end time in ISO 8601 format with time zone.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-13T00:00:00Z</para>
            /// </summary>
            [NameInMap("end")]
            [Validation(Required=false)]
            public string End { get; set; }

            /// <summary>
            /// <para>The inclusive start time in ISO 8601 format with time zone.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-12T00:00:00Z</para>
            /// </summary>
            [NameInMap("start")]
            [Validation(Required=false)]
            public string Start { get; set; }

        }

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
        /// <para>Specifies whether to include collaboration groups. Default value: true when no positions are specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("includeCollaboration")]
        [Validation(Required=false)]
        public bool? IncludeCollaboration { get; set; }

        /// <summary>
        /// <para>The number of additional retries after an execution failure. Valid values: 1 to 5. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("maxRetryCount")]
        [Validation(Required=false)]
        public int? MaxRetryCount { get; set; }

        /// <summary>
        /// <para>The task name. The name must be 1 to 30 characters in length after leading and trailing spaces are removed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Weekly feedback analysis</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The proxy user identifier that corresponds to the identifier configured in the application credential, such as winnexo_uid, source_uid, or a user attribute code. Specify either this parameter or opsUserId. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The proxy user identifier that corresponds to the identifier configured in the application credential, such as winnexo_uid, source_uid, or a user attribute code. Specify either this parameter or opsUserCode. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The idempotency key for the same submission. Must be 1 to 128 characters in length. Use the original value for retries and a new value for new operations.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b67af4b4-23e9-4384-8bb1-1199fd2b67c4</para>
        /// </summary>
        [NameInMap("requestKey")]
        [Validation(Required=false)]
        public string RequestKey { get; set; }

        /// <summary>
        /// <para>The scheduling plan required for scheduled nodes. Scheduling is based on UTC+8.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;frequency&quot;:&quot;WEEKLY&quot;,&quot;weekday&quot;:1,&quot;runTime&quot;:&quot;09:00&quot;,&quot;lookbackDays&quot;:7}</para>
        /// </summary>
        [NameInMap("schedule")]
        [Validation(Required=false)]
        public CreateSessionScanTaskRequestSchedule Schedule { get; set; }
        public class CreateSessionScanTaskRequestSchedule : TeaModel {
            /// <summary>
            /// <para>The schedule frequency. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DAILY: Daily.</description></item>
            /// <item><description>WEEKLY: Weekly.</description></item>
            /// </list>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WEEKLY</para>
            /// </summary>
            [NameInMap("frequency")]
            [Validation(Required=false)]
            public string Frequency { get; set; }

            /// <summary>
            /// <para>The number of days to look back. Valid values: 1 to 30. Default value: 1 for daily schedules and 7 for weekly schedules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("lookbackDays")]
            [Validation(Required=false)]
            public int? LookbackDays { get; set; }

            /// <summary>
            /// <para>The runtime in UTC+8. Format: HH:mm.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>09:00</para>
            /// </summary>
            [NameInMap("runTime")]
            [Validation(Required=false)]
            public string RunTime { get; set; }

            /// <summary>
            /// <para>The schedule time zone. Fixed to Asia/Shanghai.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Asia/Shanghai</para>
            /// </summary>
            [NameInMap("timezone")]
            [Validation(Required=false)]
            public string Timezone { get; set; }

            /// <summary>
            /// <para>The day of the week. Valid values: 1 to 7, which represent Monday to Sunday. Required only for weekly schedules.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("weekday")]
            [Validation(Required=false)]
            public int? Weekday { get; set; }

        }

        /// <summary>
        /// <para>The session scope. The union of personal and workspace scopes. At least one scope must be enabled.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;personal&quot;:{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}}</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public CreateSessionScanTaskRequestScope Scope { get; set; }
        public class CreateSessionScanTaskRequestScope : TeaModel {
            /// <summary>
            /// <para>The workspace session scope. If not specified, this scope is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public CreateSessionScanTaskRequestScopeGroup Group { get; set; }
            public class CreateSessionScanTaskRequestScopeGroup : TeaModel {
                /// <summary>
                /// <para>The conversation types. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CHAT: Regular conversation.</description></item>
                /// <item><description>SKILL: Skill conversation.</description></item>
                /// <item><description>AUTOMATION: Automation conversation.
                /// If left empty, no restrictions apply.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;CHAT&quot;]</para>
                /// </summary>
                [NameInMap("conversationTypes")]
                [Validation(Required=false)]
                public List<string> ConversationTypes { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable this scope. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The feedback users for thumbs-up/thumbs-down analysis. Maximum: 200. If left empty, no restrictions apply.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]</para>
                /// </summary>
                [NameInMap("feedbackUsers")]
                [Validation(Required=false)]
                public List<CreateSessionScanTaskRequestScopeGroupFeedbackUsers> FeedbackUsers { get; set; }
                public class CreateSessionScanTaskRequestScopeGroupFeedbackUsers : TeaModel {
                    /// <summary>
                    /// <para>The feedback channel. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>PC: Platform user.</description></item>
                    /// <item><description>DINGTALK: DingTalk user.</description></item>
                    /// </list>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PC</para>
                    /// </summary>
                    [NameInMap("channel")]
                    [Validation(Required=false)]
                    public string Channel { get; set; }

                    /// <summary>
                    /// <para>The feedback user identifier within the channel.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123</para>
                    /// </summary>
                    [NameInMap("userId")]
                    [Validation(Required=false)]
                    public string UserId { get; set; }

                }

                /// <summary>
                /// <para>The initiator identifiers. If left empty, no restrictions apply. This parameter is disabled for thumbs-up/thumbs-down analysis.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;123&quot;]</para>
                /// </summary>
                [NameInMap("initiators")]
                [Validation(Required=false)]
                public List<string> Initiators { get; set; }

            }

            /// <summary>
            /// <para>The personal session scope. If not specified, this scope is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}</para>
            /// </summary>
            [NameInMap("personal")]
            [Validation(Required=false)]
            public CreateSessionScanTaskRequestScopePersonal Personal { get; set; }
            public class CreateSessionScanTaskRequestScopePersonal : TeaModel {
                /// <summary>
                /// <para>The conversation types. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CHAT: Regular conversation.</description></item>
                /// <item><description>SKILL: Skill conversation.</description></item>
                /// <item><description>AUTOMATION: Automation conversation.
                /// If left empty, no restrictions apply.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;CHAT&quot;]</para>
                /// </summary>
                [NameInMap("conversationTypes")]
                [Validation(Required=false)]
                public List<string> ConversationTypes { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable this scope. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The feedback users for thumbs-up/thumbs-down analysis. Maximum: 200. If left empty, no restrictions apply.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]</para>
                /// </summary>
                [NameInMap("feedbackUsers")]
                [Validation(Required=false)]
                public List<CreateSessionScanTaskRequestScopePersonalFeedbackUsers> FeedbackUsers { get; set; }
                public class CreateSessionScanTaskRequestScopePersonalFeedbackUsers : TeaModel {
                    /// <summary>
                    /// <para>The feedback channel. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>PC: Platform user.</description></item>
                    /// <item><description>DINGTALK: DingTalk user.</description></item>
                    /// </list>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PC</para>
                    /// </summary>
                    [NameInMap("channel")]
                    [Validation(Required=false)]
                    public string Channel { get; set; }

                    /// <summary>
                    /// <para>The feedback user identifier within the channel.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123</para>
                    /// </summary>
                    [NameInMap("userId")]
                    [Validation(Required=false)]
                    public string UserId { get; set; }

                }

                /// <summary>
                /// <para>The initiator identifiers. If left empty, no restrictions apply. This parameter is disabled for thumbs-up/thumbs-down analysis.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;123&quot;]</para>
                /// </summary>
                [NameInMap("initiators")]
                [Validation(Required=false)]
                public List<string> Initiators { get; set; }

            }

        }

        /// <summary>
        /// <para>Specifies whether to submit the task for immediate first execution after creation. Default value: false. Can only be enabled for manual tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("startImmediately")]
        [Validation(Required=false)]
        public bool? StartImmediately { get; set; }

        /// <summary>
        /// <para>The tenant ID. This is a common parameter. If not specified, the default tenant of the caller is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
