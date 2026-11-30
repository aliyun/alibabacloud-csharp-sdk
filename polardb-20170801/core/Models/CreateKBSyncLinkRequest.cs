// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardb20170801.Models
{
    public class CreateKBSyncLinkRequest : TeaModel {
        /// <summary>
        /// <para>The endpoint of the DingTalk AI Tables MCP server.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://mcp-gw.dingtalk.com/server/example">https://mcp-gw.dingtalk.com/server/example</a></para>
        /// </summary>
        [NameInMap("AiTableMcpEndpoint")]
        [Validation(Required=false)]
        public string AiTableMcpEndpoint { get; set; }

        /// <summary>
        /// <para>The validity period of the successful chat member snapshot for fallback reuse, in seconds. Applicable to DINGTALK and FEISHU synchronization links. If this field is explicitly configured, it takes precedence. If not configured, FEISHU falls back to FeishuChatMemberStaleTtlSeconds. A value of -1 indicates that the snapshot never expires. A value of 0 disables snapshot fallback reuse. A positive integer indicates the maximum age of a successful snapshot in the same workspace, enterprise, and chat group allowed for reuse. If omitted, FEISHU falls back to the legacy dedicated field. If neither is configured, the default value is -1.</para>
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
        /// <para>The client secret.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-client-secret</para>
        /// </summary>
        [NameInMap("ClientSecret")]
        [Validation(Required=false)]
        public string ClientSecret { get; set; }

        /// <summary>
        /// <para>The description of the synchronization link.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testDesc</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The validity period of the successful Feishu chat member snapshot for fallback reuse, in seconds. Can be explicitly set only for FEISHU synchronization links. A value of -1 indicates that the snapshot never expires. A value of 0 disables snapshot fallback reuse. A positive integer indicates the maximum age of a snapshot allowed for reuse. Default value: -1. If omitted, -1 takes effect.</para>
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
        /// <para>The name of the synchronization link.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testName</para>
        /// </summary>
        [NameInMap("LinkName")]
        [Validation(Required=false)]
        public string LinkName { get; set; }

        /// <summary>
        /// <para>The endpoint of the DingTalk Docs MCP server.</para>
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
        /// <para>Applicable only to the DINGTALK source. Must be set together with SelectionRules. Valid values: ALL (synchronizes files in the source directory that are not excluded by excludes; includes must be an empty array) and SELECTED (synchronizes only files that match includes and are not excluded by excludes; if includes is empty, no files are selected). New configurations take effect starting from the next synchronization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECTED</para>
        /// </summary>
        [NameInMap("SelectionMode")]
        [Validation(Required=false)]
        public string SelectionMode { get; set; }

        /// <summary>
        /// <para>The file path filtering rules in JSON format. Contains only two required string arrays: includes and excludes. Paths are relative to SourceDir. Exclusion rules take precedence. GLOB is supported: * and ? do not cross directories, and ** matches zero or more directory levels when it occupies a path segment alone. The two arrays can contain a combined maximum of 256 entries. Each entry must be 1 to 512 characters in length. The maximum size of the JSON text is 65,536 UTF-8 bytes. After a file is removed from the synchronization scope, the corresponding document imported by this synchronization link is cleaned up. This does not affect the source file or documents in other synchronization links.</para>
        /// </summary>
        [NameInMap("SelectionRules")]
        [Validation(Required=false)]
        public string SelectionRules { get; set; }

        /// <summary>
        /// <para>The endpoint of the DingTalk Sheets MCP server.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://mcp-gw.dingtalk.com/server/1a2b3cxxxxxx567?key=d5e6fxxxxxx543">https://mcp-gw.dingtalk.com/server/1a2b3cxxxxxx567?key=d5e6fxxxxxx543</a></para>
        /// </summary>
        [NameInMap("SheetMcpEndpoint")]
        [Validation(Required=false)]
        public string SheetMcpEndpoint { get; set; }

        /// <summary>
        /// <para>Required only for DINGTALK_MINUTES. The value is a JSON string. The scope field is required. Valid values for scope: SPECIFIC (selects DingTalk Minutes by taskUuids, which must be a non-empty string array), TAG (selects DingTalk Minutes by tagIds, which must be a non-empty string array; results from multiple tags are unioned and deduplicated), and ACCESSIBLE (synchronizes DingTalk Minutes created by and shared with the MCP-authorized identity; historyStartTime is required as the lower bound for the creation time filter, using ISO 8601 format with a time zone, such as 2026-01-01T00:00:00+08:00 or 2026-01-01T00:00:00Z). The selection fields for the three scope values cannot be mixed. The contentMode field is optional. Valid values: SUMMARY (default, summary only), TRANSCRIPT (transcript only), and SUMMARY_AND_TRANSCRIPT (summary and transcript merged into a single Markdown file). Each DingTalk Minute corresponds to one file within each link. Subsequent synchronizations re-read content to detect changes. Narrowing the scope or removing tags does not automatically delete synchronized copies. SPECIFIC example: {&quot;scope&quot;:&quot;SPECIFIC&quot;,&quot;taskUuids&quot;:[&quot;313233343536373839305f393837363534333231305f31&quot;],&quot;contentMode&quot;:&quot;SUMMARY_AND_TRANSCRIPT&quot;}. TAG example: {&quot;scope&quot;:&quot;TAG&quot;,&quot;tagIds&quot;:[&quot;80f11c70-1d15-4f2f-86d4-b294af913262&quot;],&quot;contentMode&quot;:&quot;SUMMARY&quot;}. ACCESSIBLE example: {&quot;scope&quot;:&quot;ACCESSIBLE&quot;,&quot;historyStartTime&quot;:&quot;2026-01-01T00:00:00+08:00&quot;,&quot;contentMode&quot;:&quot;TRANSCRIPT&quot;}.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;scope&quot;:&quot;SPECIFIC&quot;,&quot;taskUuids&quot;:[&quot;313233343536373839305f393837363534333231305f31&quot;],&quot;contentMode&quot;:&quot;SUMMARY_AND_TRANSCRIPT&quot;}</para>
        /// </summary>
        [NameInMap("SourceConfig")]
        [Validation(Required=false)]
        public string SourceConfig { get; set; }

        /// <summary>
        /// <para>Specifies whether to clean up copies in the current link following confirmed deletions at the source. Default value: false. DINGTALK_MINUTES does not support this feature. Do not pass this parameter or set it to false. Removing a DingTalk Minute from a tag or scope does not automatically delete the synchronized copy. For other sources, this parameter takes effect based on their respective capabilities. Subsequent synchronizations after configuration propagation use the new value.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("SourceDeleteSyncEnabled")]
        [Validation(Required=false)]
        public bool? SourceDeleteSyncEnabled { get; set; }

        /// <summary>
        /// <para>The address of the source directory for synchronization.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://example.feishu.cn/wiki/space/xxxxxx">https://example.feishu.cn/wiki/space/xxxxxx</a></para>
        /// </summary>
        [NameInMap("SourceDir")]
        [Validation(Required=false)]
        public string SourceDir { get; set; }

        /// <summary>
        /// <para>The type of the data source. Valid values: OSS, DINGTALK, FEISHU, and SHAREPOINT.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FEISHU</para>
        /// </summary>
        [NameInMap("SourceType")]
        [Validation(Required=false)]
        public string SourceType { get; set; }

        /// <summary>
        /// <para>The synchronization interval, in minutes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("SyncIntervalMinutes")]
        [Validation(Required=false)]
        public int? SyncIntervalMinutes { get; set; }

        /// <summary>
        /// <para>The source tenant ID. Required when SourceType is SHAREPOINT (Entra tenant ID), FEISHU (tenant_key), or DINGTALK (corpId). Not required when SourceType is OSS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>63eexxxx-xxxx-xxxx-xxxx-xxxxxx090f82</para>
        /// </summary>
        [NameInMap("TenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

        /// <summary>
        /// <para>The Feishu user access token. Used only when the application identity cannot expand chat members because the bot is not in the chat group.</para>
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
        /// <para>The Feishu user refresh token. Must be provided together with UserAccessToken to automatically rotate the fallback identity for chat member expansion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-user-refresh-token</para>
        /// </summary>
        [NameInMap("UserRefreshToken")]
        [Validation(Required=false)]
        public string UserRefreshToken { get; set; }

    }

}
