// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateNetworkMappingResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. The value is 200 if the call is successful, or a numeric string representing the error code if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message. The value is successful if the call is successful, or the error description if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the network mapping.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nm-000lzfxh3rh93zxxz39h</para>
        /// </summary>
        [NameInMap("NetworkMappingId")]
        [Validation(Required=false)]
        public string NetworkMappingId { get; set; }

        /// <summary>
        /// <para>The ID of the request. The ID is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. If the value is false, the gateway maps the response to an API error based on the Code and Message values.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
