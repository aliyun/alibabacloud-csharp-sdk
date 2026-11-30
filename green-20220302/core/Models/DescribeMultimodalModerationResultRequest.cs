// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Green20220302.Models
{
    public class DescribeMultimodalModerationResultRequest : TeaModel {
        /// <summary>
        /// <para>The Data.ReqId field returned by the MultimodalAsyncModeration operation. This parameter is required. If you do not specify this parameter, the operation returns an HTTP 400 error with the message &quot;parameter is null(reqId)&quot;.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAA-BBBBB-AIXI-1314-CCCCC</para>
        /// </summary>
        [NameInMap("ReqId")]
        [Validation(Required=false)]
        public string ReqId { get; set; }

    }

}
