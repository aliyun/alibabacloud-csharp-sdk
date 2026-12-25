// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateSubscriptionAndNotifyStrategyResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>3F81A2C7-0D6E-5B24-8A93-71B6C20E419F</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The updated subscription and notification policy.</para>
        /// </summary>
        [NameInMap("subscriptionAndNotifyStrategy")]
        [Validation(Required=false)]
        public SubscriptionAndNotifyStrategyForView SubscriptionAndNotifyStrategy { get; set; }

    }

}
