// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class GetTunnelRouteRequest : TeaModel {
        /// <summary>
        /// <para>The tunnel route ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567891</para>
        /// </summary>
        [NameInMap("TunnelRouteId")]
        [Validation(Required=false)]
        public long? TunnelRouteId { get; set; }

    }

}
