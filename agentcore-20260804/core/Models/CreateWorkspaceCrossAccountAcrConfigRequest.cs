// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class CreateWorkspaceCrossAccountAcrConfigRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the ACR Enterprise instance ID and RAM pull role ARN of the account that owns the image for shared use in the current workspace.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public CreateWorkspaceCrossAccountAcrConfigRequestBody Body { get; set; }
        public class CreateWorkspaceCrossAccountAcrConfigRequestBody : TeaModel {
            /// <summary>
            /// <para>The ACR Enterprise instance ID of the account that owns the image. The instance must be in the same region as the current workspace.</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cri-example</para>
            /// </summary>
            [NameInMap("instanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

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
