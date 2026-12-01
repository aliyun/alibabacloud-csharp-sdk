// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class OpenServiceHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>The access key used for legacy tenant signatures. Omit this parameter during staging self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>your-gateway-access-key</para>
        /// </summary>
        [NameInMap("X-GW-Access")]
        [Validation(Required=false)]
        public string XGWAccess { get; set; }

        /// <summary>
        /// <para>The random string used for legacy tenant signatures. Regenerate it for each request. Omit this parameter during staging self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cbe5a839-2a4e-4992-a621-10f1ba894cd8</para>
        /// </summary>
        [NameInMap("X-GW-Nonce")]
        [Validation(Required=false)]
        public string XGWNonce { get; set; }

        /// <summary>
        /// <para>The HMAC-SHA256 signature used for legacy tenant signatures, which is a 64-character lowercase hexadecimal string. Omit this parameter during staging self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000000000000000000000000000000000000000000000000000000000000000</para>
        /// </summary>
        [NameInMap("X-GW-Signature")]
        [Validation(Required=false)]
        public string XGWSignature { get; set; }

        /// <summary>
        /// <para>The UNIX millisecond timestamp used for legacy tenant signatures. Omit this parameter during staging self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800000000000</para>
        /// </summary>
        [NameInMap("X-GW-Timestamp")]
        [Validation(Required=false)]
        public string XGWTimestamp { get; set; }

        /// <summary>
        /// <para>The required customer request correlation ID. Exactly one ID is allowed, matching the pattern <c>[A-Za-z0-9._:-]{1,128}</c>. The <c>gw-ingress-</c> reserved prefix cannot be used. This ID is only used to correlate the current call and is not an order ID or idempotency token.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>open-service-001</para>
        /// </summary>
        [NameInMap("X-Request-Id")]
        [Validation(Required=false)]
        public string XRequestId { get; set; }

    }

}
