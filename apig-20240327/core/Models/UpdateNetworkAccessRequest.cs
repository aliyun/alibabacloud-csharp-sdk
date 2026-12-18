// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateNetworkAccessRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the unmanaged security group required when adding a private network endpoint. The security group must belong to the original user VPC. Security groups are not changed for other directions. For explicit retries, use the original operation parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp1abc1234567890****</para>
        /// </summary>
        [NameInMap("endpointSecurityGroupId")]
        [Validation(Required=false)]
        public string EndpointSecurityGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the original operation for explicit retries. The ID must match the current incomplete operation or the most recently completed operation that has not been overridden by a subsequent operation. The target and security group parameters must be consistent. An overridden old ID returns a conflict.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b6324124-9abd-4166-845a-332e7730a141</para>
        /// </summary>
        [NameInMap("expectedOperationId")]
        [Validation(Required=false)]
        public string ExpectedOperationId { get; set; }

        /// <summary>
        /// <para>The expected network access type after the change. For example, if public network access is added to a private network gateway, set this parameter to private&amp;pubnet. If private network access is removed from a gateway that supports both public and private network access, set this parameter to pubnet.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>private&amp;pubnet</para>
        /// </summary>
        [NameInMap("networkAccessType")]
        [Validation(Required=false)]
        public string NetworkAccessType { get; set; }

    }

}
