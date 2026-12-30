// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class ListDashboardsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of metadata for accessible dashboards on the current page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;DashboardId&quot;:&quot;dash_0123456789abcdef0123456789abcdef&quot;,&quot;Name&quot;:&quot;revenue-dashboard&quot;,&quot;Title&quot;:&quot;Revenue Overview Dashboard&quot;,&quot;Description&quot;:&quot;Displays daily revenue and order trends for core channels.&quot;,&quot;LatestVersion&quot;:&quot;2&quot;,&quot;PublishedVersion&quot;:&quot;1&quot;,&quot;Permission&quot;:&quot;OWNER&quot;,&quot;Revision&quot;:&quot;dash_0123456789abcdef0123456789abcdef.2&quot;,&quot;GmtCreate&quot;:1795140000000,&quot;GmtModified&quot;:1795140300000}]</para>
        /// </summary>
        [NameInMap("Dashboards")]
        [Validation(Required=false)]
        public List<ListDashboardsResponseBodyDashboards> Dashboards { get; set; }
        public class ListDashboardsResponseBodyDashboards : TeaModel {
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
            /// <para>The description of the dashboard. The length cannot exceed 2,000 characters. If not set, an empty string is returned.</para>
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
            /// <para>The latest saved version number of the dashboard. It monotonically increases starting from 1.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("LatestVersion")]
            [Validation(Required=false)]
            public string LatestVersion { get; set; }

            /// <summary>
            /// <para>The URL name of the dashboard. It must be unique within the same tenant and can contain only lowercase letters, digits, underscores, and hyphens. The length must be 1 to 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>revenue-dashboard</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The permission level of the current caller for the dashboard. Valid values: <c>OWNER</c> (owner, including override rights for the primary account administrator), <c>EDIT</c> (editable), and <c>READ</c> (read-only).</para>
            /// 
            /// <b>Example:</b>
            /// <para>OWNER</para>
            /// </summary>
            [NameInMap("Permission")]
            [Validation(Required=false)]
            public string Permission { get; set; }

            /// <summary>
            /// <para>The currently published version number. This field is not returned if no version has been published.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PublishedVersion")]
            [Validation(Required=false)]
            public string PublishedVersion { get; set; }

            /// <summary>
            /// <para>The concurrency control version number of the dashboard (opaque string). You must pass this value exactly as <c>ExpectedRevision</c> when performing subsequent write operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dash_0123456789abcdef0123456789abcdef.2</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public string Revision { get; set; }

            /// <summary>
            /// <para>The temporary signed access URL for the dashboard thumbnail (WebP image, recommended size 1200×630, no pixel size limit enforced by the server). This field is not returned if the thumbnail has not been generated. In the list, <c>READ</c> permission only retrieves the thumbnail of the published version, while <c>OWNER</c> or <c>EDIT</c> permission prioritizes the latest version and falls back to the published version if the thumbnail is missing.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp">https://example-bucket.oss-cn-hangzhou.aliyuncs.com/snapshot-thumbnail/demo.webp</a></para>
            /// </summary>
            [NameInMap("ThumbnailUrl")]
            [Validation(Required=false)]
            public string ThumbnailUrl { get; set; }

            /// <summary>
            /// <para>The display title of the dashboard. The length must be 1 to 128 characters.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Revenue Overview Dashboard</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

        }

        /// <summary>
        /// <para>The actual maximum number of results per page applied in this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The opaque pagination token required to query the next page. This field is empty or not returned when the last page is reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJrIjoiZGFzaGJvYXJkcyJ9.0123456789abcdef012345</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identity of the request, used for tracing and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
