// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateWorkspaceCrossAccountAcrConfigRequest : TeaModel {
        /// <summary>
        /// <para>Specify the new RAM pull role ARN and pass the impactToken obtained when the user confirms the list of associated agents. This credential must be provided even if the list is empty.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public UpdateWorkspaceCrossAccountAcrConfigRequestBody Body { get; set; }
        public class UpdateWorkspaceCrossAccountAcrConfigRequestBody : TeaModel {
            /// <summary>
            /// <para>The original credential obtained from the associated agent list during user confirmation. This parameter is required even if the number of associated agents is zero.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>opaque-confirmation</para>
            /// </summary>
            [NameInMap("impactToken")]
            [Validation(Required=false)]
            public string ImpactToken { get; set; }

            /// <summary>
            /// <para>The RAM pull role ARN of the account that owns the image. The role must trust agentcore.aliyuncs.com and have permissions to query the instance.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::1234567890123456:role/acr-pull</para>
            /// </summary>
            [NameInMap("pullRoleArn")]
            [Validation(Required=false)]
            public string PullRoleArn { get; set; }

        }

    }

}
