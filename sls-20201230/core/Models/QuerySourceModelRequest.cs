// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class QuerySourceModelRequest : TeaModel {
        /// <summary>
        /// <para>The SPL query statement. This parameter cannot be empty. The data source is fixed to .umodel, which represents all elements in the model of the current project. Use the pipe operator (|) to perform filtering, projection, and limiting. Example: .umodel | where kind = &quot;log_set&quot; | limit 50.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>.umodel | where kind = &quot;log_set&quot; | limit 50</para>
        /// </summary>
        [NameInMap("query")]
        [Validation(Required=false)]
        public string Query { get; set; }

    }

}
