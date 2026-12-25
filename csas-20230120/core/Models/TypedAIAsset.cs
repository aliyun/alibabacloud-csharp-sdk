// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class TypedAIAsset : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>local_process</para>
        /// </summary>
        [NameInMap("AccessType")]
        [Validation(Required=false)]
        public string AccessType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1234567890123456789</para>
        /// </summary>
        [NameInMap("AgentId")]
        [Validation(Required=false)]
        public string AgentId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>/home/example/.config/example-agent/config.json</para>
        /// </summary>
        [NameInMap("ConfigPath")]
        [Validation(Required=false)]
        public string ConfigPath { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>读取并整理指定目录中的文档。</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para><a href="https://api.example.com/v1">https://api.example.com/v1</a></para>
        /// </summary>
        [NameInMap("Endpoint")]
        [Validation(Required=false)]
        public string Endpoint { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>official</para>
        /// </summary>
        [NameInMap("EndpointType")]
        [Validation(Required=false)]
        public string EndpointType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-10-16 10:30:00.000000</para>
        /// </summary>
        [NameInMap("FirstSeen")]
        [Validation(Required=false)]
        public string FirstSeen { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>cli</para>
        /// </summary>
        [NameInMap("Form")]
        [Validation(Required=false)]
        public string Form { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1234567890123456789</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>{&quot;macos_bundle_id&quot;:[&quot;com.example.agent&quot;],&quot;npm_package&quot;:[&quot;@example/agent-cli&quot;]}</para>
        /// </summary>
        [NameInMap("IdentityIdentifiers")]
        [Validation(Required=false)]
        public TypedAIAssetIdentityIdentifiers IdentityIdentifiers { get; set; }
        public class TypedAIAssetIdentityIdentifiers : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;Example Agent&quot;]</para>
            /// </summary>
            [NameInMap("desktop_manifest_name")]
            [Validation(Required=false)]
            public List<string> DesktopManifestName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;com.example.agent.plugin&quot;]</para>
            /// </summary>
            [NameInMap("jetbrains_plugin_id")]
            [Validation(Required=false)]
            public List<string> JetbrainsPluginId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;com.example.agent&quot;]</para>
            /// </summary>
            [NameInMap("macos_bundle_id")]
            [Validation(Required=false)]
            public List<string> MacosBundleId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;@example/agent-cli&quot;]</para>
            /// </summary>
            [NameInMap("npm_package")]
            [Validation(Required=false)]
            public List<string> NpmPackage { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[{&quot;product_name&quot;:&quot;Example Agent&quot;,&quot;company_name&quot;:&quot;Example Corp&quot;}]</para>
            /// </summary>
            [NameInMap("pe_product_identity")]
            [Validation(Required=false)]
            public List<TypedAIAssetIdentityIdentifiersPeProductIdentity> PeProductIdentity { get; set; }
            public class TypedAIAssetIdentityIdentifiersPeProductIdentity : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>Example Corp</para>
                /// </summary>
                [NameInMap("company_name")]
                [Validation(Required=false)]
                public string CompanyName { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>Example Agent</para>
                /// </summary>
                [NameInMap("product_name")]
                [Validation(Required=false)]
                public string ProductName { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;example-agent-sdk&quot;]</para>
            /// </summary>
            [NameInMap("pypi_package")]
            [Validation(Required=false)]
            public List<string> PypiPackage { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;example.agent-assistant&quot;]</para>
            /// </summary>
            [NameInMap("vscode_extension_id")]
            [Validation(Required=false)]
            public List<string> VscodeExtensionId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[{&quot;name&quot;:&quot;Example.Agent&quot;,&quot;publisher&quot;:&quot;CN=Example Corp, O=Example Corp, C=US&quot;}]</para>
            /// </summary>
            [NameInMap("windows_appx_identity")]
            [Validation(Required=false)]
            public List<TypedAIAssetIdentityIdentifiersWindowsAppxIdentity> WindowsAppxIdentity { get; set; }
            public class TypedAIAssetIdentityIdentifiersWindowsAppxIdentity : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>Example.Agent</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>CN=Example Corp, O=Example Corp, C=US</para>
                /// </summary>
                [NameInMap("publisher")]
                [Validation(Required=false)]
                public string Publisher { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[&quot;Example.Agent_123456789abcd&quot;]</para>
            /// </summary>
            [NameInMap("windows_package_family_name")]
            [Validation(Required=false)]
            public List<string> WindowsPackageFamilyName { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>/opt/example-agent</para>
        /// </summary>
        [NameInMap("InstallPath")]
        [Validation(Required=false)]
        public string InstallPath { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>sha256:70e28ce51d55863f2ac5bb81efcee54026ff9fdde9b52346c659f4e24017e7f6</para>
        /// </summary>
        [NameInMap("InstanceLocalId")]
        [Validation(Required=false)]
        public string InstanceLocalId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-10-16 10:30:00.000000</para>
        /// </summary>
        [NameInMap("LastCheckTime")]
        [Validation(Required=false)]
        public string LastCheckTime { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1234567890123456791</para>
        /// </summary>
        [NameInMap("LastDetectTaskId")]
        [Validation(Required=false)]
        public string LastDetectTaskId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>2026-10-16 11:30:00.000000</para>
        /// </summary>
        [NameInMap("LastSeen")]
        [Validation(Required=false)]
        public string LastSeen { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>[&quot;model_call&quot;,&quot;tool_call&quot;]</para>
        /// </summary>
        [NameInMap("MatchedRules")]
        [Validation(Required=false)]
        public List<string> MatchedRules { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1234567890123456790</para>
        /// </summary>
        [NameInMap("McpId")]
        [Validation(Required=false)]
        public string McpId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>example_agent</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>example_provider</para>
        /// </summary>
        [NameInMap("ProviderId")]
        [Validation(Required=false)]
        public string ProviderId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>Example MCP</para>
        /// </summary>
        [NameInMap("ProviderName")]
        [Validation(Required=false)]
        public string ProviderName { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>示例模型服务商</para>
        /// </summary>
        [NameInMap("ProviderNameCn")]
        [Validation(Required=false)]
        public string ProviderNameCn { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>Example Model Provider</para>
        /// </summary>
        [NameInMap("ProviderNameEn")]
        [Validation(Required=false)]
        public string ProviderNameEn { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>mcp</para>
        /// </summary>
        [NameInMap("ProviderType")]
        [Validation(Required=false)]
        public string ProviderType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>{&quot;model_call&quot;:[{&quot;source_path&quot;:&quot;/opt/example-agent/model.py&quot;}]}</para>
        /// </summary>
        [NameInMap("RecognitionEvidence")]
        [Validation(Required=false)]
        public TypedAIAssetRecognitionEvidence RecognitionEvidence { get; set; }
        public class TypedAIAssetRecognitionEvidence : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>[{&quot;source_path&quot;:&quot;/opt/example-agent/package.json&quot;,&quot;content&quot;:&quot;An AI agent that plans tasks and uses configured tools.&quot;}]</para>
            /// </summary>
            [NameInMap("agent_declaration")]
            [Validation(Required=false)]
            public List<TypedAIAssetRecognitionEvidenceAgentDeclaration> AgentDeclaration { get; set; }
            public class TypedAIAssetRecognitionEvidenceAgentDeclaration : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>An AI agent that plans tasks and uses configured tools.</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>/opt/example-agent/package.json</para>
                /// </summary>
                [NameInMap("source_path")]
                [Validation(Required=false)]
                public string SourcePath { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[{&quot;source_path&quot;:&quot;/opt/example-agent/agent.py&quot;}]</para>
            /// </summary>
            [NameInMap("autonomous_execution")]
            [Validation(Required=false)]
            public List<TypedAIAssetRecognitionEvidenceAutonomousExecution> AutonomousExecution { get; set; }
            public class TypedAIAssetRecognitionEvidenceAutonomousExecution : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>An AI agent that plans tasks and uses configured tools.</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>/opt/example-agent/package.json</para>
                /// </summary>
                [NameInMap("source_path")]
                [Validation(Required=false)]
                public string SourcePath { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[{&quot;source_path&quot;:&quot;/opt/example-agent/model.py&quot;}]</para>
            /// </summary>
            [NameInMap("model_call")]
            [Validation(Required=false)]
            public List<TypedAIAssetRecognitionEvidenceModelCall> ModelCall { get; set; }
            public class TypedAIAssetRecognitionEvidenceModelCall : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>An AI agent that plans tasks and uses configured tools.</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>/opt/example-agent/package.json</para>
                /// </summary>
                [NameInMap("source_path")]
                [Validation(Required=false)]
                public string SourcePath { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[{&quot;source_path&quot;:&quot;/opt/example-agent/session.py&quot;}]</para>
            /// </summary>
            [NameInMap("state_management")]
            [Validation(Required=false)]
            public List<TypedAIAssetRecognitionEvidenceStateManagement> StateManagement { get; set; }
            public class TypedAIAssetRecognitionEvidenceStateManagement : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>An AI agent that plans tasks and uses configured tools.</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>/opt/example-agent/package.json</para>
                /// </summary>
                [NameInMap("source_path")]
                [Validation(Required=false)]
                public string SourcePath { get; set; }

            }

            /// <summary>
            /// <b>Example:</b>
            /// <para>[{&quot;source_path&quot;:&quot;/opt/example-agent/tools.py&quot;}]</para>
            /// </summary>
            [NameInMap("tool_call")]
            [Validation(Required=false)]
            public List<TypedAIAssetRecognitionEvidenceToolCall> ToolCall { get; set; }
            public class TypedAIAssetRecognitionEvidenceToolCall : TeaModel {
                /// <summary>
                /// <b>Example:</b>
                /// <para>An AI agent that plans tasks and uses configured tools.</para>
                /// </summary>
                [NameInMap("content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>/opt/example-agent/package.json</para>
                /// </summary>
                [NameInMap("source_path")]
                [Validation(Required=false)]
                public string SourcePath { get; set; }

            }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>identified</para>
        /// </summary>
        [NameInMap("RecognitionStatus")]
        [Validation(Required=false)]
        public string RecognitionStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>{&quot;highRiskCnt&quot;:1,&quot;mediumRiskCnt&quot;:0,&quot;lowRiskCnt&quot;:0}</para>
        /// </summary>
        [NameInMap("RiskInfo")]
        [Validation(Required=false)]
        public TypedAIAssetRiskInfo RiskInfo { get; set; }
        public class TypedAIAssetRiskInfo : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("highRiskCnt")]
            [Validation(Required=false)]
            public long? HighRiskCnt { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("lowRiskCnt")]
            [Validation(Required=false)]
            public long? LowRiskCnt { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("mediumRiskCnt")]
            [Validation(Required=false)]
            public long? MediumRiskCnt { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>high</para>
        /// </summary>
        [NameInMap("RiskLevel")]
        [Validation(Required=false)]
        public string RiskLevel { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>scan-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("ScanId")]
        [Validation(Required=false)]
        public string ScanId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>unknown</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>60d3292dd23fe7d2760d6a228123d1e4eb3d91bdb511089015e854d68ea9e460</para>
        /// </summary>
        [NameInMap("StandardSha256")]
        [Validation(Required=false)]
        public string StandardSha256 { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>stdio</para>
        /// </summary>
        [NameInMap("Transport")]
        [Validation(Required=false)]
        public string Transport { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("Vendor")]
        [Validation(Required=false)]
        public int? Vendor { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1.2.3</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
