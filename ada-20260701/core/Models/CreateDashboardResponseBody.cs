// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class CreateDashboardResponseBody : TeaModel {
        /// <summary>
        /// <para>The metadata object of the created dashboard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DashboardId&quot;:&quot;dash_0123456789abcdef0123456789abcdef&quot;,&quot;Name&quot;:&quot;revenue-dashboard&quot;,&quot;Title&quot;:&quot;Revenue overview dashboard&quot;,&quot;Description&quot;:&quot;Displays the daily revenue and order trends of core channels.&quot;,&quot;LatestVersion&quot;:&quot;1&quot;,&quot;Permission&quot;:&quot;OWNER&quot;,&quot;Revision&quot;:&quot;dash_0123456789abcdef0123456789abcdef.1&quot;,&quot;GmtCreate&quot;:1795140000000,&quot;GmtModified&quot;:1795140000000}</para>
        /// </summary>
        [NameInMap("Dashboard")]
        [Validation(Required=false)]
        public CreateDashboardResponseBodyDashboard Dashboard { get; set; }
        public class CreateDashboardResponseBodyDashboard : TeaModel {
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
            /// <para>The description of the dashboard. It can be up to 2,000 characters in length. If not set, it is an empty string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Displays the daily revenue and order trends of core channels</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The time when the dashboard was created (UNIX timestamp in milliseconds).</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795140000000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The time when the dashboard was last modified (UNIX timestamp in milliseconds).</para>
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
            /// <para>The URL name of the dashboard, which must be unique within the same tenant. It contains only lowercase letters, digits, underscores, and hyphens, and must be 1 to 128 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>revenue-dashboard</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The permission level of the current caller for the dashboard. Valid values: OWNER (owner, including the override right of the primary account administrator), EDIT (editable), and READ (read-only).</para>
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
            /// <para>The concurrency control version number of the dashboard (opaque string). You must pass it as is for ExpectedRevision when performing subsequent write operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dash_0123456789abcdef0123456789abcdef.2</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public string Revision { get; set; }

            /// <summary>
            /// <para>The temporary signed access URL for the dashboard thumbnail (WebP image, recommended size 1200×630, no pixel size limit enforced by the server). This field is not returned if the thumbnail has not been generated. In common metadata and list queries: READ reads only the published version. OWNER or EDIT prioritizes reading the latest version and falls back to the published version if the image is missing. When DashboardVersion is specified in GetDashboard(IncludeContent=true), only the target snapshot is signed (no fallback if the image is missing, and READ can only read the published version). When UpdateDashboard binds a thumbnail, the response directly signs the bound thumbnail.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp</a></para>
            /// </summary>
            [NameInMap("ThumbnailUrl")]
            [Validation(Required=false)]
            public string ThumbnailUrl { get; set; }

            /// <summary>
            /// <para>The display title of the dashboard. It must be 1 to 128 characters in length.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Revenue overview dashboard</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The unique identity of the request, which is used for Tracing Analysis and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The initial version number generated for the newly created dashboard, which is usually 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
