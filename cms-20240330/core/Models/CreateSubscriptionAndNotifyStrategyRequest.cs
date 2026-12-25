// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateSubscriptionAndNotifyStrategyRequest : TeaModel {
        /// <summary>
        /// <para>The JSON configuration for creating the subscription and notification policy. <c>notifyStrategy</c> is used to configure the notification policy, and <c>subscription</c> is used to configure the associated primary subscription.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public SubscriptionAndNotifyStrategyForModify Body { get; set; }

        /// <summary>
        /// <para>The identifier of the workspace where the subscription and notification policy is to be created. Only letters, digits, underscores (<c>_</c>), and hyphens (<c>-</c>) are supported. The maximum length is 64 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-workspace</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
