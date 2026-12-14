// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225.Models
{
    public class AddUserToOrganizationalUnitsRequest : TeaModel {
        /// <summary>
        /// <para>The list of organization IDs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[ou_wovwffm62xifdziem7an7xxxxx]</para>
        /// </summary>
        [NameInMap("organizationalUnitIds")]
        [Validation(Required=false)]
        public List<string> OrganizationalUnitIds { get; set; }

    }

}
