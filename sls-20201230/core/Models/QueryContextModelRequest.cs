// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class QueryContextModelRequest : TeaModel {
        /// <summary>
        /// <para>The SPL query statement. This parameter is required and cannot be an empty string. Otherwise, a 400 error is returned. It uses .umodel as the data source to query the element definitions of the model. Pipeline operations such as where, project, and limit are supported. Example: .umodel | where kind = &quot;log_set&quot; | limit 50.</para>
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
