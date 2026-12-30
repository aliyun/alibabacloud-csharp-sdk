// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class UpdateDashboardResponseBody : TeaModel {
        /// <summary>
        /// <para>The dashboard metadata.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;DashboardId&quot;:&quot;dash_0123456789abcdef0123456789abcdef&quot;,&quot;Name&quot;:&quot;revenue-overview&quot;,&quot;Title&quot;:&quot;Revenue Overview Dashboard (Quarterly)&quot;,&quot;Description&quot;:&quot;Displays quarterly revenue and year-over-year changes by region.&quot;,&quot;LatestVersion&quot;:&quot;2&quot;,&quot;PublishedVersion&quot;:&quot;1&quot;,&quot;Permission&quot;:&quot;OWNER&quot;,&quot;Revision&quot;:&quot;dash_0123456789abcdef0123456789abcdef.3&quot;,&quot;GmtCreate&quot;:1795140000000,&quot;GmtModified&quot;:1795140600000}</para>
        /// </summary>
        [NameInMap("Dashboard")]
        [Validation(Required=false)]
        public UpdateDashboardResponseBodyDashboard Dashboard { get; set; }
        public class UpdateDashboardResponseBodyDashboard : TeaModel {
            /// <summary>
            /// <para>The ID of the dashboard.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dash_0123456789abcdef0123456789abcdef</para>
            /// </summary>
            [NameInMap("DashboardId")]
            [Validation(Required=false)]
            public string DashboardId { get; set; }

            /// <summary>
            /// <para>The dashboard description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Displays daily revenue and order trends for core channels</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The creation time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795140000000</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public long? GmtCreate { get; set; }

            /// <summary>
            /// <para>The last modified time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1795140300000</para>
            /// </summary>
            [NameInMap("GmtModified")]
            [Validation(Required=false)]
            public long? GmtModified { get; set; }

            /// <summary>
            /// <para>The latest version number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("LatestVersion")]
            [Validation(Required=false)]
            public string LatestVersion { get; set; }

            /// <summary>
            /// <para>The URL name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>revenue-dashboard</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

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
            /// <para>The published version number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PublishedVersion")]
            [Validation(Required=false)]
            public string PublishedVersion { get; set; }

            /// <summary>
            /// <para>The concurrency control version number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dash_0123456789abcdef0123456789abcdef.2</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public string Revision { get; set; }

            /// <summary>
            /// <para>The temporary signed access URL for the dashboard thumbnail (WebP image, recommended size 1200×630, no pixel size limit enforced by the server). Not returned if no thumbnail has been generated. In common metadata and list queries: <c>READ</c> only reads the published version; <c>OWNER</c> and <c>EDIT</c> prioritize reading the latest version and fall back to the published version if the image is missing. In <c>GetDashboard(IncludeContent=true)</c> with a specified <c>DashboardVersion</c>, only the target snapshot is signed (no fallback if the image is missing, and <c>READ</c> can only read the published version). In <c>UpdateDashboard</c>, the response for binding a thumbnail directly signs the thumbnail bound in this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp</a></para>
            /// </summary>
            [NameInMap("ThumbnailUrl")]
            [Validation(Required=false)]
            public string ThumbnailUrl { get; set; }

            /// <summary>
            /// <para>The display title.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Revenue Overview Dashboard</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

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
        /// <para>The updated concurrency control version number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef.3</para>
        /// </summary>
        [NameInMap("Revision")]
        [Validation(Required=false)]
        public string Revision { get; set; }

        /// <summary>
        /// <para>The new version number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
