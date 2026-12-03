// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.STAROps20260428.Models
{
    public class FetchSatelliteExtensionToolsResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. Examples: STARTUP_TIMEOUT (retrieval timed out), FETCH_BUSY (too many ongoing retrievals on the machine). If the retrieval is successful, an empty string is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>STARTUP_TIMEOUT</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message. It is an English technical message of up to 2 KiB in size, in which credentials are replaced with ***. Callers must not parse its content. If the retrieval is successful, an empty string is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>failed to connect to the MCP server: connection refused</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The ID of the machine that performs the retrieval.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c-0123456789abcdef</para>
        /// </summary>
        [NameInMap("machineId")]
        [Validation(Required=false)]
        public string MachineId { get; set; }

        /// <summary>
        /// <para>The connection information of the MCP server, which is for display purposes only.</para>
        /// </summary>
        [NameInMap("mcp")]
        [Validation(Required=false)]
        public FetchSatelliteExtensionToolsResponseBodyMcp Mcp { get; set; }
        public class FetchSatelliteExtensionToolsResponseBodyMcp : TeaModel {
            /// <summary>
            /// <para>The MCP protocol version actually used.</para>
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
            public FetchSatelliteExtensionToolsResponseBodyMcpServerInfo ServerInfo { get; set; }
            public class FetchSatelliteExtensionToolsResponseBodyMcpServerInfo : TeaModel {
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
            /// <para>The transport method actually used. Valid values: streamable-http, sse.</para>
            /// 
            /// <b>Example:</b>
            /// <para>streamable-http</para>
            /// </summary>
            [NameInMap("transport")]
            [Validation(Required=false)]
            public string Transport { get; set; }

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

        /// <summary>
        /// <para>The tools that are not provided.</para>
        /// </summary>
        [NameInMap("skippedTools")]
        [Validation(Required=false)]
        public List<FetchSatelliteExtensionToolsResponseBodySkippedTools> SkippedTools { get; set; }
        public class FetchSatelliteExtensionToolsResponseBodySkippedTools : TeaModel {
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
            /// <para>The reason why the tool is not provided. Valid values: TASK_REQUIRED, INVALID_X_MCP_HEADER, DUPLICATE_NAME, INVALID_NAME, TOO_LARGE.</para>
            /// 
            /// <b>Example:</b>
            /// <para>TASK_REQUIRED</para>
            /// </summary>
            [NameInMap("reason")]
            [Validation(Required=false)]
            public string Reason { get; set; }

        }

        /// <summary>
        /// <para>The stage where the failure occurred. Valid values: CONFIG, START, INITIALIZE, LIST_TOOLS. If the retrieval is successful, an empty string is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INITIALIZE</para>
        /// </summary>
        [NameInMap("stage")]
        [Validation(Required=false)]
        public string Stage { get; set; }

        /// <summary>
        /// <para>The retrieval result. Valid values: READY (retrieval succeeded), ERROR (retrieval failed), UNSUPPORTED_TYPE (the machine does not support the extension type). Failures on the MCP server side, such as connection or authentication failures, are returned in this field while the HTTP status code remains 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>READY</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The retrieved tool catalog. If the retrieval fails, an empty array is returned.</para>
        /// </summary>
        [NameInMap("tools")]
        [Validation(Required=false)]
        public List<FetchSatelliteExtensionToolsResponseBodyTools> Tools { get; set; }
        public class FetchSatelliteExtensionToolsResponseBodyTools : TeaModel {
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
            /// <para>The tool definition in the JSON text format of the MCP Tool object. Original numbers must be preserved during parsing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;name&quot;:&quot;search_issues&quot;,&quot;description&quot;:&quot;Search issues.&quot;,&quot;inputSchema&quot;:{&quot;type&quot;:&quot;object&quot;}}</para>
            /// </summary>
            [NameInMap("toolJson")]
            [Validation(Required=false)]
            public string ToolJson { get; set; }

        }

    }

}
