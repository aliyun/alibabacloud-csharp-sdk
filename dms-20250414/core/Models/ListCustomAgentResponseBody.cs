// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms20250414.Models
{
    public class ListCustomAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned struct.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ListCustomAgentResponseBodyData Data { get; set; }
        public class ListCustomAgentResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of data content.</para>
            /// </summary>
            [NameInMap("Content")]
            [Validation(Required=false)]
            public List<ListCustomAgentResponseBodyDataContent> Content { get; set; }
            public class ListCustomAgentResponseBodyDataContent : TeaModel {
                /// <summary>
                /// <para>The type of the custom agent. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>Default: System-built-in custom agent.</description></item>
                /// <item><description>Common: Regular custom agent.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>Common</para>
                /// </summary>
                [NameInMap("AgentType")]
                [Validation(Required=false)]
                public string AgentType { get; set; }

                /// <summary>
                /// <para>The Alibaba Cloud parent account ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>16738266********</para>
                /// </summary>
                [NameInMap("AliyunParentId")]
                [Validation(Required=false)]
                public string AliyunParentId { get; set; }

                /// <summary>
                /// <para>The Alibaba Cloud account ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20372822********</para>
                /// </summary>
                [NameInMap("AliyunUid")]
                [Validation(Required=false)]
                public string AliyunUid { get; set; }

                /// <summary>
                /// <para>The callback configuration.</para>
                /// </summary>
                [NameInMap("CallbackConfig")]
                [Validation(Required=false)]
                public ListCustomAgentResponseBodyDataContentCallbackConfig CallbackConfig { get; set; }
                public class ListCustomAgentResponseBodyDataContentCallbackConfig : TeaModel {
                    /// <summary>
                    /// <para>The parameters to invoke the callback tool calling.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;ID&quot;:&quot;test&quot;}</para>
                    /// </summary>
                    [NameInMap("CallbackArgs")]
                    [Validation(Required=false)]
                    public string CallbackArgs { get; set; }

                    /// <summary>
                    /// <para>The prompt for generating parameters to invoke the callback tool calling.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>send report to <a href="mailto:123456@163.com">123456@163.com</a></para>
                    /// </summary>
                    [NameInMap("CallbackPrompt")]
                    [Validation(Required=false)]
                    public string CallbackPrompt { get; set; }

                    /// <summary>
                    /// <para>The timing to invoke the callback tool calling.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("CallbackTime")]
                    [Validation(Required=false)]
                    public int? CallbackTime { get; set; }

                    /// <summary>
                    /// <para>The callback tool identifier.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Mcp serverId (6te...g7a)</para>
                    /// </summary>
                    [NameInMap("ToolId")]
                    [Validation(Required=false)]
                    public string ToolId { get; set; }

                    /// <summary>
                    /// <para>The callback tool type.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Mcp</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The name of the creator.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HaoY*****</para>
                /// </summary>
                [NameInMap("CreatorUserName")]
                [Validation(Required=false)]
                public string CreatorUserName { get; set; }

                /// <summary>
                /// <para>The ID of the custom agent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>ca-4y3ca4khkcu**********ysf</para>
                /// </summary>
                [NameInMap("CustomAgentId")]
                [Validation(Required=false)]
                public string CustomAgentId { get; set; }

                /// <summary>
                /// <para>The current DMS unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("DMSUnit")]
                [Validation(Required=false)]
                public string DMSUnit { get; set; }

                /// <summary>
                /// <para>The specified data scope in JSON string format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{
                ///   &quot;tableFlag&quot; : true,
                ///   &quot;scope&quot; : &quot;personal&quot;,
                ///   &quot;personal&quot; : {
                ///     &quot;DataSourceType&quot; : &quot;remote_data_center&quot;,
                ///     &quot;FileId&quot; : &quot;f-5qlrwaw10<b><b><b><b>s3gpw1z&quot;,
                ///     &quot;Database&quot; : &quot;test</b></b></b>.xlsx&quot;,
                ///     &quot;Tables&quot; : [ &quot;Sheet1&quot; ],
                ///     &quot;TableIds&quot; : [ &quot;</b>****&quot; ],
                ///     &quot;RegionId&quot; : &quot;cn-hangzhou&quot;
                ///   }
                /// }</para>
                /// </summary>
                [NameInMap("DataJson")]
                [Validation(Required=false)]
                public string DataJson { get; set; }

                /// <summary>
                /// <para>Specifies whether the agent is displayed by default.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("DefaultAgent")]
                [Validation(Required=false)]
                public int? DefaultAgent { get; set; }

                /// <summary>
                /// <para>The description of the custom agent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Agent description</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The current DMS unit.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("DmsUnit")]
                [Validation(Required=false)]
                public string DmsUnit { get; set; }

                /// <summary>
                /// <para>The execution configuration.</para>
                /// </summary>
                [NameInMap("ExecutionConfig")]
                [Validation(Required=false)]
                public ListCustomAgentResponseBodyDataContentExecutionConfig ExecutionConfig { get; set; }
                public class ListCustomAgentResponseBodyDataContentExecutionConfig : TeaModel {
                    /// <summary>
                    /// <para>The tendency of the agent to ask follow-up questions to clarify requirements. <b>This parameter takes effect only when SkipAskHuman is set to false and SkipPlan is set to false</b>. Valid values: [0, 1].
                    /// The following are descriptions of some tendency values:</para>
                    /// <list type="bullet">
                    /// <item><description>0.0: Do not ask questions at all. The agent does not ask the user any questions, skips confirmation after generating the plan, and executes it directly.</description></item>
                    /// <item><description>0.1: Confirm the plan only. The agent confirms the generated plan only once and does not ask additional questions about requirements or details.</description></item>
                    /// <item><description>0.4: Ask questions when the task is blocked. The agent handles the task autonomously by default and asks questions only when the task cannot proceed or be completed.</description></item>
                    /// <item><description>0.7: Ask questions when key criteria are uncertain. The agent proactively asks questions when there are critical ambiguities in the objectives, scope, business criteria, or acceptance criteria.</description></item>
                    /// <item><description>1.0: Fully align throughout the process. The agent proactively clarifies requirements during planning and execution, and continuously confirms when encountering important ambiguities, assumptions, or solution branches.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>1.0</para>
                    /// </summary>
                    [NameInMap("ClarificationTendency")]
                    [Validation(Required=false)]
                    public double? ClarificationTendency { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to prohibit appending data sources during the session.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("ForbiddenAppendDataSource")]
                    [Validation(Required=false)]
                    public bool? ForbiddenAppendDataSource { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to disable user inquiries during the process.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("SkipAskHuman")]
                    [Validation(Required=false)]
                    public bool? SkipAskHuman { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to skip the plan confirmation step.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("SkipPlan")]
                    [Validation(Required=false)]
                    public bool? SkipPlan { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to skip all SQL confirmations.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>true</para>
                    /// </summary>
                    [NameInMap("SkipSqlConfirm")]
                    [Validation(Required=false)]
                    public bool? SkipSqlConfirm { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to skip the confirmation for generating the web report.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("SkipWebReportConfirm")]
                    [Validation(Required=false)]
                    public bool? SkipWebReportConfirm { get; set; }

                }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-12-11T14:04:32.000+00:00</para>
                /// </summary>
                [NameInMap("GmtCreated")]
                [Validation(Required=false)]
                public string GmtCreated { get; set; }

                /// <summary>
                /// <para>The modification time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-12-11T14:04:32.000+00:00</para>
                /// </summary>
                [NameInMap("GmtModified")]
                [Validation(Required=false)]
                public string GmtModified { get; set; }

                /// <summary>
                /// <para>The instructions.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Analysis framework:</para>
                /// <ol>
                /// <item><description>Monitor core metrics (GMV, order volume, UV, conversion rate) on a daily, weekly, and monthly basis, and analyze trend changes and year-over-year or month-over-month fluctuations.</description></item>
                /// <item><description>Segment data by new and returning customers, channels, and regions to identify growth drivers and weaknesses.</description></item>
                /// <item><description>Conduct funnel analysis based on the user behavior path (browse -&gt; add to cart -&gt; pay) to locate churn points</description></item>
                /// </ol>
                /// </summary>
                [NameInMap("Instruction")]
                [Validation(Required=false)]
                public string Instruction { get; set; }

                /// <summary>
                /// <para>Specifies whether a scheduled task is configured.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("IsScheduleTask")]
                [Validation(Required=false)]
                public bool? IsScheduleTask { get; set; }

                /// <summary>
                /// <para>The knowledge.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Core metric definitions:</para>
                /// <ol>
                /// <item><description>GMV (Gross Merchandise Volume) refers to the total order amount, including both paid and unpaid orders.</description></item>
                /// <item><description>Order volume refers to the number of valid orders placed per day.</description></item>
                /// <item><description>UV (Unique Visitors) refers to the number of deduplicated users who visit the website or app.</description></item>
                /// <item><description>Conversion rate = Number of paid orders / UV, which reflects the traffic conversion efficiency</description></item>
                /// </ol>
                /// </summary>
                [NameInMap("Knowledge")]
                [Validation(Required=false)]
                public string Knowledge { get; set; }

                /// <summary>
                /// <para>The external knowledge bases.</para>
                /// </summary>
                [NameInMap("KnowledgeConfigList")]
                [Validation(Required=false)]
                public List<ListCustomAgentResponseBodyDataContentKnowledgeConfigList> KnowledgeConfigList { get; set; }
                public class ListCustomAgentResponseBodyDataContentKnowledgeConfigList : TeaModel {
                    /// <summary>
                    /// <para>The access type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>mcp: Access through MCP.</description></item>
                    /// <item><description>dms_kb: Access through DMS knowledge base.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>mcp</para>
                    /// </summary>
                    [NameInMap("AccessType")]
                    [Validation(Required=false)]
                    public string AccessType { get; set; }

                    /// <summary>
                    /// <para>The knowledge base ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>kb-HZ-6anhdzx7hddf9*******obx</para>
                    /// </summary>
                    [NameInMap("KbUuid")]
                    [Validation(Required=false)]
                    public string KbUuid { get; set; }

                    /// <summary>
                    /// <para>The ID of the MCP server.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>nhdpt9adf6ac**********ca</para>
                    /// </summary>
                    [NameInMap("McpServerId")]
                    [Validation(Required=false)]
                    public string McpServerId { get; set; }

                }

                /// <summary>
                /// <para>The list of knowledge semantic configurations.</para>
                /// </summary>
                [NameInMap("KnowledgeSemanticConfigList")]
                [Validation(Required=false)]
                public List<ListCustomAgentResponseBodyDataContentKnowledgeSemanticConfigList> KnowledgeSemanticConfigList { get; set; }
                public class ListCustomAgentResponseBodyDataContentKnowledgeSemanticConfigList : TeaModel {
                    /// <summary>
                    /// <para>The DMS database ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>69293629</para>
                    /// </summary>
                    [NameInMap("DbId")]
                    [Validation(Required=false)]
                    public string DbId { get; set; }

                    /// <summary>
                    /// <para>The DMS instance ID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2979631</para>
                    /// </summary>
                    [NameInMap("InstanceId")]
                    [Validation(Required=false)]
                    public string InstanceId { get; set; }

                    /// <summary>
                    /// <para>The knowledge UUID.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>7ca8f50d78234******e87</para>
                    /// </summary>
                    [NameInMap("KnowledgeUuid")]
                    [Validation(Required=false)]
                    public string KnowledgeUuid { get; set; }

                    /// <summary>
                    /// <para>The knowledge semantic type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>sql_template: SQL template.</description></item>
                    /// <item><description>ossie_model: Ossie semantic view.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>sql_template</para>
                    /// </summary>
                    [NameInMap("Type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>20372822********</para>
                /// </summary>
                [NameInMap("Modifier")]
                [Validation(Required=false)]
                public string Modifier { get; set; }

                /// <summary>
                /// <para>The name of the modifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>HaoY*****</para>
                /// </summary>
                [NameInMap("ModifierUserName")]
                [Validation(Required=false)]
                public string ModifierUserName { get; set; }

                /// <summary>
                /// <para>The name of the custom agent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample agent name</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The next run time of the scheduled task.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1767715200</para>
                /// </summary>
                [NameInMap("NextRuntime")]
                [Validation(Required=false)]
                public long? NextRuntime { get; set; }

                /// <summary>
                /// <para>The offline time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-12-11T14:04:32.000+00:00</para>
                /// </summary>
                [NameInMap("OfflineTime")]
                [Validation(Required=false)]
                public string OfflineTime { get; set; }

                /// <summary>
                /// <para>The list of recommended questions.</para>
                /// <list type="bullet">
                /// <item><description>You can configure up to 10 recommended questions.</description></item>
                /// </list>
                /// </summary>
                [NameInMap("RecommendQuestionList")]
                [Validation(Required=false)]
                public List<string> RecommendQuestionList { get; set; }

                /// <summary>
                /// <para>The region.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cn-hangzhou</para>
                /// </summary>
                [NameInMap("Region")]
                [Validation(Required=false)]
                public string Region { get; set; }

                /// <summary>
                /// <para>The referenced historical session ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>99crainsjnve******vynid</para>
                /// </summary>
                [NameInMap("RelatedSessionId")]
                [Validation(Required=false)]
                public string RelatedSessionId { get; set; }

                /// <summary>
                /// <para>The release time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2025-12-11T14:04:32.000+00:00</para>
                /// </summary>
                [NameInMap("ReleaseTime")]
                [Validation(Required=false)]
                public string ReleaseTime { get; set; }

                /// <summary>
                /// <para>The scheduled task configuration.</para>
                /// </summary>
                [NameInMap("ScheduleTaskConfig")]
                [Validation(Required=false)]
                public ListCustomAgentResponseBodyDataContentScheduleTaskConfig ScheduleTaskConfig { get; set; }
                public class ListCustomAgentResponseBodyDataContentScheduleTaskConfig : TeaModel {
                    /// <summary>
                    /// <para>The cron expression for time-based scheduling.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0 0 0 ? * 1-7</para>
                    /// </summary>
                    [NameInMap("CronExpression")]
                    [Validation(Required=false)]
                    public string CronExpression { get; set; }

                    /// <summary>
                    /// <para>The question for the scheduled task.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Analyze this data and provide a brief report</para>
                    /// </summary>
                    [NameInMap("Query")]
                    [Validation(Required=false)]
                    public string Query { get; set; }

                    /// <summary>
                    /// <para>The ID of the referenced historical session.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>4m24*****mg7j2v</para>
                    /// </summary>
                    [NameInMap("RelatedSessionId")]
                    [Validation(Required=false)]
                    public string RelatedSessionId { get; set; }

                }

                /// <summary>
                /// <para>The status of the custom agent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RELEASED</para>
                /// </summary>
                [NameInMap("Status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The text report format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The text report requires all numbers to be written in Chinese characters instead of Arabic numerals</para>
                /// </summary>
                [NameInMap("TextReportConfig")]
                [Validation(Required=false)]
                public string TextReportConfig { get; set; }

                /// <summary>
                /// <para>The list of user-specified skills.</para>
                /// </summary>
                [NameInMap("UserSpecifiedSkillList")]
                [Validation(Required=false)]
                public List<string> UserSpecifiedSkillList { get; set; }

                /// <summary>
                /// <para>The web report format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The web report requires all numbers to be written in Chinese characters instead of Arabic numerals</para>
                /// </summary>
                [NameInMap("WebReportConfig")]
                [Validation(Required=false)]
                public string WebReportConfig { get; set; }

                /// <summary>
                /// <para>The web report theme. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>default: Default.</description></item>
                /// <item><description>journal: Journal.</description></item>
                /// <item><description>legacy: Legacy.</description></item>
                /// <item><description>neobrutalism: Neobrutalism.</description></item>
                /// <item><description>infographic: Infographic.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>default</para>
                /// </summary>
                [NameInMap("WebReportTheme")]
                [Validation(Required=false)]
                public string WebReportTheme { get; set; }

                /// <summary>
                /// <para>The workspace ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>56kv1pvl9uvt9**********bb</para>
                /// </summary>
                [NameInMap("WorkspaceId")]
                [Validation(Required=false)]
                public string WorkspaceId { get; set; }

            }

            /// <summary>
            /// <para>The page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>20</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TotalElements")]
            [Validation(Required=false)]
            public long? TotalElements { get; set; }

            /// <summary>
            /// <para>The total number of pages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("TotalPages")]
            [Validation(Required=false)]
            public long? TotalPages { get; set; }

        }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Specified parameter Tid is not valid.</para>
        /// </summary>
        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>67E910F2-4B62-5B0C-ACA3-7547695C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The request is successful.                                 </description></item>
        /// <item><description><b>false</b>: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
