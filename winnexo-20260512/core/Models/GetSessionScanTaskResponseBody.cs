// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class GetSessionScanTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The technical names of the positions. If you pass an empty array, all positions are included by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sales&quot;]</para>
        /// </summary>
        [NameInMap("agents")]
        [Validation(Required=false)]
        public List<string> Agents { get; set; }

        /// <summary>
        /// <para>Specifies whether to select all positions. If no position is specified, this feature is enabled by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("allPositions")]
        [Validation(Required=false)]
        public bool? AllPositions { get; set; }

        /// <summary>
        /// <para>The analysis configuration required for custom analysis. This field is disabled for semantic optimization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;scenario&quot;:&quot;FEEDBACK&quot;,&quot;prompt&quot;:&quot;Summarize the reasons why users give a thumbs-down&quot;}</para>
        /// </summary>
        [NameInMap("analysis")]
        [Validation(Required=false)]
        public GetSessionScanTaskResponseBodyAnalysis Analysis { get; set; }
        public class GetSessionScanTaskResponseBodyAnalysis : TeaModel {
            /// <summary>
            /// <para>The model tier. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>LIGHT: lightweight</description></item>
            /// <item><description>STANDARD: standard. This is the default value.</description></item>
            /// <item><description>FLAGSHIP: flagship</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>STANDARD</para>
            /// </summary>
            [NameInMap("modelTier")]
            [Validation(Required=false)]
            public string ModelTier { get; set; }

            /// <summary>
            /// <para>The analysis prompt. This field cannot be empty and can contain up to 20,000 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Summarize the reasons why users give a thumbs-down</para>
            /// </summary>
            [NameInMap("prompt")]
            [Validation(Required=false)]
            public string Prompt { get; set; }

            /// <summary>
            /// <para>The IDs of the accessible reference files. You can specify up to 20 IDs.</para>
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
            /// <item><description>GENERAL: general analysis. This is the default value.</description></item>
            /// <item><description>FEEDBACK: thumbs-up and thumbs-down analysis</description></item>
            /// <item><description>CREDIT: actual deduction analysis</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>FEEDBACK</para>
            /// </summary>
            [NameInMap("scenario")]
            [Validation(Required=false)]
            public string Scenario { get; set; }

            /// <summary>
            /// <para>The ordered text and skill reference segments. You can specify up to 100 segments.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;type&quot;:&quot;text&quot;,&quot;content&quot;:&quot;Summarize the reasons by position&quot;}]</para>
            /// </summary>
            [NameInMap("segments")]
            [Validation(Required=false)]
            public List<GetSessionScanTaskResponseBodyAnalysisSegments> Segments { get; set; }
            public class GetSessionScanTaskResponseBodyAnalysisSegments : TeaModel {
                /// <summary>
                /// <para>The text content. This field cannot be empty and can contain up to 20,000 characters.</para>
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
                /// <para>The type of the reference segment. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>text: text</description></item>
                /// <item><description>skill: skill</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>text</para>
                /// </summary>
                [NameInMap("type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The codes of the referenced skills. You can specify up to 20 codes, which must be consistent with the ordered reference segments.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;sales-report&quot;]</para>
            /// </summary>
            [NameInMap("skillCodes")]
            [Validation(Required=false)]
            public List<string> SkillCodes { get; set; }

            /// <summary>
            /// <para>The code of the skill to be analyzed. This field can be specified only for CREDIT analysis.</para>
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
        /// <item><description>SEMANTIC: semantic optimization</description></item>
        /// <item><description>CUSTOM_ANALYSIS: custom analysis</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CUSTOM_ANALYSIS</para>
        /// </summary>
        [NameInMap("analysisType")]
        [Validation(Required=false)]
        public string AnalysisType { get; set; }

        /// <summary>
        /// <para>The identifier of the reason why the operation cannot be performed. This field is empty when the operation can be performed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ANALYSIS_RESULT_NOT_READY</para>
        /// </summary>
        [NameInMap("blockedReason")]
        [Validation(Required=false)]
        public string BlockedReason { get; set; }

        /// <summary>
        /// <para>Specifies whether you are allowed to edit the current manual task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("canEdit")]
        [Validation(Required=false)]
        public bool? CanEdit { get; set; }

        /// <summary>
        /// <para>Specifies whether you are allowed to manually run the current manual task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("canRun")]
        [Validation(Required=false)]
        public bool? CanRun { get; set; }

        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A failure returns a backend error code, such as ERR.* or InvalidParameter.*.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The task definition ID returned by the create operation or the task list. The value must be a positive integer in string format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("definitionId")]
        [Validation(Required=false)]
        public string DefinitionId { get; set; }

        /// <summary>
        /// <para>The execution mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>MANUAL: manual execution</description></item>
        /// <item><description>SCHEDULED: scheduled execution</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>MANUAL</para>
        /// </summary>
        [NameInMap("executionMode")]
        [Validation(Required=false)]
        public string ExecutionMode { get; set; }

        /// <summary>
        /// <para>The fixed time window required for manual tasks. The interval between the start time and the end time must be greater than zero and cannot exceed 30 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;start&quot;:&quot;2026-12-12T00:00:00Z&quot;,&quot;end&quot;:&quot;2026-12-13T00:00:00Z&quot;}</para>
        /// </summary>
        [NameInMap("fixedWindow")]
        [Validation(Required=false)]
        public GetSessionScanTaskResponseBodyFixedWindow FixedWindow { get; set; }
        public class GetSessionScanTaskResponseBodyFixedWindow : TeaModel {
            /// <summary>
            /// <para>The exclusive end time in ISO 8601 format with time zone.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-13T00:00:00Z</para>
            /// </summary>
            [NameInMap("end")]
            [Validation(Required=false)]
            public string End { get; set; }

            /// <summary>
            /// <para>The inclusive start time in ISO 8601 format with time zone.</para>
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
        /// <para>Specifies whether to include collaboration groups. If no position is specified, this feature is enabled by default.</para>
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
        /// <para>The error description. This field is empty when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The task name. The name must be 1 to 30 characters in length after leading and trailing spaces are removed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Weekly feedback analysis</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The next scheduled execution time in UTC. This field is empty when the scheduled plan is disabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-21T01:00:00Z</para>
        /// </summary>
        [NameInMap("nextRunAt")]
        [Validation(Required=false)]
        public string NextRunAt { get; set; }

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
        /// <para>Specifies whether you need to confirm the change in the data extraction criteria for historical tasks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("requiresScopeConfirmation")]
        [Validation(Required=false)]
        public bool? RequiresScopeConfirmation { get; set; }

        /// <summary>
        /// <para>The analysis scenario. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>GENERAL: general analysis. This is the default value.</description></item>
        /// <item><description>FEEDBACK: thumbs-up and thumbs-down analysis</description></item>
        /// <item><description>CREDIT: actual deduction analysis</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FEEDBACK</para>
        /// </summary>
        [NameInMap("scenario")]
        [Validation(Required=false)]
        public string Scenario { get; set; }

        /// <summary>
        /// <para>The execution plan required for scheduled nodes. Scheduling is based on UTC+8.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;frequency&quot;:&quot;WEEKLY&quot;,&quot;weekday&quot;:1,&quot;runTime&quot;:&quot;09:00&quot;,&quot;lookbackDays&quot;:7}</para>
        /// </summary>
        [NameInMap("schedule")]
        [Validation(Required=false)]
        public GetSessionScanTaskResponseBodySchedule Schedule { get; set; }
        public class GetSessionScanTaskResponseBodySchedule : TeaModel {
            /// <summary>
            /// <para>The scheduling frequency. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>DAILY: every day</description></item>
            /// <item><description>WEEKLY: every week</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>WEEKLY</para>
            /// </summary>
            [NameInMap("frequency")]
            [Validation(Required=false)]
            public string Frequency { get; set; }

            /// <summary>
            /// <para>The number of days to look back. Valid values: 1 to 30. The default value is 1 for daily plans and 7 for weekly plans.</para>
            /// 
            /// <b>Example:</b>
            /// <para>7</para>
            /// </summary>
            [NameInMap("lookbackDays")]
            [Validation(Required=false)]
            public int? LookbackDays { get; set; }

            /// <summary>
            /// <para>The runtime in UTC+8. The format is HH:mm.</para>
            /// 
            /// <b>Example:</b>
            /// <para>09:00</para>
            /// </summary>
            [NameInMap("runTime")]
            [Validation(Required=false)]
            public string RunTime { get; set; }

            /// <summary>
            /// <para>The scheduling time zone. The value is fixed to Asia/Shanghai.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Asia/Shanghai</para>
            /// </summary>
            [NameInMap("timezone")]
            [Validation(Required=false)]
            public string Timezone { get; set; }

            /// <summary>
            /// <para>The day of the week. Valid values: 1 to 7, which represent Monday to Sunday. This field is required only for weekly plans.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("weekday")]
            [Validation(Required=false)]
            public int? Weekday { get; set; }

        }

        /// <summary>
        /// <para>Specifies whether the scheduled plan is enabled. If this feature is disabled, scheduled execution is not triggered.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("scheduleEnabled")]
        [Validation(Required=false)]
        public bool? ScheduleEnabled { get; set; }

        /// <summary>
        /// <para>The session scope. The union of personal and workspace scopes is used. At least one scope must be enabled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;personal&quot;:{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}}</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public GetSessionScanTaskResponseBodyScope Scope { get; set; }
        public class GetSessionScanTaskResponseBodyScope : TeaModel {
            /// <summary>
            /// <para>The workspace session scope. If this parameter is not specified, the workspace scope is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public GetSessionScanTaskResponseBodyScopeGroup Group { get; set; }
            public class GetSessionScanTaskResponseBodyScopeGroup : TeaModel {
                /// <summary>
                /// <para>The conversation types. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CHAT: regular conversation</description></item>
                /// <item><description>SKILL: skill conversation</description></item>
                /// <item><description>AUTOMATION: automation conversation
                /// If you leave this field empty, all conversation types are included.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;CHAT&quot;]</para>
                /// </summary>
                [NameInMap("conversationTypes")]
                [Validation(Required=false)]
                public List<string> ConversationTypes { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the personal scope. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The users who provide feedback for thumbs-up and thumbs-down analysis. You can specify up to 200 users. If you leave this field empty, all feedback users are included.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]</para>
                /// </summary>
                [NameInMap("feedbackUsers")]
                [Validation(Required=false)]
                public List<GetSessionScanTaskResponseBodyScopeGroupFeedbackUsers> FeedbackUsers { get; set; }
                public class GetSessionScanTaskResponseBodyScopeGroupFeedbackUsers : TeaModel {
                    /// <summary>
                    /// <para>The feedback channel. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>PC: platform user</description></item>
                    /// <item><description>DINGTALK: DingTalk user</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PC</para>
                    /// </summary>
                    [NameInMap("channel")]
                    [Validation(Required=false)]
                    public string Channel { get; set; }

                    /// <summary>
                    /// <para>The identifier of the feedback user within the channel.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123</para>
                    /// </summary>
                    [NameInMap("userId")]
                    [Validation(Required=false)]
                    public string UserId { get; set; }

                }

                /// <summary>
                /// <para>The initiator identifiers. If you leave this field empty, all initiators are included. This field is disabled for thumbs-up and thumbs-down analysis.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;123&quot;]</para>
                /// </summary>
                [NameInMap("initiators")]
                [Validation(Required=false)]
                public List<string> Initiators { get; set; }

            }

            /// <summary>
            /// <para>The personal session scope. If this parameter is not specified, the personal scope is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}</para>
            /// </summary>
            [NameInMap("personal")]
            [Validation(Required=false)]
            public GetSessionScanTaskResponseBodyScopePersonal Personal { get; set; }
            public class GetSessionScanTaskResponseBodyScopePersonal : TeaModel {
                /// <summary>
                /// <para>The conversation types. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CHAT: regular conversation</description></item>
                /// <item><description>SKILL: skill conversation</description></item>
                /// <item><description>AUTOMATION: automation conversation
                /// If you leave this field empty, all conversation types are included.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>[&quot;CHAT&quot;]</para>
                /// </summary>
                [NameInMap("conversationTypes")]
                [Validation(Required=false)]
                public List<string> ConversationTypes { get; set; }

                /// <summary>
                /// <para>Specifies whether to enable the personal scope. Default value: false.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enabled")]
                [Validation(Required=false)]
                public bool? Enabled { get; set; }

                /// <summary>
                /// <para>The users who provide feedback for thumbs-up and thumbs-down analysis. You can specify up to 200 users. If you leave this field empty, all feedback users are included.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]</para>
                /// </summary>
                [NameInMap("feedbackUsers")]
                [Validation(Required=false)]
                public List<GetSessionScanTaskResponseBodyScopePersonalFeedbackUsers> FeedbackUsers { get; set; }
                public class GetSessionScanTaskResponseBodyScopePersonalFeedbackUsers : TeaModel {
                    /// <summary>
                    /// <para>The feedback channel. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>PC: platform user</description></item>
                    /// <item><description>DINGTALK: DingTalk user</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PC</para>
                    /// </summary>
                    [NameInMap("channel")]
                    [Validation(Required=false)]
                    public string Channel { get; set; }

                    /// <summary>
                    /// <para>The identifier of the feedback user within the channel.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>123</para>
                    /// </summary>
                    [NameInMap("userId")]
                    [Validation(Required=false)]
                    public string UserId { get; set; }

                }

                /// <summary>
                /// <para>The initiator identifiers. If you leave this field empty, all initiators are included. This field is disabled for thumbs-up and thumbs-down analysis.</para>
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
        /// <para>The time criteria for data extraction. The time is calculated based on the conversation creation time, response time, or feedback time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FEEDBACK_TIME_V1</para>
        /// </summary>
        [NameInMap("scopeSemantics")]
        [Validation(Required=false)]
        public string ScopeSemantics { get; set; }

        /// <summary>
        /// <para>The most recent update time of the configuration. The time is displayed in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-14T01:00:00Z</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public string UpdatedAt { get; set; }

        /// <summary>
        /// <para>The current task version. When you update the task, pass the version number returned by the most recent query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public int? Version { get; set; }

    }

}
