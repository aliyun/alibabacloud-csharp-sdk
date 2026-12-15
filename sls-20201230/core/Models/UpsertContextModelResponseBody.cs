// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpsertContextModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The status of the call result. If the write operation is successful, success is returned. A single model can contain up to 50,000 elements, and a single request can include up to 2,000 elements. If either limit is exceeded, no elements are written in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
