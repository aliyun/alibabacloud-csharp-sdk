// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class DeleteSourceModelElementResponseBody : TeaModel {
        /// <summary>
        /// <para>The status of the operation. A value of success is returned if the deletion succeeds. Deleting a non-existent element also returns success. When an element is deleted, storage links that use it as an endpoint are also deleted. However, other elements that are no longer referenced are not reclaimed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
