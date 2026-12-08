// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BDRC20230808.Models
{
    public class UpdateProtectionPolicyRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the associated resource categories.</para>
        /// </summary>
        [NameInMap("BoundResourceCategoryIds")]
        [Validation(Required=false)]
        public List<string> BoundResourceCategoryIds { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You can generate the value from your client and ensure that the value is unique across different requests. The client token can contain only ASCII characters. Note: If you do not specify this parameter, the system automatically uses the RequestId of the API request as the client token. The RequestId of each API request may be different.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4-<b><b>-</b></b>-****-a1b2c3d4f5e6</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The name of the protection policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>My***Policy</para>
        /// </summary>
        [NameInMap("ProtectionPolicyName")]
        [Validation(Required=false)]
        public string ProtectionPolicyName { get; set; }

        /// <summary>
        /// <para>The enabled sub-protection policies.</para>
        /// </summary>
        [NameInMap("SubProtectionPolicies")]
        [Validation(Required=false)]
        public List<UpdateProtectionPolicyRequestSubProtectionPolicies> SubProtectionPolicies { get; set; }
        public class UpdateProtectionPolicyRequestSubProtectionPolicies : TeaModel {
            /// <summary>
            /// <para>The configuration of the sub-protection policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;autoSnapshotPolicyId&quot;:&quot;sp-123***7890&quot;}</para>
            /// </summary>
            [NameInMap("Config")]
            [Validation(Required=false)]
            public string Config { get; set; }

            /// <summary>
            /// <para>The type of the sub-protection policy.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ECS_AUTO_SNAPSHOT_POLICY</para>
            /// </summary>
            [NameInMap("SubProtectionPolicyType")]
            [Validation(Required=false)]
            public string SubProtectionPolicyType { get; set; }

        }

    }

}
