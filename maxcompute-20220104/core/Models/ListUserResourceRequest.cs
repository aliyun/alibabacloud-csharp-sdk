// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListUserResourceRequest : TeaModel {
        /// <summary>
        /// <para>The billing method used for filtering. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>payasyougo: pay-as-you-go</description></item>
        /// <item><description>subscription: subscription</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>payasyougo</para>
        /// </summary>
        [NameInMap("billingMethod")]
        [Validation(Required=false)]
        public string BillingMethod { get; set; }

        /// <summary>
        /// <para>The ID of the region where the resource resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
