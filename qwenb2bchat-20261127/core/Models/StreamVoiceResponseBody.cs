// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class StreamVoiceResponseBody : TeaModel {
        /// <summary>
        /// <para>Describes only the request identifier for the WebSocket access or handshake. Does not represent subsequent voice turns or audio results. After a successful connection, use the VoiceEvent text events and VoiceOutputAudio binary frames described below. Do not treat the entire WSS connection as a single JSON response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-platform-request-id</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
