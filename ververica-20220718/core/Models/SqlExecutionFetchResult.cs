// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class SqlExecutionFetchResult : TeaModel {
        /// <summary>
        /// <para>The data results of the SQL query statement.</para>
        /// </summary>
        [NameInMap("dqlResult")]
        [Validation(Required=false)]
        public DqlResult DqlResult { get; set; }

        /// <summary>
        /// <para>The execution information of the SQL script.</para>
        /// </summary>
        [NameInMap("sqlExecution")]
        [Validation(Required=false)]
        public SqlExecution SqlExecution { get; set; }

    }

}
