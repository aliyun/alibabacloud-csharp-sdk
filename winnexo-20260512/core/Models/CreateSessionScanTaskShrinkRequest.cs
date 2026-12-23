// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateSessionScanTaskShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The technical names of the positions. An empty array indicates no restrictions on positions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;sales&quot;]</para>
        /// </summary>
        [NameInMap("agents")]
        [Validation(Required=false)]
        public string AgentsShrink { get; set; }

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
        public string AnalysisShrink { get; set; }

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
        public string FixedWindowShrink { get; set; }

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
        public string ScheduleShrink { get; set; }

        /// <summary>
        /// <para>The session scope. The union of personal and workspace scopes. At least one scope must be enabled.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;personal&quot;:{&quot;enabled&quot;:true,&quot;feedbackUsers&quot;:[{&quot;channel&quot;:&quot;PC&quot;,&quot;userId&quot;:&quot;123&quot;}]}}</para>
        /// </summary>
        [NameInMap("scope")]
        [Validation(Required=false)]
        public string ScopeShrink { get; set; }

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
