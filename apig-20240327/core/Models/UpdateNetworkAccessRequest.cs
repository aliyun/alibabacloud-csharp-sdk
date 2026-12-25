// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateNetworkAccessRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the unmanaged security group required when adding a private network endpoint. The security group must belong to the original user VPC. The security group is not changed for other directions. For explicit retries, use the original operation parameters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp1abc1234567890****</para>
        /// </summary>
        [NameInMap("endpointSecurityGroupId")]
        [Validation(Required=false)]
        public string EndpointSecurityGroupId { get; set; }

        /// <summary>
        /// <para>The ID of the original operation for explicit retry. The ID must match the current incomplete operation or the most recently completed operation that What to do next does not override. The target and security group parameters must be consistent. An old ID with an override returns a conflict.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b6324124-9abd-4166-845a-332e7730a141</para>
        /// </summary>
        [NameInMap("expectedOperationId")]
        [Validation(Required=false)]
        public string ExpectedOperationId { get; set; }

        /// <summary>
        /// <para>The expected network access type after the change. For example, if you add public network access to a private network gateway, set this parameter to private&amp;pubnet. If you remove private network access from a gateway that supports both public and private network access, set this parameter to pubnet.</para>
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
