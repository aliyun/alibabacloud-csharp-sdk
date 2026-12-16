// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class ListMcpServersResponseBody : TeaModel {
        /// <summary>
        /// <para>The pagination information.</para>
        /// </summary>
        [NameInMap("PagingInfo")]
        [Validation(Required=false)]
        public ListMcpServersResponseBodyPagingInfo PagingInfo { get; set; }
        public class ListMcpServersResponseBodyPagingInfo : TeaModel {
            /// <summary>
            /// <para><b>The maximum number of entries returned in this response.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("MaxResults")]
            [Validation(Required=false)]
            public int? MaxResults { get; set; }

            /// <summary>
            /// <para>The list of MCP servers.</para>
            /// </summary>
            [NameInMap("McpServers")]
            [Validation(Required=false)]
            public List<ListMcpServersResponseBodyPagingInfoMcpServers> McpServers { get; set; }
            public class ListMcpServersResponseBodyPagingInfoMcpServers : TeaModel {
                /// <summary>
                /// <para>The connection configuration of the MCP server.</para>
                /// </summary>
                [NameInMap("Config")]
                [Validation(Required=false)]
                public ListMcpServersResponseBodyPagingInfoMcpServersConfig Config { get; set; }
                public class ListMcpServersResponseBodyPagingInfoMcpServersConfig : TeaModel {
                    /// <summary>
                    /// <para>The custom request headers.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>{}</para>
                    /// </summary>
                    [NameInMap("CustomHeaders")]
                    [Validation(Required=false)]
                    public Dictionary<string, object> CustomHeaders { get; set; }

                    /// <summary>
                    /// <para>The transport protocol.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>SSE</para>
                    /// </summary>
                    [NameInMap("Transport")]
                    [Validation(Required=false)]
                    public string Transport { get; set; }

                    /// <summary>
                    /// <para>The service URL of the MCP server.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para><a href="https://example.com/mcp/sse">https://example.com/mcp/sse</a></para>
                    /// </summary>
                    [NameInMap("Url")]
                    [Validation(Required=false)]
                    public string Url { get; set; }

                }

                /// <summary>
                /// <para>The ID of the creator.</para>
                /// 
                /// <b>Example:</b>
                /// <para>805298765622151</para>
                /// </summary>
                [NameInMap("CreatorId")]
                [Validation(Required=false)]
                public string CreatorId { get; set; }

                /// <summary>
                /// <para><b>The creation time (UNIX timestamp in milliseconds).</b></para>
                /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
                /// 
                /// <b>Example:</b>
                /// <para>1780555634000</para>
                /// </summary>
                [NameInMap("GmtCreateTime")]
                [Validation(Required=false)]
                public string GmtCreateTime { get; set; }

                /// <summary>
                /// <para><b>The last modification time (UNIX timestamp in milliseconds).</b></para>
                /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
                /// 
                /// <b>Example:</b>
                /// <para>1780555634000</para>
                /// </summary>
                [NameInMap("GmtModifiedTime")]
                [Validation(Required=false)]
                public string GmtModifiedTime { get; set; }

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
                /// <para>The name of the MCP server.</para>
                /// 
                /// <b>Example:</b>
                /// <para>my-mcp-server</para>
                /// </summary>
                [NameInMap("Name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para><b>The visibility level.</b></para>
                /// 
                /// <b>Example:</b>
                /// <para>TENANT</para>
                /// </summary>
                [NameInMap("Visibility")]
                [Validation(Required=false)]
                public string Visibility { get; set; }

            }

            /// <summary>
            /// <para><b>The token for the next page. An empty value indicates that the last page has been reached.</b></para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("NextToken")]
            [Validation(Required=false)]
            public string NextToken { get; set; }

            /// <summary>
            /// <para>The total number of entries that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("TotalCount")]
            [Validation(Required=false)]
            public int? TotalCount { get; set; }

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
