// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class GetSubscriptionAndNotifyStrategyResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>1A2B3C4D-5E6F-4A7B-8C9D-0E1F2A3B4C5D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The details of the subscription and notification policy, including the basic information of the policy and the associated subscription and notification configurations.</para>
        /// </summary>
        [NameInMap("subscriptionAndNotifyStrategy")]
        [Validation(Required=false)]
        public SubscriptionAndNotifyStrategyForView SubscriptionAndNotifyStrategy { get; set; }

    }

}
