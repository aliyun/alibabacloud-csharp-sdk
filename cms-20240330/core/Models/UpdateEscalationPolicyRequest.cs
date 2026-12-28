// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateEscalationPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The update configuration for the incident escalation policy. For field definitions, see <c>IncidentEscalationPolicyForModify</c>.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public IncidentEscalationPolicyForModify Body { get; set; }

        /// <summary>
        /// <para>The name of the workspace to which the incident escalation policy to be updated belongs.</para>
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
