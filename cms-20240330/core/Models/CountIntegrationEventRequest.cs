// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CountIntegrationEventRequest : TeaModel {
        /// <summary>
        /// <para>The name of the workspace where the integration access policy resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-0000000000000000-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
