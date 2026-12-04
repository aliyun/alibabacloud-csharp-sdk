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
        /// <para>The access AK used for legacy tenant signatures. Omit this header during pre-release self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>your-gateway-access-key</para>
        /// </summary>
        [NameInMap("X-GW-Access")]
        [Validation(Required=false)]
        public string XGWAccess { get; set; }

        /// <summary>
        /// <para>The request random string used for legacy tenant signatures, regenerated for each request. Omit this header during pre-release self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cbe5a839-2a4e-4992-a621-10f1ba894cd8</para>
        /// </summary>
        [NameInMap("X-GW-Nonce")]
        [Validation(Required=false)]
        public string XGWNonce { get; set; }

        /// <summary>
        /// <para>The HMAC-SHA256 signature used for legacy tenant signatures, represented as a 64-character lowercase hexadecimal string. Omit this header during pre-release self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000000000000000000000000000000000000000000000000000000000000000</para>
        /// </summary>
        [NameInMap("X-GW-Signature")]
        [Validation(Required=false)]
        public string XGWSignature { get; set; }

        /// <summary>
        /// <para>The UNIX timestamp in milliseconds used for legacy tenant signatures. Omit this header during pre-release self-service activation and probing.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800000000000</para>
        /// </summary>
        [NameInMap("X-GW-Timestamp")]
        [Validation(Required=false)]
        public string XGWTimestamp { get; set; }

        /// <summary>
        /// <para>The required customer request correlation ID. Exactly one value is allowed, matching <c>[A-Za-z0-9._:-]{1,128}</c>. The server-reserved prefix <c>gw-ingress-</c> cannot be used. It is used only to correlate this call, and is not an order ID or an idempotency token.</para>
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
