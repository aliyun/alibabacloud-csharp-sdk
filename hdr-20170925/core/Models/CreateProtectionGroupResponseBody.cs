// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateProtectionGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. The value is 200 if the call succeeds. If the call fails, the value is the numeric string of the error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message. The value is successful if the call succeeds. If the call fails, the value is the error description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the protection group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-000dr7p9vj91vrpprv19</para>
        /// </summary>
        [NameInMap("ProtectionGroupId")]
        [Validation(Required=false)]
        public string ProtectionGroupId { get; set; }

        /// <summary>
        /// <para>The request ID. The ID is generated and forwarded by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful. If the value is false, the gateway maps the Code and Message fields to an API error.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
