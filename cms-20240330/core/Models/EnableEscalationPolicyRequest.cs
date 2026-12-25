// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnableEscalationPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the workspace to which the upgrade policy to be enabled belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1234567890123456-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
