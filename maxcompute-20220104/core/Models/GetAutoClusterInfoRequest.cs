// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetAutoClusterInfoRequest : TeaModel {
        /// <summary>
        /// <para>The name of the schema to which the table belongs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sales</para>
        /// </summary>
        [NameInMap("schema")]
        [Validation(Required=false)]
        public string Schema { get; set; }

        /// <summary>
        /// <para>The scope of benefit statistics. A value of false indicates that the daily benefits from the latest batch of data are retrieved. A value of true indicates that the cumulative benefits after clustering is applied are calculated. Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("sinceCreated")]
        [Validation(Required=false)]
        public bool? SinceCreated { get; set; }

    }

}
