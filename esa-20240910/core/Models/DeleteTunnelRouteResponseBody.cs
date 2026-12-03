// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class DeleteTunnelRouteResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-1234-5678-9012-E1F2G3H4I5J6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The status of the tunnel route.</para>
        /// 
        /// <b>Example:</b>
        /// <para>deleted</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The ID of the tunnel route.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567891</para>
        /// </summary>
        [NameInMap("TunnelRouteId")]
        [Validation(Required=false)]
        public long? TunnelRouteId { get; set; }

    }

}
