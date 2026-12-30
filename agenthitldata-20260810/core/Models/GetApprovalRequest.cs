// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentHITLData20260810.Models
{
    public class GetApprovalRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the approval request. The ID can be up to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>APR-cn-hangzhou-00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("ApprovalReqId")]
        [Validation(Required=false)]
        public string ApprovalReqId { get; set; }

    }

}
