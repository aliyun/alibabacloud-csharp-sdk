// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class UpdateDashboardRequest : TeaModel {
        /// <summary>
        /// <para>The version commit message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Adjust the auto-refresh interval to 30 seconds</para>
        /// </summary>
        [NameInMap("CommitMessage")]
        [Validation(Required=false)]
        public string CommitMessage { get; set; }

        /// <summary>
        /// <para>The dashboard ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dash_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("DashboardId")]
        [Validation(Required=false)]
        public string DashboardId { get; set; }

        /// <summary>
        /// <para>The new description of the dashboard. The length cannot exceed 2,000 characters. Pass an empty string to clear the description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Displays quarterly revenue and year-over-year changes by region</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>Pass the current <c>Revision</c> of the dashboard as is for optimistic lock validation. If it does not match, a <c>409 Conflict.ResourceVersion</c> error is returned.</para>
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
        /// <para>The <c>dsu_</c> prefixed upload ticket ID returned by <c>CreateDashboardSourceUpload</c>. It is used to create a new version for large source code. It is mutually exclusive with <c>Source</c> and <c>Patch</c> (choose one of the three).</para>
        /// 
        /// <b>Example:</b>
        /// <para>dsu_exampleUploadTicketPayload.0123456789abcdef0123456789abcdef0123456789a</para>
        /// </summary>
        [NameInMap("SourceUploadId")]
        [Validation(Required=false)]
        public string SourceUploadId { get; set; }

        /// <summary>
        /// <para>The new display title of the dashboard. The length is 1 to 128 characters. It cannot contain only whitespace characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Revenue Overview Dashboard (Quarterly)</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
