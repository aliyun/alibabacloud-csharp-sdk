// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class RechargeGatewayQuotaRuleSubjectPackageRequest : TeaModel {
        /// <summary>
        /// <para>The number of credits added to the supplemental package. Use a string representing a positive decimal integer.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("amount")]
        [Validation(Required=false)]
        public string Amount { get; set; }

        /// <summary>
        /// <para>The idempotency token that is unique within the tenant. The token is case-sensitive, cannot be empty or contain only whitespace, and can be up to 128 UTF-8 bytes in length. Use a new token for different recharges. Retain the original token and parameters for timeout retries.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>recharge-uuid-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The optional validation value for the recharge target. You can obtain this value by querying the usage details under the quota rule. If this value is provided, the system verifies whether the binding relationship and the associated quota period have changed. If they have changed, the recharge is rejected. If this value is not provided, the system performs the recharge based on the valid binding relationship and the current quota period at the time the request is first accepted. This parameter does not support empty strings or null values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opaque-window-context</para>
        /// </summary>
        [NameInMap("rechargeContext")]
        [Validation(Required=false)]
        public string RechargeContext { get; set; }

        /// <summary>
        /// <para>The remark for this recharge. The remark can be up to 100 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Temporarily increase test quota</para>
        /// </summary>
        [NameInMap("remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

    }

}
