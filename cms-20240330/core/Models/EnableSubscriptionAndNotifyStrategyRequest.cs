// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnableSubscriptionAndNotifyStrategyRequest : TeaModel {
        /// <summary>
        /// <para>The name of the workspace where the policies to be enabled reside. The name can contain only letters, digits, underscores (<c>_</c>), and hyphens (<c>-</c>), and can be up to 64 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>demo-workspace</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
