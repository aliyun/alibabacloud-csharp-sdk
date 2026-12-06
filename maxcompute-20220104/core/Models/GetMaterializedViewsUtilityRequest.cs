// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMaterializedViewsUtilityRequest : TeaModel {
        /// <summary>
        /// <para>The statistical scope. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: cumulative benefits up to the latest statistical date.</description></item>
        /// <item><description>false: benefits of the previous day.
        /// Default value: true.</description></item>
        /// </list>
        /// </summary>
        [NameInMap("sinceCreated")]
        [Validation(Required=false)]
        public bool? SinceCreated { get; set; }

    }

}
