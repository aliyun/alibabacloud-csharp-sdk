// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateQuotaPlanRequest : TeaModel {
        /// <summary>
        /// <para>The JSON object that contains the plan name and quota configurations. Each item in quota.subQuotaInfoList must include the nickName of the secondary quota. If the request body contains a tenant ID or region ID, it must match the tenant ID and region ID of the current request. Replace the quota and CU values in the example with the current configurations of the target plan.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///   &quot;name&quot;: &quot;business_hours&quot;,
        ///   &quot;quota&quot;: {
        ///     &quot;nickName&quot;: &quot;example_compute_p&quot;,
        ///     &quot;parameter&quot;: {
        ///       &quot;minCU&quot;: 40,
        ///       &quot;maxCU&quot;: 40
        ///     },
        ///     &quot;subQuotaInfoList&quot;: [
        ///       {
        ///         &quot;nickName&quot;: &quot;example_compute_batch&quot;,
        ///         &quot;type&quot;: &quot;FUXI_ONLINE&quot;,
        ///         &quot;parameter&quot;: {
        ///           &quot;minCU&quot;: 40,
        ///           &quot;maxCU&quot;: 40
        ///         }
        ///       }
        ///     ]
        ///   }
        /// }</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The tenant ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>478403690625249</para>
        /// </summary>
        [NameInMap("tenantId")]
        [Validation(Required=false)]
        public string TenantId { get; set; }

    }

}
