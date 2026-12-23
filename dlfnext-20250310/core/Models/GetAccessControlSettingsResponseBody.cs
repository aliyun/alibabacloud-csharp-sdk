// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class GetAccessControlSettingsResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the current caller has permissions to update the tenant access control settings. A value of true indicates that the caller has the permissions, and a value of false indicates that the caller does not.</para>
        /// </summary>
        [NameInMap("canManage")]
        [Validation(Required=false)]
        public bool? CanManage { get; set; }

        /// <summary>
        /// <para>Indicates whether catalog visibility control is enabled. A value of true indicates that it is enabled, and a value of false indicates that it is disabled.</para>
        /// </summary>
        [NameInMap("catalogVisibilityEnabled")]
        [Validation(Required=false)]
        public bool? CatalogVisibilityEnabled { get; set; }

    }

}
