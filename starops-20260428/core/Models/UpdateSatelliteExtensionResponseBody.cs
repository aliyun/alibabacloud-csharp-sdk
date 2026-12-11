// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class UpdateSatelliteExtensionResponseBody : TeaModel {
        /// <summary>
        /// <para>The version of the updated extension configuration. You can compare this version with the appliedConfigRevision returned by GetSatelliteExtension to determine whether the machine has applied the configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8</para>
        /// </summary>
        [NameInMap("configRevision")]
        [Validation(Required=false)]
        public long? ConfigRevision { get; set; }

        /// <summary>
        /// <para>The updated extension configuration, excluding the running status.</para>
        /// </summary>
        [NameInMap("extension")]
        [Validation(Required=false)]
        public UpdateSatelliteExtensionResponseBodyExtension Extension { get; set; }
        public class UpdateSatelliteExtensionResponseBodyExtension : TeaModel {
            /// <summary>
            /// <para>The creation time. The time is in ISO 8601 format (UTC) and accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:00:00Z</para>
            /// </summary>
            [NameInMap("createTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The mode used for tools that are not listed in toolPolicies. Valid values: auto, hil, and disabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>disabled</para>
            /// </summary>
            [NameInMap("defaultToolMode")]
            [Validation(Required=false)]
            public string DefaultToolMode { get; set; }

            /// <summary>
            /// <para>The description of the extension. If not set, the value is an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Internal Jira MCP service</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The display name. If not set, the value is an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Jira</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Indicates whether the extension is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("enabled")]
            [Validation(Required=false)]
            public bool? Enabled { get; set; }

            /// <summary>
            /// <para>The name of the extension.</para>
            /// 
            /// <b>Example:</b>
            /// <para>jira</para>
            /// </summary>
            [NameInMap("extensionName")]
            [Validation(Required=false)]
            public string ExtensionName { get; set; }

            /// <summary>
            /// <para>The connection configuration of the MCP server, including the saved authentication credentials.</para>
            /// </summary>
            [NameInMap("mcp")]
            [Validation(Required=false)]
            public UpdateSatelliteExtensionResponseBodyExtensionMcp Mcp { get; set; }
            public class UpdateSatelliteExtensionResponseBodyExtensionMcp : TeaModel {
                /// <summary>
                /// <para>The authentication configuration for accessing the MCP server.</para>
                /// </summary>
                [NameInMap("auth")]
                [Validation(Required=false)]
                public UpdateSatelliteExtensionResponseBodyExtensionMcpAuth Auth { get; set; }
                public class UpdateSatelliteExtensionResponseBodyExtensionMcpAuth : TeaModel {
                    /// <summary>
                    /// <para>The authentication information. The saved credentials are returned as-is.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;token&quot;:&quot;example-token&quot;}</para>
                    /// </summary>
                    [NameInMap("keyInfo")]
                    [Validation(Required=false)]
                    public Dictionary<string, string> KeyInfo { get; set; }

                    /// <summary>
                    /// <para>The authentication method. Valid values: bearer and basic.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bearer</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The additional request headers used when connecting to the MCP server. The key is the header name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;X-Custom-Header&quot;:&quot;example-value&quot;}</para>
                /// </summary>
                [NameInMap("headers")]
                [Validation(Required=false)]
                public Dictionary<string, string> Headers { get; set; }

                /// <summary>
                /// <para>The URL of the MCP server.</para>
                /// 
                /// <b>Example:</b>
                /// <para><a href="https://mcp.example.com/mcp">https://mcp.example.com/mcp</a></para>
                /// </summary>
                [NameInMap("url")]
                [Validation(Required=false)]
                public string Url { get; set; }

            }

            /// <summary>
            /// <para>The mode settings for an individual tool.</para>
            /// </summary>
            [NameInMap("toolPolicies")]
            [Validation(Required=false)]
            public List<UpdateSatelliteExtensionResponseBodyExtensionToolPolicies> ToolPolicies { get; set; }
            public class UpdateSatelliteExtensionResponseBodyExtensionToolPolicies : TeaModel {
                /// <summary>
                /// <para>The target mode of the tool. Valid values: auto, hil, and disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>auto</para>
                /// </summary>
                [NameInMap("mode")]
                [Validation(Required=false)]
                public string Mode { get; set; }

                /// <summary>
                /// <para>The name of the tool.</para>
                /// 
                /// <b>Example:</b>
                /// <para>search_issues</para>
                /// </summary>
                [NameInMap("toolName")]
                [Validation(Required=false)]
                public string ToolName { get; set; }

            }

            /// <summary>
            /// <para>The type of the extension. Currently, the value is mcp.</para>
            /// 
            /// <b>Example:</b>
            /// <para>mcp</para>
            /// </summary>
            [NameInMap("type")]
            [Validation(Required=false)]
            public string Type { get; set; }

            /// <summary>
            /// <para>The last update time. The time is in ISO 8601 format (UTC) and accurate to seconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-10-13T08:00:00Z</para>
            /// </summary>
            [NameInMap("updateTime")]
            [Validation(Required=false)]
            public string UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
