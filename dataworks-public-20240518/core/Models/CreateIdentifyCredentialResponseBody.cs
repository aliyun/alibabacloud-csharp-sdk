// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateIdentifyCredentialResponseBody : TeaModel {
        /// <summary>
        /// <para>The additional response fields. A successful response may only include <c>RequestId</c>. The result of the call is determined by the HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{   &quot;HttpStatusCode&quot;: 200,   &quot;Success&quot;: true }</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to troubleshoot API call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000-ABCD-EFG****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
