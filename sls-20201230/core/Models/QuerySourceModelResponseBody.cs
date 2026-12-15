// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class QuerySourceModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The data rows in the query result. If no data is matched, an empty array [] is returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<List<string>> Data { get; set; }

        /// <summary>
        /// <para>The column names matched by this query. The order corresponds one-to-one with the values in each data row. If no results are found, an empty array [] is returned.</para>
        /// </summary>
        [NameInMap("header")]
        [Validation(Required=false)]
        public List<string> Header { get; set; }

    }

}
