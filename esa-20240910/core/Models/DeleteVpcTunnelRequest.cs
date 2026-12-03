// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class DeleteVpcTunnelRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the VPC tunnel. The tunnel must be in the active state, and its routes must not be referenced by DNS records or source address pools.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234567890</para>
        /// </summary>
        [NameInMap("VpcTunnelId")]
        [Validation(Required=false)]
        public long? VpcTunnelId { get; set; }

    }

}
