// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpCreateServiceLinkedRoleResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the service-linked role is successfully activated. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Activated.</description></item>
        /// <item><description>false: Not activated.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("HasPermission")]
        [Validation(Required=false)]
        public bool? HasPermission { get; set; }

        /// <summary>
        /// <para>The unique ID of the request. You can use the ID to query call records.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7C1D2A98-8B6C-4213-9139-861EDF84EE39</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
