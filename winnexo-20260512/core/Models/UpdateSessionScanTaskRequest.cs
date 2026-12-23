// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class UpdateSessionScanTaskRequest : TeaModel {
        /// <summary>
        /// <para>The technical names of the positions. If an empty array is passed, all positions are included by default.</para>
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
        /// <para>The analysis configuration required for custom analysis. This parameter is disabled for semantic optimization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;scenario&quot;:&quot;FEEDBACK&quot;,&quot;prompt&quot;:&quot;Summarize the reasons for user thumbs-down&quot;}</para>
        /// </summary>
        [NameInMap("analysis")]
        [Validation(Required=false)]
        public UpdateSessionScanTaskRequestAnalysis Analysis { get; set; }
        public class UpdateSessionScanTaskRequestAnalysis : TeaModel {
            /// <summary>
            /// <para>The model tier. Valid values: LIGHT for lightweight, STANDARD for standard (default), and FLAGSHIP for flagship.</para>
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
            /// <para>The IDs of the accessible reference files. A maximum of 20 IDs can be specified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;file-01&quot;]</para>
            /// </summary>
            [NameInMap("referenceFileIds")]
            [Validation(Required=false)]
            public List<string> ReferenceFileIds { get; set; }

            /// <summary>
            /// <para>The analysis scenario. Valid values: GENERAL for general analysis (default), FEEDBACK for thumbs-up and thumbs-down analysis, and CREDIT for actual deduction analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>FEEDBACK</para>
            /// </summary>
            [NameInMap("scenario")]
            [Validation(Required=false)]
            public string Scenario { get; set; }

            /// <summary>
            /// <para>The ordered text and skill reference segments. A maximum of 100 segments can be specified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;type&quot;:&quot;text&quot;,&quot;content&quot;:&quot;Summarize the reasons by position&quot;}]</para>
            /// </summary>
            [NameInMap("segments")]
            [Validation(Required=false)]
            public List<UpdateSessionScanTaskRequestAnalysisSegments> Segments { get; set; }
            public class UpdateSessionScanTaskRequestAnalysisSegments : TeaModel {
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
                /// <para>The type of the reference segment. Valid values: text for text and skill for skill.</para>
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
            /// <para>The codes of the referenced skills. A maximum of 20 codes can be specified, which must be consistent with the ordered reference segments.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;sales-report&quot;]</para>
            /// </summary>
            [NameInMap("skillCodes")]
            [Validation(Required=false)]
            public List<string> SkillCodes { get; set; }

            /// <summary>
            /// <para>The code of the skill to be analyzed. This parameter can be specified only for CREDIT analysis.</para>
            /// 
            /// <b>Example:</b>
            /// <para>sales-report</para>
            /// </summary>
            [NameInMap("targetSkillCode")]
            [Validation(Required=false)]
            public string TargetSkillCode { get; set; }

        }

        /// <summary>
        /// <para>The analysis type. Valid values: SEMANTIC for semantic optimization and CUSTOM_ANALYSIS for custom analysis.</para>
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
        /// <para>Specifies whether to confirm the upgrade of the data extraction criteria for historical scans. Default value: false. This feature is enabled only after confirmation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("confirmScopeChange")]
        [Validation(Required=false)]
        public bool? ConfirmScopeChange { get; set; }

        /// <summary>
        /// <para>The ID of the task definition, which is returned by the create or list task operation. The value is a positive integer in text format.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("definitionId")]
        [Validation(Required=false)]
        public string DefinitionId { get; set; }

        /// <summary>
        /// <para>The execution mode. Only manual tasks can be updated. Set the value to MANUAL.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MANUAL</para>
        /// </summary>
        [NameInMap("executionMode")]
        [Validation(Required=false)]
        public string ExecutionMode { get; set; }

        /// <summary>
        /// <para>The fixed time window required for manual tasks. The interval between the start time and end time must be greater than zero and no more than 30 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;start&quot;:&quot;2026-12-12T00:00:00Z&quot;,&quot;end&quot;:&quot;2026-12-13T00:00:00Z&quot;}</para>
        /// </summary>
        [NameInMap("fixedWindow")]
        [Validation(Required=false)]
        public UpdateSessionScanTaskRequestFixedWindow FixedWindow { get; set; }
        public class UpdateSessionScanTaskRequestFixedWindow : TeaModel {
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
        /// <para>The name of the task. The name must be 1 to 30 characters in length after leading and trailing spaces are removed.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Weekly feedback analysis</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The identifier value of the proxy user, which corresponds to the identifier configured in the application credentials, such as winnexo_uid, source_uid, or user attribute code. Specify either this parameter or opsUserId. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>alice</para>
        /// </summary>
        [NameInMap("opsUserCode")]
        [Validation(Required=false)]
        public string OpsUserCode { get; set; }

        /// <summary>
        /// <para>The identifier value of the proxy user, which corresponds to the identifier configured in the application credentials, such as winnexo_uid, source_uid, or user attribute code. Specify either this parameter or opsUserCode. If both are specified, opsUserId takes precedence.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("opsUserId")]
        [Validation(Required=false)]
        public string OpsUserId { get; set; }

        /// <summary>
        /// <para>The session scope. The union of personal and workspace scopes. At least one scope must be enabled.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;personal&quot;:{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}}</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public UpdateSessionScanTaskRequestScope Scope { get; set; }
        public class UpdateSessionScanTaskRequestScope : TeaModel {
            /// <summary>
            /// <para>The workspace session scope. If not specified, this scope is disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}</para>
            /// </summary>
            [NameInMap("group")]
            [Validation(Required=false)]
            public UpdateSessionScanTaskRequestScopeGroup Group { get; set; }
            public class UpdateSessionScanTaskRequestScopeGroup : TeaModel {
                /// <summary>
                /// <para>The conversation types. Valid values: CHAT for regular conversations, SKILL for skill conversations, and AUTOMATION for automation conversations. If left empty, all types are included.</para>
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
                /// <para>The users who provide feedback for thumbs-up and thumbs-down analysis. A maximum of 200 users can be specified. If left empty, all users are included.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]</para>
                /// </summary>
                [NameInMap("feedbackUsers")]
                [Validation(Required=false)]
                public List<UpdateSessionScanTaskRequestScopeGroupFeedbackUsers> FeedbackUsers { get; set; }
                public class UpdateSessionScanTaskRequestScopeGroupFeedbackUsers : TeaModel {
                    /// <summary>
                    /// <para>The feedback channel. Valid values: PC for platform users and DINGTALK for DingTalk users.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PC</para>
                    /// </summary>
                    [NameInMap("channel")]
                    [Validation(Required=false)]
                    public string Channel { get; set; }

                    /// <summary>
                    /// <para>The identifier of the user who provides feedback within the channel.</para>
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
                /// <para>The identifiers of the initiators. If left empty, all initiators are included. This parameter is disabled for thumbs-up and thumbs-down analysis.</para>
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
            public UpdateSessionScanTaskRequestScopePersonal Personal { get; set; }
            public class UpdateSessionScanTaskRequestScopePersonal : TeaModel {
                /// <summary>
                /// <para>The conversation types. Valid values: CHAT for regular conversations, SKILL for skill conversations, and AUTOMATION for automation conversations. If left empty, all types are included.</para>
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
                /// <para>The users who provide feedback for thumbs-up and thumbs-down analysis. A maximum of 200 users can be specified. If left empty, all users are included.</para>
                /// 
                /// <b>Example:</b>
                /// <para>[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]</para>
                /// </summary>
                [NameInMap("feedbackUsers")]
                [Validation(Required=false)]
                public List<UpdateSessionScanTaskRequestScopePersonalFeedbackUsers> FeedbackUsers { get; set; }
                public class UpdateSessionScanTaskRequestScopePersonalFeedbackUsers : TeaModel {
                    /// <summary>
                    /// <para>The feedback channel. Valid values: PC for platform users and DINGTALK for DingTalk users.</para>
                    /// <para>This parameter is required.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>PC</para>
                    /// </summary>
                    [NameInMap("channel")]
                    [Validation(Required=false)]
                    public string Channel { get; set; }

                    /// <summary>
                    /// <para>The identifier of the user who provides feedback within the channel.</para>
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
                /// <para>The identifiers of the initiators. If left empty, all initiators are included. This parameter is disabled for thumbs-up and thumbs-down analysis.</para>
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
        /// <para>The tenant ID. This is a common parameter. If not specified, the default tenant of the caller is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

        /// <summary>
        /// <para>The current version of the task. When updating, pass the version number returned by the most recent query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public int? Version { get; set; }

    }

}
