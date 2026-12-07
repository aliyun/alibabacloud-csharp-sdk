// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentHITLData20260810.Models
{
    public class ProcessApprovalResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the API request, which is used to correlate requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000002</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The approval status after the action is performed. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>APPROVED: The request is approved.</description></item>
        /// <item><description>REJECTED: The request is rejected.</description></item>
        /// <item><description>RECALLED: The request is recalled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>APPROVED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
