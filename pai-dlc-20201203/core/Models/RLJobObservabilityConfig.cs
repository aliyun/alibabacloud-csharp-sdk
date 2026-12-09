// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class RLJobObservabilityConfig : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable the Ray Dashboard entry point. The default value is true for the Ray backend and false for the Monarch backend. Monarch does not accept true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("RayDashboardEnabled")]
        [Validation(Required=false)]
        public bool? RayDashboardEnabled { get; set; }

        /// <summary>
        /// <para>Specifies whether training observability data collection is enabled. Default value: true.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("XfuseEnabled")]
        [Validation(Required=false)]
        public bool? XfuseEnabled { get; set; }

    }

}
