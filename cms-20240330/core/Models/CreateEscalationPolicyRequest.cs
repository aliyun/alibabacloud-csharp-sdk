// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateEscalationPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The configuration of the escalation policy, passed as a JSON object that contains the policy name and a list of escalation stages.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public IncidentEscalationPolicyForModify Body { get; set; }

        /// <summary>
        /// <para>The name of the CloudMonitor workspace where the escalation policy is to be created. The workspace must belong to the current account.</para>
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
