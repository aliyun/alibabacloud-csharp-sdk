// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateSubscriptionAndNotifyStrategyRequest : TeaModel {
        /// <summary>
        /// <para>The update content of the subscription and notification policy. The uuid field specifies the target policy, and the version field is used to verify the policy version. You can specify the basic information, subscription configuration, or notification configuration to be modified.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public SubscriptionAndNotifyStrategyForModify Body { get; set; }

        /// <summary>
        /// <para>The identifier of the workspace to which the subscription and notification policy to be updated belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1234567890123456-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
