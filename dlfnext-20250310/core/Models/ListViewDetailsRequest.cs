// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class ListViewDetailsRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of records to retrieve at a time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token used to retrieve the next page of results. If not provided in the response, pass an empty string (&quot;&quot;) or an empty character (&quot;&quot;).</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("pageToken")]
        [Validation(Required=false)]
        public string PageToken { get; set; }

        /// <summary>
        /// <para>The fuzzy match pattern for the view name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>view%</para>
        /// </summary>
        [NameInMap("viewNamePattern")]
        [Validation(Required=false)]
        public string ViewNamePattern { get; set; }

    }

}
