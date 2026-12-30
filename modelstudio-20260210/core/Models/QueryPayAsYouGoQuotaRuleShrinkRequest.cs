// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ModelStudio20260210.Models
{
    public class QueryPayAsYouGoQuotaRuleShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The budget object type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>uid</para>
        /// </description></item>
        /// <item><description><para>workSpaceId</para>
        /// </description></item>
        /// <item><description><para>apiKeyId</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>workSpaceId</para>
        /// </summary>
        [NameInMap("accSubObjType")]
        [Validation(Required=false)]
        public string AccSubObjType { get; set; }

        /// <summary>
        /// <para>The list of budget objects.</para>
        /// <list type="bullet">
        /// <item><description><para>When accSubObjType is set to uid, specify the UID of the Alibaba Cloud account that initiates the request.</para>
        /// </description></item>
        /// <item><description><para>When accSubObjType is set to workSpaceId, specify the workspace ID.</para>
        /// </description></item>
        /// <item><description><para>When accSubObjType is set to apiKeyId, specify the API key ID.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;ws-123abc&quot;]</para>
        /// </summary>
        [NameInMap("accSubObjValues")]
        [Validation(Required=false)]
        public string AccSubObjValuesShrink { get; set; }

        /// <summary>
        /// <para>The billing cycle. Format: yyyy-MM-dd HH:mm:ss.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If this parameter is left empty, the current time is used by default to locate the billing cycle for rules and cumulative amounts.</description></item>
        /// </list>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01 00:00:00</para>
        /// </summary>
        [NameInMap("billTime")]
        [Validation(Required=false)]
        public string BillTime { get; set; }

    }

}
