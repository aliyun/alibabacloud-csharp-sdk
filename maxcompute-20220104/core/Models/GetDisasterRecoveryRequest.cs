// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetDisasterRecoveryRequest : TeaModel {
        /// <summary>
        /// <para>Leave this parameter empty. The server determines the tenant based on the identity of the current caller. Specifying this parameter does not change the query scope.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890123456</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
