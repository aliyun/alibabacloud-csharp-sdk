// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class DeleteVpcConnectionRequest : TeaModel {
        /// <summary>
        /// <para>The network connectivity ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vc-xxx</para>
        /// </summary>
        [NameInMap("VpcConnectionId")]
        [Validation(Required=false)]
        public string VpcConnectionId { get; set; }

    }

}
