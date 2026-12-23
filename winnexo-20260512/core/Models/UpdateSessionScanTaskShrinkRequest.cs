// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class UpdateSessionScanTaskShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The technical names of the positions. If an empty array is passed, all positions are included by default.</para>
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
        /// <para>The analysis configuration required for custom analysis. This parameter is disabled for semantic optimization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;scenario&quot;:&quot;FEEDBACK&quot;,&quot;prompt&quot;:&quot;Summarize the reasons for user thumbs-down&quot;}</para>
        /// </summary>
        [NameInMap("analysis")]
        [Validation(Required=false)]
        public string AnalysisShrink { get; set; }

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
        public string ScopeShrink { get; set; }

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
