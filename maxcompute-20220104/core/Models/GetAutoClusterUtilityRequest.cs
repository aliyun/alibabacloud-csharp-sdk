// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoClusterUtilityRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the scope of benefit statistics. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Retrieves the cumulative benefits since clustering was applied.</description></item>
        /// <item><description>false: Retrieves the daily benefits from the latest batch of data.
        /// Default value: false.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("sinceCreated")]
        [Validation(Required=false)]
        public bool? SinceCreated { get; set; }

    }

}
