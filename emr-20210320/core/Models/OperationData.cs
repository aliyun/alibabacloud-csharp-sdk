// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class OperationData : TeaModel {
        /// <summary>
        /// <para>actualDeliveredAmounts</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("actualDeliveredAmounts")]
        [Validation(Required=false)]
        public int? ActualDeliveredAmounts { get; set; }

        /// <summary>
        /// <para>The list of instance IDs for which refunds failed.</para>
        /// </summary>
        [NameInMap("failedRefundInstanceIds")]
        [Validation(Required=false)]
        public List<string> FailedRefundInstanceIds { get; set; }

        /// <summary>
        /// <para>toBeDeliveredAmounts</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("toBeDeliveredAmounts")]
        [Validation(Required=false)]
        public int? ToBeDeliveredAmounts { get; set; }

    }

}
