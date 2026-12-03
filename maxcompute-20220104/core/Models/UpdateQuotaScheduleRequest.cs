// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateQuotaScheduleRequest : TeaModel {
        /// <summary>
        /// <para>A JSON array. For daily schedule items, specify type=daily, plan, condition.at, and timezone. Both condition.at and the optional condition.after use the 24-hour HH:mm format. The timezone defaults to UTC+8. To manually trigger an execution, send a separate item with type=once and plan. A maximum of one once item is allowed per request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///   {
        ///     &quot;id&quot;: &quot;business_hours&quot;,
        ///     &quot;type&quot;: &quot;daily&quot;,
        ///     &quot;condition&quot;: {
        ///       &quot;at&quot;: &quot;08:30&quot;
        ///     },
        ///     &quot;plan&quot;: &quot;business_hours&quot;,
        ///     &quot;timezone&quot;: &quot;UTC+8&quot;
        ///   }
        /// ]</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-chengdu</para>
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
