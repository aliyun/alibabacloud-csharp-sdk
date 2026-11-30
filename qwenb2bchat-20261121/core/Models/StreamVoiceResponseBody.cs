// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261121.Models
{
    public class StreamVoiceResponseBody : TeaModel {
        /// <summary>
        /// <para>Used to track the connection handshake. The upgraded business frames use communication.requestId to correlate the current turn task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A3677B53-C3AE-5F04-953E-AA332CABB87B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
