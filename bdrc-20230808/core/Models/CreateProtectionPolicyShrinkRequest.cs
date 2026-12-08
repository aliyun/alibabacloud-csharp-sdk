// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class CreateProtectionPolicyShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the associated resource categories.</para>
        /// </summary>
        [NameInMap("BoundResourceCategoryIds")]
        [Validation(Required=false)]
        public string BoundResourceCategoryIdsShrink { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can generate the value from your client to ensure that the value is unique among different requests. The ClientToken parameter supports only ASCII characters.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the system automatically uses the <b>RequestId</b> of the API request as the <b>ClientToken</b>. The <b>RequestId</b> of each API request may be different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4-<b><b>-</b></b>-****-a1b2c3d4f5e6</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The name of the protection policy.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>My***Policy</para>
        /// </summary>
        [NameInMap("ProtectionPolicyName")]
        [Validation(Required=false)]
        public string ProtectionPolicyName { get; set; }

        /// <summary>
        /// <para>The region ID of the protection policy.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("ProtectionPolicyRegionId")]
        [Validation(Required=false)]
        public string ProtectionPolicyRegionId { get; set; }

        /// <summary>
        /// <para>The sub-protection policies.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("SubProtectionPolicies")]
        [Validation(Required=false)]
        public string SubProtectionPoliciesShrink { get; set; }

    }

}
