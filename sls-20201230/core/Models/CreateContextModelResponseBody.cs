// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class CreateContextModelResponseBody : TeaModel {
        /// <summary>
        /// <para>The call result status. If the creation is successful, <c>success</c> is returned. If the call fails, the error is indicated by the HTTP status code and <c>errorCode</c>, and this field is not returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
