// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateTenantUserRolesRequest : TeaModel {
        /// <summary>
        /// <para>The user account ID in the MaxCompute tenant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100931896542****</para>
        /// </summary>
        [NameInMap("accountId")]
        [Validation(Required=false)]
        public string AccountId { get; set; }

        /// <summary>
        /// <para>The list of tenant role names to be granted to the user.</para>
        /// </summary>
        [NameInMap("grant")]
        [Validation(Required=false)]
        public List<string> Grant { get; set; }

        /// <summary>
        /// <para>The list of tenant role names to be revoked from the user.</para>
        /// </summary>
        [NameInMap("revoke")]
        [Validation(Required=false)]
        public List<string> Revoke { get; set; }

    }

}
