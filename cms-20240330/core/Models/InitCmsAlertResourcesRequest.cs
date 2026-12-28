// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class InitCmsAlertResourcesRequest : TeaModel {
        /// <summary>
        /// <para>The name of the workspace for which to initialize alert resources. Only English letters, digits, periods (<c>.</c>), underscores (<c>_</c>), and hyphens (<c>-</c>) are supported. If this parameter is omitted, the service searches for an existing default workspace within the scope of the requested region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-1</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
