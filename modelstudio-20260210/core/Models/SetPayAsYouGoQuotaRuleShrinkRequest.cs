// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ModelStudio20260210.Models
{
    public class SetPayAsYouGoQuotaRuleShrinkRequest : TeaModel {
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
        /// <item><description><para>If accSubObjType is set to uid, specify the UID of the Alibaba Cloud account that initiates the request.</para>
        /// </description></item>
        /// <item><description><para>If accSubObjType is set to workSpaceId, specify the workspace ID.</para>
        /// </description></item>
        /// <item><description><para>If accSubObjType is set to apiKeyId, specify the API key ID.</para>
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
        /// <para>The status of the alert rule. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>active: Valid.</para>
        /// </description></item>
        /// <item><description><para>disabled: Disabled.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>active</para>
        /// </summary>
        [NameInMap("alertStatus")]
        [Validation(Required=false)]
        public string AlertStatus { get; set; }

        /// <summary>
        /// <para>The budget alert threshold. Specify a percentage value. For example, to set the alert threshold to 80%, enter 80.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>80</para>
        /// </summary>
        [NameInMap("alertThresholdAmount")]
        [Validation(Required=false)]
        public double? AlertThresholdAmount { get; set; }

        /// <summary>
        /// <para>Specifies whether to immediately stop services when the budget is reached. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>active: Enabled.</para>
        /// </description></item>
        /// <item><description><para>disabled: Disabled.</para>
        /// <remarks>
        /// <para>Notice: If AlertStatus is set to disabled, the server forcibly sets this parameter to disabled. If alerting is disabled, the start and stop feature is also disabled.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>active</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The upper limit threshold of the budget. Unit: CNY or USD, depending on the currency of the customer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("thresholdAmount")]
        [Validation(Required=false)]
        public double? ThresholdAmount { get; set; }

    }

}
