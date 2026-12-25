// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateSubscriptionAndNotifyStrategyResponseBody : TeaModel {
        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>7d0c0a2e-3b41-4f86-9c12-5a67b8d290e3</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The created subscription and notification policy.</para>
        /// </summary>
        [NameInMap("subscriptionAndNotifyStrategy")]
        [Validation(Required=false)]
        public SubscriptionAndNotifyStrategyForModify SubscriptionAndNotifyStrategy { get; set; }

    }

}
