// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMaterializedViewsUtilityRequest : TeaModel {
        /// <summary>
        /// <para>The statistical scope. A value of true indicates the cumulative benefits up to the latest statistics date. A value of false indicates the benefits of the previous day. Default value: true.</para>
        /// </summary>
        [NameInMap("sinceCreated")]
        [Validation(Required=false)]
        public bool? SinceCreated { get; set; }

    }

}
