// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class UpdateDashboardRequest : TeaModel {
        /// <summary>
        /// <para>The commit message for the version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Adjusted the auto-refresh interval to 30 seconds</para>
        /// </summary>
        [NameInMap("CommitMessage")]
        [Validation(Required=false)]
        public string CommitMessage { get; set; }

        /// <summary>
        /// <para>The ID of the dashboard.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The new description of the dashboard. The description can be up to 2,000 characters in length. Pass an empty string to clear the description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Displays quarterly revenue and year-over-year changes by region</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The current <c>Revision</c> of the dashboard, passed as-is for optimistic lock validation. Returns <c>409 Conflict.ResourceVersion</c> if the version does not match.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef.2</para>
        /// </summary>
        [NameInMap("ExpectedRevision")]
        [Validation(Required=false)]
        public string ExpectedRevision { get; set; }

        /// <summary>
        /// <para>The confirmed filter values JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("FilterValues")]
        [Validation(Required=false)]
        public string FilterValues { get; set; }

        /// <summary>
        /// <para>The URL name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>revenue-overview</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The partial change patch JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;meta&quot;:{&quot;refreshIntervalSeconds&quot;:30}}</para>
        /// </summary>
        [NameInMap("Patch")]
        [Validation(Required=false)]
        public string Patch { get; set; }

        /// <summary>
        /// <para>The inline author source code JSON string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;schemaVersion&quot;:2,&quot;changeOrigin&quot;:&quot;MANUAL&quot;,&quot;html&quot;:&quot;<!doctype html><html><head><title>Dashboard</title>&lt;script src=&quot;<a href="https://cdn.tailwindcss.com%5C%22%3E">https://cdn.tailwindcss.com\&quot;&gt;</a></script></head><body>&lt;main data-ada-node-id=&quot;root&quot;&gt;<h1>Revenue Overview Dashboard</h1></main></body></html>&quot;,&quot;descriptor&quot;:{&quot;metadata&quot;:{&quot;timeZone&quot;:&quot;Asia/Shanghai&quot;,&quot;viewMode&quot;:&quot;snapshot&quot;},&quot;theme&quot;:{&quot;themeId&quot;:&quot;operating-ledger&quot;,&quot;themeVersion&quot;:1,&quot;colorMode&quot;:&quot;LIGHT&quot;},&quot;filters&quot;:[],&quot;queries&quot;:[],&quot;analysis&quot;:{&quot;modules&quot;:[]},&quot;insightSlots&quot;:[]}}</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The <c>dsu_</c>-prefixed upload ticket ID returned by <c>CreateDashboardSourceUpload</c>. Used to create a new version for large source code. Mutually exclusive with <c>Source</c> and <c>Patch</c> (choose one of the three).</para>
        /// 
        /// <b>Example:</b>
        /// <para>dsu_exampleUploadTicketPayload.0123456789abcdef0123456789abcdef0123456789a</para>
        /// </summary>
        [NameInMap("SourceUploadId")]
        [Validation(Required=false)]
        public string SourceUploadId { get; set; }

        /// <summary>
        /// <para>The <c>dsu_</c>-prefixed upload ticket ID returned by <c>CreateDashboardSourceUpload</c> (with <c>Purpose=THUMBNAIL</c>). Used to persistently bind a WebP thumbnail to the dashboard. Mutually exclusive with <c>Source</c>, <c>SourceUploadId</c>, and <c>Patch</c>. When passed alone, it requires <c>EDIT</c> or <c>OWNER</c> permissions and a matching <c>ExpectedRevision</c>. It does not increment the <c>Revision</c> or create a new version (<c>ExpectedRevision</c> only prevents changes to the dashboard body; concurrent double-writes within the same version follow a last-write-wins rule, and cross-version writes do not overwrite each other. If the result is unknown, read back the target version first by calling <c>GetDashboard(IncludeContent=true, DashboardVersion=...)</c>). It can be combined with <c>Name</c>, <c>Title</c>, or <c>Description</c> (passing <c>Name</c> only increments the <c>Revision</c>, while passing <c>Title</c> or <c>Description</c> creates a new version and increments the <c>Revision</c>. If <c>ThumbnailVersion</c> is omitted, the former binds to the current latest version, and the latter binds to the newly created version). During the binding phase, the actual object size (≤ 512 KiB) and RIFF/WEBP file header are validated, and the response directly signs the thumbnail bound in this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dsu_exampleThumbnailUploadTicket.0123456789abcdef0123456789abcdef0123456789a</para>
        /// </summary>
        [NameInMap("ThumbnailUploadId")]
        [Validation(Required=false)]
        public string ThumbnailUploadId { get; set; }

        /// <summary>
        /// <para>The dashboard version number to which the thumbnail is bound. Valid only when <c>ThumbnailUploadId</c> is also passed. If omitted: binding alone or combined with <c>Name</c> binds to the current latest version, while combined with <c>Title</c> or <c>Description</c> binds to the newly created version. If explicitly specified, it must be an existing version of the same tenant and dashboard prior to this update.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("ThumbnailVersion")]
        [Validation(Required=false)]
        public string ThumbnailVersion { get; set; }

        /// <summary>
        /// <para>The new display title of the dashboard. The title must be 1 to 128 characters in length and cannot contain only whitespace characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Revenue Overview Dashboard (Quarterly)</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
