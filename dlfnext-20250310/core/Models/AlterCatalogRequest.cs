// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class AlterCatalogRequest : TeaModel {
        /// <summary>
        /// <para>The list of removals.</para>
        /// </summary>
        [NameInMap("removals")]
        [Validation(Required=false)]
        public List<string> Removals { get; set; }

        /// <summary>
        /// <para>The list of updates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;comment&quot;:&quot;Updated catalog comment&quot;}</para>
        /// </summary>
        [NameInMap("updates")]
        [Validation(Required=false)]
        public Dictionary<string, string> Updates { get; set; }

    }

}
