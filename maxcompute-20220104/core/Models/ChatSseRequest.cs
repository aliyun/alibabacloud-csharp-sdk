// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ChatSseRequest : TeaModel {
        /// <summary>
        /// <para>The type of the agent. Valid values: MaxAgent (default, MaxCompute intelligent assistant) and DataAgent (data analytics agent).</para>
        /// 
        /// <b>Example:</b>
        /// <para>DataAgent</para>
        /// </summary>
        [NameInMap("agentType")]
        [Validation(Required=false)]
        public string AgentType { get; set; }

        /// <summary>
        /// <para>The analysis mode of DataAgent. Valid values: standard (standard mode, where the agent directly reasons and calls tools to complete the analysis) and deep (deep analysis mode, which delegates execution to the deep analysis engine). If you leave this parameter empty, the default mode is used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>standard</para>
        /// </summary>
        [NameInMap("analysisMode")]
        [Validation(Required=false)]
        public string AnalysisMode { get; set; }

        /// <summary>
        /// <para>The ID of an existing analysis run. The value is a 32-character lowercase hexadecimal string. This parameter is used only to re-initiate an interpretation for a completed analysis run. This parameter cannot be used together with prompt, commandId, reportOnCompletion, or the deep mode. Otherwise, a 400 error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9f8e7d6c5b4a39281706f5e4d3c2b1a0</para>
        /// </summary>
        [NameInMap("analysisRunId")]
        [Validation(Required=false)]
        public string AnalysisRunId { get; set; }

        /// <summary>
        /// <para>The unique identifier for a multi-turn conversation. Conversations with the same chatId share the same context. The value must start with a lowercase letter or a digit, and can contain lowercase letters, digits, underscores (_), and hyphens (-). The length is 1 to 64 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1ee04bea-0488-46b6-b85b-827e3cd37e55</para>
        /// </summary>
        [NameInMap("chatId")]
        [Validation(Required=false)]
        public string ChatId { get; set; }

        /// <summary>
        /// <para>The ID of the preset command. This parameter is used to directly trigger a published command or Solutions workflow. You can call the GetAgentCommands operation to query active commands. When commandId is specified, the analysis pattern and node input are determined by the command definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>task.analyze</para>
        /// </summary>
        [NameInMap("commandId")]
        [Validation(Required=false)]
        public string CommandId { get; set; }

        /// <summary>
        /// <para>The JSON string passed when starting a new standard DataAgent conversation in a dashboard. The value can be up to 32,768 characters in length. It includes the dashboard ID <c>dashboardId</c>, current version <c>version</c>, operation intent <c>intent</c> (<c>read</c> for interpretation, <c>modify</c> for modification), and optional <c>clientFilters</c> (up to 40 items). You must also provide <c>prompt</c>, set <c>agentType</c> to <c>DataAgent</c>, and omit the command, run ID, and automatic report options.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;dashboardId&quot;:&quot;01J8ZYK0Q4M5N6P7R8S9T0V1W2&quot;,&quot;version&quot;:1,&quot;intent&quot;:&quot;read&quot;}</para>
        /// </summary>
        [NameInMap("dashboardContext")]
        [Validation(Required=false)]
        public string DashboardContext { get; set; }

        /// <summary>
        /// <para>The name of the MaxCompute project. This parameter is used to specify the project context for the current conversation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>odps_project</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The identifier of the project schema model. The server does not use this parameter in the current version. Specifying this parameter does not affect the call result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("projectSchemaModel")]
        [Validation(Required=false)]
        public string ProjectSchemaModel { get; set; }

        /// <summary>
        /// <para>The user&quot;s question. This parameter can be left empty when used with commandId, as the task input is provided by the preset command.</para>
        /// 
        /// <b>Example:</b>
        /// <para>What projects do I have</para>
        /// </summary>
        [NameInMap("prompt")]
        [Validation(Required=false)]
        public string Prompt { get; set; }

        /// <summary>
        /// <para>Specifies whether to automatically generate an interpretation report after the command execute is completed. If you set this parameter to true, commandId must point to a Solutions workflow. Otherwise, a 400 error is returned. Default value: false.</para>
        /// </summary>
        [NameInMap("reportOnCompletion")]
        [Validation(Required=false)]
        public bool? ReportOnCompletion { get; set; }

        /// <summary>
        /// <para>The name of the MaxCompute schema. This parameter is used to specify the schema context for the current conversation in the three-level model (project.schema.table).</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("schemaName")]
        [Validation(Required=false)]
        public string SchemaName { get; set; }

        /// <summary>
        /// <para>The ID of the semantic pack. This parameter is used to specify the semantic pack context for DataAgent analysis. This parameter is optional. If you leave this parameter empty, no semantic pack is specified.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pack-sales</para>
        /// </summary>
        [NameInMap("semanticPackId")]
        [Validation(Required=false)]
        public string SemanticPackId { get; set; }

        /// <summary>
        /// <para>The identifier of the call source. This parameter is passed to the agent context along with the request to mark the channel from which the current conversation is initiated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>openapi</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The workflow operation request. The value is a JSON string. This parameter is used to submit structured confirmation information for trial runs or full executions. The gateway verifies the confirmation ID, plan version, and source run record. This parameter is not required for regular conversations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;action&quot;:&quot;sample&quot;,&quot;confirmation&quot;:{&quot;id&quot;:&quot;550e8400-e29b-41d4-a716-446655440000&quot;,&quot;planVersion&quot;:&quot;<saved plan version>&quot;}}</para>
        /// </summary>
        [NameInMap("workflowRequest")]
        [Validation(Required=false)]
        public string WorkflowRequest { get; set; }

    }

}
