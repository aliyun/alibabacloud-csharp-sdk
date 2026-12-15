// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AccessAnalyzer20240201.Models
{
    public class FindingsStatisticsExternalAccessFindingsStatisticsResourceTypeStatisticsValue : TeaModel {
        /// <summary>
        /// <para>The number of active findings with external access for the resource type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("TotalActiveCrossAccount")]
        [Validation(Required=false)]
        public long? TotalActiveCrossAccount { get; set; }

        /// <summary>
        /// <para>The number of active findings with public access for the resource type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("TotalActivePublic")]
        [Validation(Required=false)]
        public long? TotalActivePublic { get; set; }

    }

}
