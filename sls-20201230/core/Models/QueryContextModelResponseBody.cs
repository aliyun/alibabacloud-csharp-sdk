// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class QueryContextModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The array of result rows. Each row is an array whose elements correspond one-to-one in order with the header. An empty array [] is returned if no matches are found.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<List<string>> Data { get; set; }

        /// <summary>
        /// <para>The array of column names. The columns vary based on the projection in the SPL query. If no explicit projection is specified, the default columns are kind, metadata, schema, and spec.</para>
        /// </summary>
        [NameInMap("header")]
        [Validation(Required=false)]
        public List<string> Header { get; set; }

    }

}
