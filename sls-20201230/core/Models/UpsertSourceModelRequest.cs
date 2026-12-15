// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpsertSourceModelRequest : TeaModel {
        /// <summary>
        /// <para>The list of elements to create or update. Elements with the exact same type, domain, and name are replaced entirely rather than merged field by field. This operation only writes elements and does not delete any elements.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{
        ///     &quot;kind&quot;: &quot;log_set&quot;,
        ///     &quot;metadata&quot;: {
        ///         &quot;name&quot;: &quot;orders_log&quot;,
        ///         &quot;domain&quot;: &quot;sls&quot;
        ///     }
        /// }]</para>
        /// </summary>
        [NameInMap("elements")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Elements { get; set; }

    }

}
