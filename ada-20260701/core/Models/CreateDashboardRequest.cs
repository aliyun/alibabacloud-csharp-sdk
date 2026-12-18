// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class CreateDashboardRequest : TeaModel {
        /// <summary>
        /// <para>The commit message for the initial version. It can be up to 1,024 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Initialize the revenue overview dashboard</para>
        /// </summary>
        [NameInMap("CommitMessage")]
        [Validation(Required=false)]
        public string CommitMessage { get; set; }

        /// <summary>
        /// <para>The description of the dashboard. It can be up to 2,000 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Displays the daily revenue and order trends of core channels</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The initially confirmed filter value mapping as a JSON object string, where the key is <c>filterId</c>. The size cannot exceed 2 MiB. If not provided, the default filter values are used. Do not provide this parameter if it is already included in the uploaded envelope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;region&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("FilterValues")]
        [Validation(Required=false)]
        public string FilterValues { get; set; }

        /// <summary>
        /// <para>The URL name of the dashboard, which must be unique within the current tenant. It supports only lowercase letters, digits, underscores (<c>_</c>), and hyphens (<c>-</c>), and must be 1 to 128 characters in length. If not provided, the server-generated <c>DashboardId</c> is used by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>revenue-dashboard</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The inline JSON string of the dashboard author source. The size cannot exceed 2 MiB. You must specify either this parameter or <c>SourceUploadId</c>, but not both. For specific fields, refer to the supplementary description of request parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;schemaVersion&quot;:2,&quot;changeOrigin&quot;:&quot;MANUAL&quot;,&quot;html&quot;:&quot;<!doctype html><html><head><title>Dashboard</title>&lt;script src=\&quot;<a href="https://cdn.tailwindcss.com%5C%5C%22%3E">https://cdn.tailwindcss.com\\&quot;&gt;</a></script></head><body>&lt;main data-ada-node-id=\&quot;root\&quot;&gt;<h1>Revenue overview dashboard</h1></main></body></html>&quot;,&quot;descriptor&quot;:{&quot;metadata&quot;:{&quot;timeZone&quot;:&quot;Asia/Shanghai&quot;,&quot;viewMode&quot;:&quot;snapshot&quot;},&quot;theme&quot;:{&quot;themeId&quot;:&quot;operating-ledger&quot;,&quot;themeVersion&quot;:1,&quot;colorMode&quot;:&quot;LIGHT&quot;},&quot;filters&quot;:[],&quot;queries&quot;:[],&quot;analysis&quot;:{&quot;modules&quot;:[]},&quot;insightSlots&quot;:[]}}</para>
        /// </summary>
        [NameInMap("Source")]
        [Validation(Required=false)]
        public string Source { get; set; }

        /// <summary>
        /// <para>The ID of the ticket obtained through <c>CreateDashboardSourceUpload</c> after the upload is completed. You must specify either this parameter or <c>Source</c>, but not both. Repeated calls using the same ticket are idempotent and return the created dashboard.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dsu_exampleUploadTicketPayload.0123456789abcdef0123456789abcdef0123456789a</para>
        /// </summary>
        [NameInMap("SourceUploadId")]
        [Validation(Required=false)]
        public string SourceUploadId { get; set; }

        /// <summary>
        /// <para>The display title of the dashboard. It must be 1 to 128 characters in length and cannot contain only whitespace characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Revenue overview dashboard</para>
        /// </summary>
        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

    }

}
