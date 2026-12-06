// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetExistUserResourceRegionRequest : TeaModel {
        /// <summary>
        /// <para>Filters by billing method. Valid values: payasyougo for pay-as-you-go, and subscription for subscription.</para>
        /// 
        /// <b>Example:</b>
        /// <para>payasyougo</para>
        /// </summary>
        [NameInMap("billingMethod")]
        [Validation(Required=false)]
        public string BillingMethod { get; set; }

        /// <summary>
        /// <para>The region ID used to filter user resources.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
