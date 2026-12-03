// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class DedicatedIpPoolUpdateResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the IP address pool.</para>
        /// 
        /// <b>Example:</b>
        /// <para>55xxxcff-ff22-4c00-854b-8997xxxxxx3a</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9724682-1A02-5B00-9644-E13F5FE95556</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
