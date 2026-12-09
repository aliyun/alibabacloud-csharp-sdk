// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.EhpcInstant20230701.Models
{
    public class CreateVpcConnectionResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>896D338C-E4F4-41EC-A154-D605E5DE****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The ID of the network connectivity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vc-xxx</para>
        /// </summary>
        [NameInMap("VpcConnectionId")]
        [Validation(Required=false)]
        public string VpcConnectionId { get; set; }

    }

}
