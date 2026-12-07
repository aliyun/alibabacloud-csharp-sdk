// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class SwitchCrossRegionReplicationRequest : TeaModel {
        /// <summary>
        /// <para>Optional. The server uses the tenant ID associated with the current request identity to verify project ownership. Specifying this parameter does not change the tenant to which the operation belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000000000000000</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
