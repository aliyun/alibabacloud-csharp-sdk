// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class SubscriptionAndNotifyStrategyForModify : TeaModel {
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        [NameInMap("enabled")]
        [Validation(Required=false)]
        public bool? Enabled { get; set; }

        /// <summary>
        /// <para>可省略，后端会从 notifyStrategy 派生</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        [NameInMap("notifyStrategy")]
        [Validation(Required=false)]
        public NotifyStrategyForSNSModify NotifyStrategy { get; set; }

        [NameInMap("responsePlan")]
        [Validation(Required=false)]
        public IncidentResponsePlanForSNSModify ResponsePlan { get; set; }

        [NameInMap("subscription")]
        [Validation(Required=false)]
        public SubscriptionForSNSModify Subscription { get; set; }

        /// <summary>
        /// <para>Update 专用，对成员订阅做 create/update/remove 批量调整</para>
        /// </summary>
        [NameInMap("subscriptions")]
        [Validation(Required=false)]
        public List<SubscriptionOp> Subscriptions { get; set; }

        /// <summary>
        /// <para>Update 必填，Create 可省略由后端生成</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

        /// <summary>
        /// <para>Update 必填，与后端记录一致才能写入；不一致返回 OPTIMISTIC_LOCK_FAILED</para>
        /// </summary>
        [NameInMap("version")]
        [Validation(Required=false)]
        public int? Version { get; set; }

    }

}
