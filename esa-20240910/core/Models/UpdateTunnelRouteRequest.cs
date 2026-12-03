// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class UpdateTunnelRouteRequest : TeaModel {
        /// <summary>
        /// <para>The description of the tunnel route. The description can be up to 512 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Production cluster</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The ID of the tunnel route. Both the route and its parent tunnel must be in the active state.</para>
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
