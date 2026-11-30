// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class UpdateKBSyncLinkRequest : TeaModel {
        /// <summary>
        /// <para>The MCP server endpoint for DingTalk AI Tables. An empty string indicates deletion.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://mcp-gw.dingtalk.com/server/example">https://mcp-gw.dingtalk.com/server/example</a></para>
        /// </summary>
        [NameInMap("AiTableMcpEndpoint")]
        [Validation(Required=false)]
        public string AiTableMcpEndpoint { get; set; }

        /// <summary>
        /// <para>The validity period of the successful group member snapshot for fallback reuse, in seconds. This parameter is applicable to DINGTALK and FEISHU synchronization links. If this field is explicitly configured, it takes precedence. If it is not configured, Feishu uses FeishuChatMemberStaleTtlSeconds. A value of -1 indicates that the snapshot never expires. A value of 0 indicates that snapshot fallback reuse is disabled. A positive integer indicates the maximum age of successful snapshots in the same workspace, enterprise, and group allowed for reuse. If this parameter is omitted, the original value is retained. Explicitly specifying -1 restores the default behavior.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-1</para>
        /// </summary>
        [NameInMap("ChatMemberStaleTtlSeconds")]
        [Validation(Required=false)]
        public int? ChatMemberStaleTtlSeconds { get; set; }

        /// <summary>
        /// <para>The client identifier.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cli_xxxxxxbe8</para>
        /// </summary>
        [NameInMap("ClientId")]
        [Validation(Required=false)]
        public string ClientId { get; set; }

        /// <summary>
        /// <para>The client secret information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-client-secret</para>
        /// </summary>
        [NameInMap("ClientSecret")]
        [Validation(Required=false)]
        public string ClientSecret { get; set; }

        /// <summary>
        /// <para>The validity period of the successful Feishu group member snapshot for fallback reuse, in seconds. This parameter can only be explicitly set for FEISHU synchronization links. A value of -1 indicates that the snapshot never expires. A value of 0 indicates that snapshot fallback reuse is disabled. A positive integer indicates the maximum age of the snapshot allowed for reuse. If this parameter is omitted, the original value is retained. Explicitly specifying -1 restores the default behavior.</para>
        /// 
        /// <b>Example:</b>
        /// <para>-1</para>
        /// </summary>
        [NameInMap("FeishuChatMemberStaleTtlSeconds")]
        [Validation(Required=false)]
        public int? FeishuChatMemberStaleTtlSeconds { get; set; }

        /// <summary>
        /// <para>The unique identifier of the knowledge base.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pkb-xxxxx</para>
        /// </summary>
        [NameInMap("KnowledgeBaseId")]
        [Validation(Required=false)]
        public string KnowledgeBaseId { get; set; }

        /// <summary>
        /// <para>The ID of the synchronization link.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pkbl-xxxxx</para>
        /// </summary>
        [NameInMap("LinkId")]
        [Validation(Required=false)]
        public string LinkId { get; set; }

        /// <summary>
        /// <para>The MCP server endpoint for DingTalk Docs.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://mcp-gw.dingtalk.com/server/1a2b3cxxxxxx789?key=d5e6fxxxxxx876">https://mcp-gw.dingtalk.com/server/1a2b3cxxxxxx789?key=d5e6fxxxxxx876</a></para>
        /// </summary>
        [NameInMap("McpEndpoint")]
        [Validation(Required=false)]
        public string McpEndpoint { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>Applicable only to DingTalk sources (DINGTALK). Must be set together with SelectionRules. Valid values: ALL (synchronizes files in the source directory that are not excluded by excludes; includes must be an empty array), and SELECTED (synchronizes only files that match includes and are not excluded by excludes; if includes is empty, no files are selected). If this parameter is omitted, the original configuration is retained. If both parameters are provided, the original rules are replaced. This parameter cannot be modified together with SyncEnabled. The new configuration takes effect from the next synchronization task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECTED</para>
        /// </summary>
        [NameInMap("SelectionMode")]
        [Validation(Required=false)]
        public string SelectionMode { get; set; }

        /// <summary>
        /// <para>The file path filtering rules in JSON format. It only contains two required string arrays: includes and excludes. Paths are relative to SourceDir, and exclusion rules take precedence. GLOB is supported: * and ? do not cross directories, and ** matches zero or more directory levels when it occupies a path segment alone. The two arrays can contain a maximum of 256 entries in total. Each entry must be 1 to 512 characters in length. The maximum size of the JSON text is 65,536 UTF-8 bytes. After a file is removed from the synchronization scope, the corresponding document imported by this synchronization link is cleaned up, which does not affect the source file or documents in other synchronization links.</para>
        /// </summary>
        [NameInMap("SelectionRules")]
        [Validation(Required=false)]
        public string SelectionRules { get; set; }

        /// <summary>
        /// <para>The MCP server endpoint for DingTalk Sheets.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://mcp-gw.dingtalk.com/server/1a2b3cxxxxxx567?key=d5e6fxxxxxx543">https://mcp-gw.dingtalk.com/server/1a2b3cxxxxxx567?key=d5e6fxxxxxx543</a></para>
        /// </summary>
        [NameInMap("SheetMcpEndpoint")]
        [Validation(Required=false)]
        public string SheetMcpEndpoint { get; set; }

        /// <summary>
        /// <para>Supported only for DINGTALK_MINUTES. If this field is omitted, the original configuration is retained. If specified, it completely replaces the original scope JSON. Unspecified optional sub-fields are processed with default values. This field cannot be specified together with SyncEnabled. The scope parameter is required. Valid values: SPECIFIC (selects DingTalk Minutes by taskUuids; taskUuids must be a non-empty array of strings), TAG (selects DingTalk Minutes by tagIds; tagIds must be a non-empty array of strings; results from multiple tags are unioned and deduplicated), and ACCESSIBLE (synchronizes DingTalk Minutes created by the MCP-authorized identity and shared DingTalk Minutes; historyStartTime is required and serves as the lower limit for filtering by creation time; use ISO 8601 format with a time zone, such as 2026-01-01T00:00:00+08:00 or 2026-01-01T00:00:00Z). The selection fields for the three scope values cannot be mixed. The contentMode parameter is optional. Valid values: SUMMARY (default, summary only), TRANSCRIPT (transcript only), and SUMMARY_AND_TRANSCRIPT (summary and transcript merged into a single Markdown file). Each DingTalk Minute corresponds to one file within each link. Subsequent synchronization tasks re-read the content to detect changes. Narrowing the scope or removing tags does not automatically delete synchronized copies.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;scope&quot;:&quot;ACCESSIBLE&quot;,&quot;historyStartTime&quot;:&quot;2026-01-01T00:00:00+08:00&quot;,&quot;contentMode&quot;:&quot;TRANSCRIPT&quot;}</para>
        /// </summary>
        [NameInMap("SourceConfig")]
        [Validation(Required=false)]
        public string SourceConfig { get; set; }

        /// <summary>
        /// <para>Specifies whether to clean up copies in the current link following confirmed deletions at the source. If this parameter is omitted, the original configuration is retained. DINGTALK_MINUTES does not currently support this capability. Do not specify this parameter or set it to false. Removing DingTalk Minutes from tags or scopes does not automatically delete synchronized copies. For other sources, this parameter takes effect based on their supported capabilities. Subsequent synchronization tasks use the new value after the configuration is propagated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SourceDeleteSyncEnabled")]
        [Validation(Required=false)]
        public bool? SourceDeleteSyncEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable automatic synchronization. This parameter can only be modified individually and cannot be changed together with other configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SyncEnabled")]
        [Validation(Required=false)]
        public bool? SyncEnabled { get; set; }

        /// <summary>
        /// <para>The automatic synchronization interval, in minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("SyncIntervalMinutes")]
        [Validation(Required=false)]
        public int? SyncIntervalMinutes { get; set; }

        /// <summary>
        /// <para>The new Feishu user access token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-user-access-token</para>
        /// </summary>
        [NameInMap("UserAccessToken")]
        [Validation(Required=false)]
        public string UserAccessToken { get; set; }

        /// <summary>
        /// <para>The ID of the DingTalk operation user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123***56</para>
        /// </summary>
        [NameInMap("UserId")]
        [Validation(Required=false)]
        public string UserId { get; set; }

        /// <summary>
        /// <para>The new Feishu user refresh token. It must be passed together with UserAccessToken. Two empty strings indicate deletion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-user-refresh-token</para>
        /// </summary>
        [NameInMap("UserRefreshToken")]
        [Validation(Required=false)]
        public string UserRefreshToken { get; set; }

    }

}
