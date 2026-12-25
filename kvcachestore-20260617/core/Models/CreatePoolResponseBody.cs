// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Kvcachestore20260617.Models
{
    public class CreatePoolResponseBody : TeaModel {
        /// <summary>
        /// <para>The order ID in the Lingxiao sales domain. Production and deployment progress is subject to asynchronous processes. You can call GetPool to query the pool status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026110400012345678</para>
        /// </summary>
        [NameInMap("OrderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>The ID of the created pool, in the g3p-xxxxxx format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kvcs-pool-xxx</para>
        /// </summary>
        [NameInMap("PoolId")]
        [Validation(Required=false)]
        public string PoolId { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request-id-xxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
