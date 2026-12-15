// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class GetAccessControlSettingsResponseBody : TeaModel {
        /// <summary>
        /// <para>Indicates whether the current caller has permissions to update the tenant access control settings. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The caller has permissions to update the settings.</description></item>
        /// <item><description>false: The caller does not have permissions to update the settings.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("canManage")]
        [Validation(Required=false)]
        public bool? CanManage { get; set; }

        /// <summary>
        /// <para>Indicates whether catalog visibility control is enabled. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Enabled.</description></item>
        /// <item><description>false: Disabled.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("catalogVisibilityEnabled")]
        [Validation(Required=false)]
        public bool? CatalogVisibilityEnabled { get; set; }

    }

}
