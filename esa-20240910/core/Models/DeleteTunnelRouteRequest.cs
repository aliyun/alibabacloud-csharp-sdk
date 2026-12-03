// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class DeleteTunnelRouteRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the tunnel route. Both the route and its parent tunnel must be in the active state, and the route must not be referenced.</para>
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
