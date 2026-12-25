// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateAgentRequest : TeaModel {
        /// <summary>
        /// <para>The list of child agents that can be called by this agent.</para>
        /// </summary>
        [NameInMap("CallableAgents")]
        [Validation(Required=false)]
        public List<CreateAgentRequestCallableAgents> CallableAgents { get; set; }
        public class CreateAgentRequestCallableAgents : TeaModel {
            /// <summary>
            /// <para>The name of the agent.</para>
            /// 
            /// <b>Example:</b>
            /// <para>agent-1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The description of the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Data analytics assistant</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name of the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>My Assistant</para>
        /// </summary>
        [NameInMap("DisplayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The optional workspace environment variables. They take effect for new managed sessions after the agent is published. Both keys and values are strings. Variables are stored in plaintext. Do not store secrets or other sensitive information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;reportMode&quot;:&quot;compact&quot;}</para>
        /// </summary>
        [NameInMap("EnvVars")]
        [Validation(Required=false)]
        public Dictionary<string, string> EnvVars { get; set; }

        /// <summary>
        /// <para>The list of expert suite references.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Source&quot;:&quot;OFFICIAL&quot;,&quot;SuiteId&quot;:&quot;dataworks-data-analysis-extension&quot;},{&quot;SuiteId&quot;:&quot;suite_example&quot;,&quot;Version&quot;:1}]</para>
        /// </summary>
        [NameInMap("ExpertSuites")]
        [Validation(Required=false)]
        public List<CreateAgentRequestExpertSuites> ExpertSuites { get; set; }
        public class CreateAgentRequestExpertSuites : TeaModel {
            /// <summary>
            /// <para>The source of the expert suite.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OFFICIAL</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The ID of the expert suite.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dataworks-data-analysis-extension</para>
            /// </summary>
            [NameInMap("SuiteId")]
            [Validation(Required=false)]
            public string SuiteId { get; set; }

            /// <summary>
            /// <para>The published version number of the custom expert suite.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public int? Version { get; set; }

            /// <summary>
            /// <para>The version selection expression.</para>
            /// 
            /// <b>Example:</b>
            /// <para>^1.2.3</para>
            /// </summary>
            [NameInMap("VersionSelector")]
            [Validation(Required=false)]
            public string VersionSelector { get; set; }

        }

        /// <summary>
        /// <para>Saves the default model, execution mode, and reasoning effort for the agent. Each field is independently optional. When passed together with the legacy Model, the fields filled in this object override the corresponding legacy values.</para>
        /// </summary>
        [NameInMap("InitialConfigOptions")]
        [Validation(Required=false)]
        public CreateAgentRequestInitialConfigOptions InitialConfigOptions { get; set; }
        public class CreateAgentRequestInitialConfigOptions : TeaModel {
            /// <summary>
            /// <para>The default execution mode. Valid values: plan, default, auto-edit, auto, and yolo.</para>
            /// 
            /// <b>Example:</b>
            /// <para>plan</para>
            /// </summary>
            [NameInMap("Mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The identifier of the model used by default by the agent. The actual model selection is based on the available models in the catalog at execution time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>qwen4-max</para>
            /// </summary>
            [NameInMap("Model")]
            [Validation(Required=false)]
            public string Model { get; set; }

            /// <summary>
            /// <para>The default reasoning effort. Valid values: none, default, low, medium, high, xhigh, and max.</para>
            /// 
            /// <b>Example:</b>
            /// <para>high</para>
            /// </summary>
            [NameInMap("ReasoningEffort")]
            [Validation(Required=false)]
            public string ReasoningEffort { get; set; }

        }

        /// <summary>
        /// <para>The extended metadata in key-value pairs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Metadata")]
        [Validation(Required=false)]
        public Dictionary<string, object> Metadata { get; set; }

        /// <summary>
        /// <para>The model configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///           &quot;modelName&quot;: &quot;dataworks-public-bailian/qwen-max&quot;
        ///         }</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public Dictionary<string, object> Model { get; set; }

        /// <summary>
        /// <para>The name of the agent. The name must be unique within the current account.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-agent</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>Specifies whether to publish immediately after creation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Saves the draft and then requests publication.</description></item>
        /// <item><description>false or omitted: Only saves the draft.
        /// Saving and publishing are not atomic operations. If publishing fails, the draft may already exist. Call GetAgent to read it back before retrying.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("PublishImmediately")]
        [Validation(Required=false)]
        public bool? PublishImmediately { get; set; }

        /// <summary>
        /// <para>The list of skill references. Official references only include Source=OFFICIAL and SkillId. Custom references use Name, and can explicitly specify an existing integer Version. Official references do not carry version selection fields.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Source&quot;:&quot;OFFICIAL&quot;,&quot;SkillId&quot;:&quot;dataworks-semantic&quot;}]</para>
        /// </summary>
        [NameInMap("Skills")]
        [Validation(Required=false)]
        public List<CreateAgentRequestSkills> Skills { get; set; }
        public class CreateAgentRequestSkills : TeaModel {
            /// <summary>
            /// <para>The name of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>skill-1</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The ID of the official skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dataworks-semantic</para>
            /// </summary>
            [NameInMap("SkillId")]
            [Validation(Required=false)]
            public string SkillId { get; set; }

            /// <summary>
            /// <para>The source of the skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OFFICIAL</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>The published version number of the custom skill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Version")]
            [Validation(Required=false)]
            public int? Version { get; set; }

            /// <summary>
            /// <para>The version selection expression.</para>
            /// 
            /// <b>Example:</b>
            /// <para>^1.2.3</para>
            /// </summary>
            [NameInMap("VersionSelector")]
            [Validation(Required=false)]
            public string VersionSelector { get; set; }

        }

        /// <summary>
        /// <para>The system prompt.</para>
        /// 
        /// <b>Example:</b>
        /// <para>You are a data analytics assistant.</para>
        /// </summary>
        [NameInMap("SystemPrompt")]
        [Validation(Required=false)]
        public string SystemPrompt { get; set; }

        /// <summary>
        /// <para>The list of tool references. Uses the same tool type configuration as UpdateAgent. Each item must specify Kind and the corresponding configuration, and cannot only specify Name. The MCP service and tool names in the examples should be replaced with real values available to the current identity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;Kind&quot;:&quot;MCP_TOOLSET&quot;,&quot;McpServerName&quot;:&quot;mcp-a&quot;,&quot;McpItems&quot;:[&quot;only-this-tool&quot;]}]</para>
        /// </summary>
        [NameInMap("Tools")]
        [Validation(Required=false)]
        public List<CreateAgentRequestTools> Tools { get; set; }
        public class CreateAgentRequestTools : TeaModel {
            /// <summary>
            /// <para>The name of the built-in toolset. Required when Kind is BUILTIN_TOOLSET. Use a name supported by the target server. Omit when Kind is MCP_TOOLSET.</para>
            /// 
            /// <b>Example:</b>
            /// <para>web_search</para>
            /// </summary>
            [NameInMap("BuiltinName")]
            [Validation(Required=false)]
            public string BuiltinName { get; set; }

            /// <summary>
            /// <para>The tool type. A valid tool reference must specify BUILTIN_TOOLSET or MCP_TOOLSET. For the former, BuiltinName must also be specified. For the latter, McpServerName must also be specified. The target server validates the reference based on the tool type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MCP_TOOLSET</para>
            /// </summary>
            [NameInMap("Kind")]
            [Validation(Required=false)]
            public string Kind { get; set; }

            /// <summary>
            /// <para>The list of selected MCP tool names. If this parameter is omitted or an empty array is passed, no filtering by tool name is performed. Each item must be the name of a tool that actually exists in the target service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[&quot;only-this-tool&quot;]</para>
            /// </summary>
            [NameInMap("McpItems")]
            [Validation(Required=false)]
            public List<string> McpItems { get; set; }

            /// <summary>
            /// <para>The MCP service name. This parameter is required when Kind is MCP_TOOLSET. The service must be one that the current caller has permission to reference and that has an available published version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mcp-a</para>
            /// </summary>
            [NameInMap("McpServerName")]
            [Validation(Required=false)]
            public string McpServerName { get; set; }

            /// <summary>
            /// <para>A reserved field for the legacy model. Specifying Name alone does not constitute a valid tool configuration and cannot replace Kind, BuiltinName, or McpServerName.</para>
            /// 
            /// <b>Example:</b>
            /// <para>search_tables</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

        }

        /// <summary>
        /// <para>The visibility level.<br>
        /// <c>TENANT</c>: Visible within the account.<br>
        /// <c>PROJECT</c>: Visible to specified projects.<br>
        /// <c>USER</c>: Visible to specified users.</para>
        /// 
        /// <b>Example:</b>
        /// <para>TENANT</para>
        /// </summary>
        [NameInMap("Visibility")]
        [Validation(Required=false)]
        public string Visibility { get; set; }

        /// <summary>
        /// <para>The visibility scope. The corresponding fields are used based on Visibility.</para>
        /// </summary>
        [NameInMap("VisibilityScope")]
        [Validation(Required=false)]
        public CreateAgentRequestVisibilityScope VisibilityScope { get; set; }
        public class CreateAgentRequestVisibilityScope : TeaModel {
            /// <summary>
            /// <para>The list of IDs of projects to which the agent is visible. This parameter takes effect when Visibility is <c>PROJECT</c>.</para>
            /// </summary>
            [NameInMap("ProjectIds")]
            [Validation(Required=false)]
            public List<string> ProjectIds { get; set; }

            /// <summary>
            /// <para>The list of IDs of users to whom the agent is visible. This parameter takes effect when Visibility is <c>USER</c>.</para>
            /// </summary>
            [NameInMap("UserIds")]
            [Validation(Required=false)]
            public List<string> UserIds { get; set; }

        }

    }

}
