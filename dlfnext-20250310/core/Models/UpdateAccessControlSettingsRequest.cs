// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class UpdateAccessControlSettingsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether Catalog visibility control is enabled. Valid values:</para>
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
