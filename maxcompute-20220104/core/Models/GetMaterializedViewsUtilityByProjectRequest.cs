// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMaterializedViewsUtilityByProjectRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to calculate cumulative statistics. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The cumulative value since creation.</description></item>
        /// <item><description>false: The value for a single day.
        /// Default value: true.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("sinceCreated")]
        [Validation(Required=false)]
        public bool? SinceCreated { get; set; }

    }

}
