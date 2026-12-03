// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class GetWafQuotaRequest : TeaModel {
        /// <summary>
        /// <para>The paths of WAF quotas. Examples:</para>
        /// <list type="bullet">
        /// <item><description>managed_rules_group: the quota for WAF managed rule groups.</description></item>
        /// <item><description>list: the quota for custom lists.</description></item>
        /// <item><description>page: the quota for custom response pages.</description></item>
        /// <item><description>scene_policy: the quota for scenario-specific protection.</description></item>
        /// </list>
        /// <remarks>
        /// <para>When you call this operation, Paths is a required parameter. If this parameter is not provided, the API returns InvalidParameter (400), which indicates that the input parameter validation failed.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>page</para>
        /// </summary>
        [NameInMap("Paths")]
        [Validation(Required=false)]
        public string Paths { get; set; }

    }

}
