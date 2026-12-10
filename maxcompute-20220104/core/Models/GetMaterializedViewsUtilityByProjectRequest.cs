// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetMaterializedViewsUtilityByProjectRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to accumulate statistics. A value of true indicates that the statistics are accumulated since creation. A value of false indicates that the statistics are calculated for a single day. Default value: true.</para>
        /// </summary>
        [NameInMap("sinceCreated")]
        [Validation(Required=false)]
        public bool? SinceCreated { get; set; }

    }

}
