// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UntagResourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request. You can use the request ID to query request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The response returned after the tag processing flow is completed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public string Data { get; set; }

    }

}
