// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class GetDashboardResponseBody : TeaModel {
        /// <summary>
        /// <para>The change source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MANUAL</para>
        /// </summary>
        [NameInMap("ChangeOrigin")]
        [Validation(Required=false)]
        public string ChangeOrigin { get; set; }

        /// <summary>
        /// <para>The commit message for the version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Initialize revenue dashboard</para>
        /// </summary>
        [NameInMap("CommitMessage")]
        [Validation(Required=false)]
        public string CommitMessage { get; set; }

        /// <summary>
        /// <para>The secure runtime payload compiled by the server, which is returned when IncludeContent=true. It includes the htmlSource object, validated insight snippets, and contentHash. For the specific structure, refer to the supplementary description of response parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;protocolVersion&quot;:1,&quot;contentHash&quot;:&quot;0123456789abcdef&quot;,&quot;htmlSource&quot;:{&quot;html&quot;:&quot;<!doctype html><html><head><title>Dashboard</title>&lt;script src=&quot;<a href="https://cdn.tailwindcss.com%5C%22%3E">https://cdn.tailwindcss.com\&quot;&gt;</a></script></head><body>&lt;main data-ada-node-id=&quot;root&quot;&gt;<h1>Revenue Overview Dashboard</h1></main></body></html>&quot;,&quot;queries&quot;:{&quot;q_revenue_daily&quot;:{&quot;queryId&quot;:&quot;q_revenue_daily&quot;,&quot;allowedFields&quot;:[&quot;dt&quot;,&quot;revenue&quot;]}}}}</para>
        /// </summary>
        [NameInMap("Content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>The dashboard metadata object, including the current permission and the concurrency control revision Revision.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DashboardId&quot;:&quot;dash_0123456789abcdef0123456789abcdef&quot;,&quot;Name&quot;:&quot;revenue-dashboard&quot;,&quot;Title&quot;:&quot;Revenue Overview Dashboard&quot;,&quot;Description&quot;:&quot;Displays daily revenue and order trends for core channels.&quot;,&quot;LatestVersion&quot;:&quot;2&quot;,&quot;PublishedVersion&quot;:&quot;1&quot;,&quot;Permission&quot;:&quot;OWNER&quot;,&quot;Revision&quot;:&quot;dash_0123456789abcdef0123456789abcdef.2&quot;,&quot;GmtCreate&quot;:1795140000000,&quot;GmtModified&quot;:1795140300000}</para>
        /// </summary>
        [NameInMap("Dashboard")]
        [Validation(Required=false)]
        public GetDashboardResponseBodyDashboard Dashboard { get; set; }
        public class GetDashboardResponseBodyDashboard : TeaModel {
            /// <summary>
            /// <para>The unique identifier of the dashboard.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dash_0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("DashboardId")]
            [Validation(Required=false)]
            public string DashboardId { get; set; }

            /// <summary>
            /// <para>The description of the dashboard. It can be up to 2,000 characters in length. If not set, an empty string is returned.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Displays daily revenue and order trends for core channels</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The time when the dashboard was created. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795140000000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The time when the dashboard was last modified. The value is a UNIX timestamp in milliseconds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795140300000</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            /// <summary>
            /// <para>The latest saved version number of the dashboard, which monotonically increases starting from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("LatestVersion")]
            [Validation(Required=false)]
            public string LatestVersion { get; set; }

            /// <summary>
            /// <para>The URL name of the dashboard. It must be unique within the same tenant, contain only lowercase letters, digits, underscores, and hyphens, and be 1 to 128 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>revenue-dashboard</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The permission level of the current caller for the dashboard. Valid values: OWNER (owner, including the override permission of the primary account administrator), EDIT (editable), and READ (read-only).</para>
            /// 
            /// <b>Example:</b>
            /// <para>OWNER</para>
            /// </summary>
            [NameInMap("Permission")]
            [Validation(Required=false)]
            public string Permission { get; set; }

            /// <summary>
            /// <para>The currently published version number. This field is not returned if the dashboard has not been published.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PublishedVersion")]
            [Validation(Required=false)]
            public string PublishedVersion { get; set; }

            /// <summary>
            /// <para>The concurrency control revision of the dashboard, which is an opaque string. You must pass this value as is to ExpectedRevision when performing subsequent write operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dash_0123456789abcdef0123456789abcdef.2</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public string Revision { get; set; }

            /// <summary>
            /// <para>The temporary signed access URL for the dashboard thumbnail (WebP image, recommended size 1200×630, no pixel size limit on the server). This field is not returned if the thumbnail has not been generated. In standard metadata and list queries, the <c>READ</c> role only reads the published version, while the <c>OWNER</c> or <c>EDIT</c> role prioritizes the latest version and falls back to the published version if the image is missing. When <c>DashboardVersion</c> is specified in <c>GetDashboard(IncludeContent=true)</c>, only the target snapshot is signed (no fallback if the image is missing, and the <c>READ</c> role can only read the published version). When a thumbnail is bound in the <c>UpdateDashboard</c> response, the bound thumbnail is directly signed.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp</a></para>
            /// </summary>
            [NameInMap("ThumbnailUrl")]
            [Validation(Required=false)]
            public string ThumbnailUrl { get; set; }

            /// <summary>
            /// <para>The display title of the dashboard, which is 1 to 128 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Revenue Overview Dashboard</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The data update time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1795140360000</para>
        /// </summary>
        [NameInMap("DataUpdateTime")]
        [Validation(Required=false)]
        public long? DataUpdateTime { get; set; }

        /// <summary>
        /// <para>The JSON string for the confirmed filter values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("FilterValues")]
        [Validation(Required=false)]
        public string FilterValues { get; set; }

        /// <summary>
        /// <para>The JSON string for the global filter definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("Filters")]
        [Validation(Required=false)]
        public string Filters { get; set; }

        /// <summary>
        /// <para>The time when the version was created.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1795140000000</para>
        /// </summary>
        [NameInMap("GmtCreate")]
        [Validation(Required=false)]
        public long? GmtCreate { get; set; }

        /// <summary>
        /// <para>Indicates whether unpublished changes exist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("HasUnpublishedChanges")]
        [Validation(Required=false)]
        public bool? HasUnpublishedChanges { get; set; }

        /// <summary>
        /// <para>The JSON string for the insight slot configuration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("InsightSlots")]
        [Validation(Required=false)]
        public string InsightSlots { get; set; }

        /// <summary>
        /// <para>The current permission.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OWNER</para>
        /// </summary>
        [NameInMap("Permission")]
        [Validation(Required=false)]
        public string Permission { get; set; }

        /// <summary>
        /// <para>The current published version number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PublishedVersion")]
        [Validation(Required=false)]
        public string PublishedVersion { get; set; }

        /// <summary>
        /// <para>The list of query configurations and pinned references.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;QueryId&quot;:&quot;q_revenue_daily&quot;,&quot;FilterBindings&quot;:[{&quot;filterId&quot;:&quot;region&quot;,&quot;paramName&quot;:&quot;region&quot;}],&quot;OutputContract&quot;:{&quot;mode&quot;:&quot;STRICT&quot;,&quot;columns&quot;:[{&quot;name&quot;:&quot;revenue&quot;,&quot;physicalType&quot;:&quot;DECIMAL&quot;,&quot;nullable&quot;:false,&quot;role&quot;:&quot;MEASURE&quot;}]},&quot;PinnedExecutionId&quot;:&quot;dqe_exampleOpaqueExecutionToken01&quot;,&quot;PinnedFinishedAt&quot;:1795140270000,&quot;DataUpdateTime&quot;:1795140360000}]</para>
        /// </summary>
        [NameInMap("Queries")]
        [Validation(Required=false)]
        public List<GetDashboardResponseBodyQueries> Queries { get; set; }
        public class GetDashboardResponseBodyQueries : TeaModel {
            /// <summary>
            /// <para>The data source connector ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>conn_0123456789abcdef</para>
            /// </summary>
            [NameInMap("ConnectorId")]
            [Validation(Required=false)]
            public string ConnectorId { get; set; }

            /// <summary>
            /// <para>The data update time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795140360000</para>
            /// </summary>
            [NameInMap("DataUpdateTime")]
            [Validation(Required=false)]
            public long? DataUpdateTime { get; set; }

            /// <summary>
            /// <para>The SQL dialect.</para>
            /// 
            /// <b>Example:</b>
            /// <para>MYSQL</para>
            /// </summary>
            [NameInMap("Dialect")]
            [Validation(Required=false)]
            public string Dialect { get; set; }

            /// <summary>
            /// <para>The JSON string for the execution configuration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;params&quot;:[],&quot;variables&quot;:[{&quot;name&quot;:&quot;region&quot;,&quot;type&quot;:&quot;STRING&quot;}],&quot;filterBindings&quot;:[{&quot;filterId&quot;:&quot;region&quot;,&quot;paramName&quot;:&quot;region&quot;}],&quot;outputContract&quot;:{&quot;mode&quot;:&quot;STRICT&quot;,&quot;columns&quot;:[{&quot;name&quot;:&quot;revenue&quot;,&quot;physicalType&quot;:&quot;DECIMAL&quot;,&quot;nullable&quot;:false,&quot;role&quot;:&quot;MEASURE&quot;}]}}</para>
            /// </summary>
            [NameInMap("ExecutionConfig")]
            [Validation(Required=false)]
            public string ExecutionConfig { get; set; }

            /// <summary>
            /// <para>The list of filter bindings.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[{&quot;filterId&quot;:&quot;region&quot;,&quot;paramName&quot;:&quot;region&quot;}]</para>
            /// </summary>
            [NameInMap("FilterBindings")]
            [Validation(Required=false)]
            public object FilterBindings { get; set; }

            /// <summary>
            /// <para>The output contract.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;mode&quot;:&quot;STRICT&quot;,&quot;columns&quot;:[{&quot;name&quot;:&quot;revenue&quot;,&quot;physicalType&quot;:&quot;DECIMAL&quot;,&quot;nullable&quot;:false,&quot;role&quot;:&quot;MEASURE&quot;}]}</para>
            /// </summary>
            [NameInMap("OutputContract")]
            [Validation(Required=false)]
            public object OutputContract { get; set; }

            /// <summary>
            /// <para>The pinned execution ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dqe_exampleOpaqueExecutionToken01</para>
            /// </summary>
            [NameInMap("PinnedExecutionId")]
            [Validation(Required=false)]
            public string PinnedExecutionId { get; set; }

            /// <summary>
            /// <para>The completion time of the pinned execution.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795140270000</para>
            /// </summary>
            [NameInMap("PinnedFinishedAt")]
            [Validation(Required=false)]
            public long? PinnedFinishedAt { get; set; }

            /// <summary>
            /// <para>The query ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>q_revenue_daily</para>
            /// </summary>
            [NameInMap("QueryId")]
            [Validation(Required=false)]
            public string QueryId { get; set; }

            /// <summary>
            /// <para>The SQL template for the query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SELECT dt, revenue FROM daily_revenue ORDER BY dt DESC LIMIT 30</para>
            /// </summary>
            [NameInMap("Sql")]
            [Validation(Required=false)]
            public string Sql { get; set; }

        }

        /// <summary>
        /// <para>The refresh interval in seconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("RefreshIntervalSeconds")]
        [Validation(Required=false)]
        public int? RefreshIntervalSeconds { get; set; }

        /// <summary>
        /// <para>The refresh policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INTERVAL</para>
        /// </summary>
        [NameInMap("RefreshPolicy")]
        [Validation(Required=false)]
        public string RefreshPolicy { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The source version number for the restoration.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RestoredFromVersion")]
        [Validation(Required=false)]
        public string RestoredFromVersion { get; set; }

        /// <summary>
        /// <para>The JSON string for the author source code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;schemaVersion&quot;:2,&quot;changeOrigin&quot;:&quot;MANUAL&quot;,&quot;html&quot;:&quot;<!doctype html><html><head><title>Dashboard</title>&lt;script src=&quot;<a href="https://cdn.tailwindcss.com%5C%22%3E">https://cdn.tailwindcss.com\&quot;&gt;</a></script></head><body>&lt;main data-ada-node-id=&quot;root&quot;&gt;<h1>Revenue Overview Dashboard</h1></main></body></html>&quot;,&quot;descriptor&quot;:{&quot;metadata&quot;:{&quot;timeZone&quot;:&quot;Asia/Shanghai&quot;,&quot;viewMode&quot;:&quot;snapshot&quot;},&quot;theme&quot;:{&quot;themeId&quot;:&quot;operating-ledger&quot;,&quot;themeVersion&quot;:1,&quot;colorMode&quot;:&quot;LIGHT&quot;},&quot;filters&quot;:[],&quot;queries&quot;:[],&quot;analysis&quot;:{&quot;modules&quot;:[]},&quot;insightSlots&quot;:[]}}</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The time zone.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Asia/Shanghai</para>
        /// </summary>
        [NameInMap("TimeZone")]
        [Validation(Required=false)]
        public string TimeZone { get; set; }

        /// <summary>
        /// <para>The actual returned version number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

        /// <summary>
        /// <para>The view mode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SNAPSHOT</para>
        /// </summary>
        [NameInMap("ViewMode")]
        [Validation(Required=false)]
        public string ViewMode { get; set; }

    }

}
