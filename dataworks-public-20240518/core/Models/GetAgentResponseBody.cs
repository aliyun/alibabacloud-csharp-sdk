// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetAgentResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the agent.</para>
        /// </summary>
        [NameInMap("Agent")]
        [Validation(Required=false)]
        public GetAgentResponseBodyAgent Agent { get; set; }
        public class GetAgentResponseBodyAgent : TeaModel {
            /// <summary>
            /// <para>The definition version read in this request. When updating the current definition, use this value as the ExpectedVersion parameter of UpdateAgent to prevent overwriting new versions submitted by other callers. The version read from a historical snapshot does not represent the current version.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("AgentVersion")]
            [Validation(Required=false)]
            public int? AgentVersion { get; set; }

            /// <summary>
            /// <para>The list of callable sub-agents.</para>
            /// </summary>
            [NameInMap("CallableAgents")]
            [Validation(Required=false)]
            public List<GetAgentResponseBodyAgentCallableAgents> CallableAgents { get; set; }
            public class GetAgentResponseBodyAgentCallableAgents : TeaModel {
                /// <summary>
                /// <para>The sub-agent display name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sub-assistant</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The sub-agent name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sub-agent</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The sub-agent source.</para>
                /// 
                /// <b>Example:</b>
                /// <para>custom</para>
                /// </summary>
                [NameInMap("Source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The sub-agent version number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public int? Version { get; set; }

            }

            /// <summary>
            /// <para>The ID of the creator.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("CreatorId")]
            [Validation(Required=false)]
            public string CreatorId { get; set; }

            /// <summary>
            /// <para><b>The description.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>Data analytics assistant</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para><b>The display name.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>My assistant</para>
            /// </summary>
            [NameInMap("DisplayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>The workspace environment variables configured for this version. This field may not be returned if no variables are configured. Both keys and values are strings. Variables are stored in plaintext. Do not store secrets or other sensitive information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;reportMode&quot;:&quot;compact&quot;}</para>
            /// </summary>
            [NameInMap("EnvVars")]
            [Validation(Required=false)]
            public Dictionary<string, string> EnvVars { get; set; }

            /// <summary>
            /// <para>The expert suites associated with the agent definition, including fixed integer revision numbers or version selection policies. Official resources continue to use PackageVersion to indicate the artifact version.</para>
            /// </summary>
            [NameInMap("ExpertSuites")]
            [Validation(Required=false)]
            public List<GetAgentResponseBodyAgentExpertSuites> ExpertSuites { get; set; }
            public class GetAgentResponseBodyAgentExpertSuites : TeaModel {
                /// <summary>
                /// <para>If the suite is deleted, the published snapshot is missing, or the caller does not have permission to view it, the suite summary is not returned, and only the ID and version number are retained.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Data analytics expert capability set</para>
                /// </summary>
                [NameInMap("Description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>The display name of the bound version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Data analytics expert suite</para>
                /// </summary>
                [NameInMap("DisplayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The suite name of the bound version.</para>
                /// 
                /// <b>Example:</b>
                /// <para>analysis-suite</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Returns the fixed official artifact version when explicitly querying a published version of the agent. Not returned when querying a draft or a custom suite.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.1.0.202610211408</para>
                /// </summary>
                [NameInMap("PackageVersion")]
                [Validation(Required=false)]
                public string PackageVersion { get; set; }

                /// <summary>
                /// <para>An optional suite summary field. Not returned by current new DataAgent applications. A missing value does not indicate version 0. This field cannot be used as the Version parameter for UpdateAgent and must be omitted during write-back. For the fixed version of an official artifact, read PackageVersion.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1.2.0</para>
                /// </summary>
                [NameInMap("SemanticVersion")]
                [Validation(Required=false)]
                public string SemanticVersion { get; set; }

                /// <summary>
                /// <para>OFFICIAL indicates an official catalog resource. Omitted or DB indicates a personal or enterprise resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OFFICIAL</para>
                /// </summary>
                [NameInMap("Source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The expert suite ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>suite_example</para>
                /// </summary>
                [NameInMap("SuiteId")]
                [Validation(Required=false)]
                public string SuiteId { get; set; }

                /// <summary>
                /// <para>Returned only for personal or enterprise suites when a fixed integer version is explicitly specified. Not returned for official suites. An unreturned value does not mean 0. If the SDK initializes the default integer to 0, it must be omitted during write-back. For official items, only Source and SuiteId are written back. Do not pass Version, VersionSelector, SemanticVersion, or PackageVersion.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public int? Version { get; set; }

                /// <summary>
                /// <para>Returned only for personal or enterprise resources to indicate the saved version selection policy. This parameter is mutually exclusive with the fixed integer Version and does not represent the specific revision actually loaded in a session. Not returned for official resources.</para>
                /// 
                /// <b>Example:</b>
                /// <para>^1.2.3</para>
                /// </summary>
                [NameInMap("VersionSelector")]
                [Validation(Required=false)]
                public string VersionSelector { get; set; }

            }

            /// <summary>
            /// <para>The creation time (millisecond timestamp).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1780555634000</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public long? GmtCreateTime { get; set; }

            /// <summary>
            /// <para>The last modified time (millisecond timestamp).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1780555634000</para>
            /// </summary>
            [NameInMap("GmtModifiedTime")]
            [Validation(Required=false)]
            public long? GmtModifiedTime { get; set; }

            /// <summary>
            /// <para>The normalized default values for the agent. Sessions and single-turn prompts can override these values by field.</para>
            /// </summary>
            [NameInMap("InitialConfigOptions")]
            [Validation(Required=false)]
            public GetAgentResponseBodyAgentInitialConfigOptions InitialConfigOptions { get; set; }
            public class GetAgentResponseBodyAgentInitialConfigOptions : TeaModel {
                /// <summary>
                /// <para>The default execution mode.</para>
                /// 
                /// <b>Example:</b>
                /// <para>plan</para>
                /// </summary>
                [NameInMap("Mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The default model identifier.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen4-max</para>
                /// </summary>
                [NameInMap("Model")]
                [Validation(Required=false)]
                public string Model { get; set; }

                /// <summary>
                /// <para>The default reasoning effort.</para>
                /// 
                /// <b>Example:</b>
                /// <para>high</para>
                /// </summary>
                [NameInMap("ReasoningEffort")]
                [Validation(Required=false)]
                public string ReasoningEffort { get; set; }

            }

            /// <summary>
            /// <para><b>The extended metadata.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>{}</para>
            /// </summary>
            [NameInMap("Metadata")]
            [Validation(Required=false)]
            public Dictionary<string, object> Metadata { get; set; }

            /// <summary>
            /// <para><b>The model configuration.</b></para>
            /// </summary>
            [NameInMap("Model")]
            [Validation(Required=false)]
            public GetAgentResponseBodyAgentModel Model { get; set; }
            public class GetAgentResponseBodyAgentModel : TeaModel {
                /// <summary>
                /// <para>The additional configuration for the model.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("Config")]
                [Validation(Required=false)]
                public Dictionary<string, object> Config { get; set; }

                /// <summary>
                /// <para>The maximum number of output tokens per request.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8192</para>
                /// </summary>
                [NameInMap("MaxTokens")]
                [Validation(Required=false)]
                public int? MaxTokens { get; set; }

                /// <summary>
                /// <para>The model name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>qwen3-max</para>
                /// </summary>
                [NameInMap("ModelName")]
                [Validation(Required=false)]
                public string ModelName { get; set; }

                /// <summary>
                /// <para>Indicates whether streaming output is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("Stream")]
                [Validation(Required=false)]
                public bool? Stream { get; set; }

                /// <summary>
                /// <para>The sampling temperature.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Temperature")]
                [Validation(Required=false)]
                public double? Temperature { get; set; }

                /// <summary>
                /// <para>The top-P value for nucleus sampling.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("TopP")]
                [Validation(Required=false)]
                public double? TopP { get; set; }

            }

            /// <summary>
            /// <para>The ID of the last modifier.</para>
            /// 
            /// <b>Example:</b>
            /// <para>123456</para>
            /// </summary>
            [NameInMap("ModifierId")]
            [Validation(Required=false)]
            public string ModifierId { get; set; }

            /// <summary>
            /// <para><b>The agent name.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>my-agent</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The environment dependencies required for runtime.</para>
            /// </summary>
            [NameInMap("RequiredRuntime")]
            [Validation(Required=false)]
            public List<string> RequiredRuntime { get; set; }

            /// <summary>
            /// <para>The list of skills.</para>
            /// </summary>
            [NameInMap("Skills")]
            [Validation(Required=false)]
            public List<GetAgentResponseBodyAgentSkills> Skills { get; set; }
            public class GetAgentResponseBodyAgentSkills : TeaModel {
                /// <summary>
                /// <para>The skill name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>my-skill</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>Returns the fixed official artifact version when querying a published snapshot by specifying AgentVersion. Not returned when querying a draft or a custom skill.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0.6.0.202608201110</para>
                /// </summary>
                [NameInMap("PackageVersion")]
                [Validation(Required=false)]
                public string PackageVersion { get; set; }

                /// <summary>
                /// <para>The official skill ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>dataworks-semantic</para>
                /// </summary>
                [NameInMap("SkillId")]
                [Validation(Required=false)]
                public string SkillId { get; set; }

                /// <summary>
                /// <para>OFFICIAL indicates an official catalog resource. Omitted or DB indicates an existing personal or enterprise resource.</para>
                /// 
                /// <b>Example:</b>
                /// <para>OFFICIAL</para>
                /// </summary>
                [NameInMap("Source")]
                [Validation(Required=false)]
                public string Source { get; set; }

                /// <summary>
                /// <para>The skill version number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public int? Version { get; set; }

                /// <summary>
                /// <para>Returned only for personal or enterprise resources to indicate the saved version selection policy. This parameter is mutually exclusive with the fixed integer Version and does not represent the specific revision actually loaded in a session. Not returned for official resources.</para>
                /// 
                /// <b>Example:</b>
                /// <para>^1.2.3</para>
                /// </summary>
                [NameInMap("VersionSelector")]
                [Validation(Required=false)]
                public string VersionSelector { get; set; }

            }

            /// <summary>
            /// <para><b>The system prompt.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>You are a data analytics assistant.</para>
            /// </summary>
            [NameInMap("SystemPrompt")]
            [Validation(Required=false)]
            public string SystemPrompt { get; set; }

            /// <summary>
            /// <para><b>The list of tools.</b></para>
            /// </summary>
            [NameInMap("Tools")]
            [Validation(Required=false)]
            public List<GetAgentResponseBodyAgentTools> Tools { get; set; }
            public class GetAgentResponseBodyAgentTools : TeaModel {
                /// <summary>
                /// <para><b>The built-in tool name. Valid only when Kind is <c>builtin</c>.</b></para>
                /// 
                /// <b>Example:</b>
                /// <para>builtin_sql</para>
                /// </summary>
                [NameInMap("BuiltinName")]
                [Validation(Required=false)]
                public string BuiltinName { get; set; }

                /// <summary>
                /// <para><b>The tool type.</b></para>
                /// 
                /// <b>Example:</b>
                /// <para>builtin</para>
                /// </summary>
                [NameInMap("Kind")]
                [Validation(Required=false)]
                public string Kind { get; set; }

                /// <summary>
                /// <para><b>The selected MCP tool items. Valid only when Kind is <c>mcp</c>.</b></para>
                /// </summary>
                [NameInMap("McpItems")]
                [Validation(Required=false)]
                public List<string> McpItems { get; set; }

                /// <summary>
                /// <para><b>The name of the associated MCP server. Valid only when Kind is <c>mcp</c>.</b></para>
                /// 
                /// <b>Example:</b>
                /// <para>server-name</para>
                /// </summary>
                [NameInMap("McpServerName")]
                [Validation(Required=false)]
                public string McpServerName { get; set; }

            }

            /// <summary>
            /// <para><b>The visibility level.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>TENANT</para>
            /// </summary>
            [NameInMap("Visibility")]
            [Validation(Required=false)]
            public string Visibility { get; set; }

            /// <summary>
            /// <para>The visibility scope.</para>
            /// </summary>
            [NameInMap("VisibilityScope")]
            [Validation(Required=false)]
            public GetAgentResponseBodyAgentVisibilityScope VisibilityScope { get; set; }
            public class GetAgentResponseBodyAgentVisibilityScope : TeaModel {
                /// <summary>
                /// <para>The list of IDs of projects to which the agent is visible.</para>
                /// </summary>
                [NameInMap("ProjectIds")]
                [Validation(Required=false)]
                public List<string> ProjectIds { get; set; }

                /// <summary>
                /// <para>The list of IDs of users to whom the agent is visible.</para>
                /// </summary>
                [NameInMap("UserIds")]
                [Validation(Required=false)]
                public List<string> UserIds { get; set; }

            }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>824F80BA-1778-5D8A-BAFF-668A4D9C4CC7</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
