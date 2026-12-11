// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class ListSatelliteExtensionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The latest applied configuration version reported by the machine. The value is 0 if no report is received.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6</para>
        /// </summary>
        [NameInMap("appliedConfigRevision")]
        [Validation(Required=false)]
        public long? AppliedConfigRevision { get; set; }

        /// <summary>
        /// <para>The current extension configuration version of the environment agent. The version increases when any extension is created, updated, deleted, or rechecked.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7</para>
        /// </summary>
        [NameInMap("configRevision")]
        [Validation(Required=false)]
        public long? ConfigRevision { get; set; }

        /// <summary>
        /// <para>All extensions under the environment agent, sorted by extensionName. Each environment agent supports up to 16 extensions.</para>
        /// </summary>
        [NameInMap("extensions")]
        [Validation(Required=false)]
        public List<ListSatelliteExtensionsResponseBodyExtensions> Extensions { get; set; }
        public class ListSatelliteExtensionsResponseBodyExtensions : TeaModel {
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
            /// <para>The mode used for tools not listed in toolPolicies. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>auto: Automatic mode.</description></item>
            /// <item><description>hil: Human-in-the-loop mode.</description></item>
            /// <item><description>disabled: Disabled mode.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>disabled</para>
            /// </summary>
            [NameInMap("defaultToolMode")]
            [Validation(Required=false)]
            public string DefaultToolMode { get; set; }

            /// <summary>
            /// <para>The description of the extension. The value is an empty string if not set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Internal Jira MCP service</para>
            /// </summary>
            [NameInMap("description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The display name. The value is an empty string if not set.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Jira</para>
            /// </summary>
            [NameInMap("displayName")]
            [Validation(Required=false)]
            public string DisplayName { get; set; }

            /// <summary>
            /// <para>Specifies whether the extension is enabled.</para>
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
            public ListSatelliteExtensionsResponseBodyExtensionsMcp Mcp { get; set; }
            public class ListSatelliteExtensionsResponseBodyExtensionsMcp : TeaModel {
                /// <summary>
                /// <para>The authentication configuration for accessing the MCP server.</para>
                /// </summary>
                [NameInMap("auth")]
                [Validation(Required=false)]
                public ListSatelliteExtensionsResponseBodyExtensionsMcpAuth Auth { get; set; }
                public class ListSatelliteExtensionsResponseBodyExtensionsMcpAuth : TeaModel {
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
                    /// <para>The authentication method. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>bearer: Bearer authentication.</description></item>
                    /// <item><description>basic: Basic authentication.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>bearer</para>
                    /// </summary>
                    [NameInMap("type")]
                    [Validation(Required=false)]
                    public string Type { get; set; }

                }

                /// <summary>
                /// <para>The additional request headers added when connecting to the MCP server. The key is the request header name.</para>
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
            /// <para>The running status of the extension. The status is asynchronously reported by the machine and may lag behind the current configuration. To determine whether the current configuration is applied, refer to appliedConfigRevision. The value is an empty object if the machine has not reported the extension.</para>
            /// </summary>
            [NameInMap("state")]
            [Validation(Required=false)]
            public ListSatelliteExtensionsResponseBodyExtensionsState State { get; set; }
            public class ListSatelliteExtensionsResponseBodyExtensionsState : TeaModel {
                /// <summary>
                /// <para>The time when the tool catalog was last successfully read. The time is in ISO 8601 format (UTC) and accurate to seconds. The value is an empty string if the catalog has never been successfully read.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-10-13T08:04:58Z</para>
                /// </summary>
                [NameInMap("catalogAt")]
                [Validation(Required=false)]
                public string CatalogAt { get; set; }

                /// <summary>
                /// <para>The error code. The value is an empty string if no error occurs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>STARTUP_TIMEOUT</para>
                /// </summary>
                [NameInMap("errorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The error message. The message is in English, up to 2 KiB in size, and credentials are replaced with ***. Callers should not parse the content. The value is an empty string if no error occurs.</para>
                /// 
                /// <b>Example:</b>
                /// <para>failed to connect to the MCP server: connection refused</para>
                /// </summary>
                [NameInMap("errorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <para>The connection information of the MCP server. This information is for display purposes only.</para>
                /// </summary>
                [NameInMap("mcp")]
                [Validation(Required=false)]
                public ListSatelliteExtensionsResponseBodyExtensionsStateMcp Mcp { get; set; }
                public class ListSatelliteExtensionsResponseBodyExtensionsStateMcp : TeaModel {
                    /// <summary>
                    /// <para>The actual MCP protocol version used.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>2025-06-18</para>
                    /// </summary>
                    [NameInMap("protocolVersion")]
                    [Validation(Required=false)]
                    public string ProtocolVersion { get; set; }

                    /// <summary>
                    /// <para>The service information self-reported by the MCP server.</para>
                    /// </summary>
                    [NameInMap("serverInfo")]
                    [Validation(Required=false)]
                    public ListSatelliteExtensionsResponseBodyExtensionsStateMcpServerInfo ServerInfo { get; set; }
                    public class ListSatelliteExtensionsResponseBodyExtensionsStateMcpServerInfo : TeaModel {
                        /// <summary>
                        /// <para>The name of the MCP server.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>jira-mcp</para>
                        /// </summary>
                        [NameInMap("name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        /// <summary>
                        /// <para>The version of the MCP server.</para>
                        /// 
                        /// <b>Example:</b>
                        /// <para>1.2.0</para>
                        /// </summary>
                        [NameInMap("version")]
                        [Validation(Required=false)]
                        public string Version { get; set; }

                    }

                    /// <summary>
                    /// <para>The actual transport method used. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>streamable-http: Streamable HTTP.</description></item>
                    /// <item><description>sse: Server-Sent Events.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>streamable-http</para>
                    /// </summary>
                    [NameInMap("transport")]
                    [Validation(Required=false)]
                    public string Transport { get; set; }

                }

                /// <summary>
                /// <para>The skipped tools.</para>
                /// </summary>
                [NameInMap("skippedTools")]
                [Validation(Required=false)]
                public List<ListSatelliteExtensionsResponseBodyExtensionsStateSkippedTools> SkippedTools { get; set; }
                public class ListSatelliteExtensionsResponseBodyExtensionsStateSkippedTools : TeaModel {
                    /// <summary>
                    /// <para>The name of the tool.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>long_export</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The reason why the tool is not provided. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>TASK_REQUIRED: A task is required.</description></item>
                    /// <item><description>INVALID_X_MCP_HEADER: The X-MCP header is invalid.</description></item>
                    /// <item><description>DUPLICATE_NAME: The name is duplicated.</description></item>
                    /// <item><description>INVALID_NAME: The name is invalid.</description></item>
                    /// <item><description>TOO_LARGE: The tool is too large.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>TASK_REQUIRED</para>
                    /// </summary>
                    [NameInMap("reason")]
                    [Validation(Required=false)]
                    public string Reason { get; set; }

                }

                /// <summary>
                /// <para>The current stage. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CONFIG: The configuration stage.</description></item>
                /// <item><description>START: The start stage.</description></item>
                /// <item><description>INITIALIZE: The initialization stage.</description></item>
                /// <item><description>LIST_TOOLS: The tool listing stage.
                /// When the status is STARTING, this field indicates the current stage. When the status is ERROR, this field indicates the failed stage. For other statuses, the value is an empty string.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>LIST_TOOLS</para>
                /// </summary>
                [NameInMap("stage")]
                [Validation(Required=false)]
                public string Stage { get; set; }

                /// <summary>
                /// <para>The running status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>STARTING: The extension is connecting.</description></item>
                /// <item><description>READY: The extension is ready.</description></item>
                /// <item><description>ERROR: An error occurred.</description></item>
                /// <item><description>DISABLED: The extension is disabled.</description></item>
                /// <item><description>UNSUPPORTED_TYPE: The machine does not support the extension type.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>READY</para>
                /// </summary>
                [NameInMap("status")]
                [Validation(Required=false)]
                public string Status { get; set; }

                /// <summary>
                /// <para>The tool catalog that was last successfully read. The catalog may be outdated if the status is not READY. Refer to catalogAt for the actual time.</para>
                /// </summary>
                [NameInMap("tools")]
                [Validation(Required=false)]
                public List<ListSatelliteExtensionsResponseBodyExtensionsStateTools> Tools { get; set; }
                public class ListSatelliteExtensionsResponseBodyExtensionsStateTools : TeaModel {
                    /// <summary>
                    /// <para>The effective mode of the tool. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description>auto: Automatic mode.</description></item>
                    /// <item><description>hil: Human-in-the-loop mode.</description></item>
                    /// <item><description>disabled: Disabled mode.</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hil</para>
                    /// </summary>
                    [NameInMap("effectiveMode")]
                    [Validation(Required=false)]
                    public string EffectiveMode { get; set; }

                    /// <summary>
                    /// <para>The name of the tool.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>search_issues</para>
                    /// </summary>
                    [NameInMap("name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    /// <summary>
                    /// <para>The tool definition, which is the JSON text of the MCP Tool object. Numbers should be preserved as-is during parsing.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{&quot;name&quot;:&quot;search_issues&quot;,&quot;description&quot;:&quot;Search issues.&quot;,&quot;inputSchema&quot;:{&quot;type&quot;:&quot;object&quot;}}</para>
                    /// </summary>
                    [NameInMap("toolJson")]
                    [Validation(Required=false)]
                    public string ToolJson { get; set; }

                }

            }

            /// <summary>
            /// <para>The mode settings for individual tools.</para>
            /// </summary>
            [NameInMap("toolPolicies")]
            [Validation(Required=false)]
            public List<ListSatelliteExtensionsResponseBodyExtensionsToolPolicies> ToolPolicies { get; set; }
            public class ListSatelliteExtensionsResponseBodyExtensionsToolPolicies : TeaModel {
                /// <summary>
                /// <para>The target mode for the tool. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>auto: Automatic mode.</description></item>
                /// <item><description>hil: Human-in-the-loop mode.</description></item>
                /// <item><description>disabled: Disabled mode.</description></item>
                /// </list>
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
            /// <para>The type of the extension. The current valid value is mcp.</para>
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
        /// <para>The ID of the currently bound machine. The value is an empty string if no machine is bound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-0123456789abcdef</para>
        /// </summary>
        [NameInMap("machineId")]
        [Validation(Required=false)]
        public string MachineId { get; set; }

        /// <summary>
        /// <para>Indicates whether the currently bound machine is online. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ONLINE: The machine is online.</description></item>
        /// <item><description>OFFLINE: The machine is offline.</description></item>
        /// <item><description>UNKNOWN: The status is unknown. This value is returned when no machine is bound or the online status is temporarily unavailable. The machine may be offline even if the syncStatus is SYNCED. Refer to this field for confirmation.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ONLINE</para>
        /// </summary>
        [NameInMap("machinePresence")]
        [Validation(Required=false)]
        public string MachinePresence { get; set; }

        /// <summary>
        /// <para>The time when the machine last reported the extension status. The time is in ISO 8601 format (UTC) and accurate to seconds. The value is an empty string if no report is received.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-10-13T08:05:00Z</para>
        /// </summary>
        [NameInMap("reportedAt")]
        [Validation(Required=false)]
        public string ReportedAt { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0E5B3C2A-1D4F-4A6B-8C9D-7E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The configuration synchronization status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>SYNCED: The machine has applied the current configuration.</description></item>
        /// <item><description>PENDING: The configuration is waiting to be applied by the machine.</description></item>
        /// <item><description>OFFLINE: The machine is offline.</description></item>
        /// <item><description>NO_MACHINE: No machine is bound.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>PENDING</para>
        /// </summary>
        [NameInMap("syncStatus")]
        [Validation(Required=false)]
        public string SyncStatus { get; set; }

    }

}
