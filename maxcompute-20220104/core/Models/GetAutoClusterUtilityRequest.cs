// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoClusterUtilityRequest : TeaModel {
        /// <summary>
        /// <para>The scope of benefit statistics. A value of false indicates that the daily benefits from the latest batch of data are retrieved. A value of true indicates that the cumulative benefits since clustering was applied are retrieved. Default value: false.</para>
        /// </summary>
        [NameInMap("sinceCreated")]
        [Validation(Required=false)]
        public bool? SinceCreated { get; set; }

    }

}
