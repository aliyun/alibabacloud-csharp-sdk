// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class ChatHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>Optional. You can pass application/json for a complete JSON response or text/event-stream for SSE. The client must specify the response format by using the boolean parameter params.responseStreaming in the body.</para>
        /// 
        /// <b>Example:</b>
        /// <para>application/json</para>
        /// </summary>
        [NameInMap("Accept")]
        [Validation(Required=false)]
        public string Accept { get; set; }

        /// <summary>
        /// <para>Optional. A value of enable indicates SSE. For each request, you must explicitly specify the boolean parameter params.responseStreaming in the body. This header does not replace X-GW-Protocol or the X-GW signature.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enable</para>
        /// </summary>
        [NameInMap("X-DashScope-SSE")]
        [Validation(Required=false)]
        public string XDashScopeSSE { get; set; }

        /// <summary>
        /// <para>Required. The business gateway AK issued by the service provider, which is used to identify the tenant and business credentials. It is not the Alibaba Cloud AK used for POP authentication. Pass only one non-empty value each time. The business SK is used only on the client side to calculate the signature and is not sent with the request.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-gateway-access</para>
        /// </summary>
        [NameInMap("X-GW-Access")]
        [Validation(Required=false)]
        public string XGWAccess { get; set; }

        /// <summary>
        /// <para>Required. A unique and non-empty random string for each attempt, such as a UUID. Old signatures cannot be replayed. Regenerate the nonce, timestamp, and signature for retries.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c093adf9-287a-4684-982a-1aea5a248c2e</para>
        /// </summary>
        [NameInMap("X-GW-Nonce")]
        [Validation(Required=false)]
        public string XGWNonce { get; set; }

        /// <summary>
        /// <para>For lower camel case requests and responses in this document, you must explicitly pass aliyun-roa, and pass it only once. If omitted, the legacy protocol is selected, and you cannot directly copy the lower camel case body. This header does not participate in the business HMAC and does not replace POP authentication or X-GW-* business signatures.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aliyun-roa</para>
        /// </summary>
        [NameInMap("X-GW-Protocol")]
        [Validation(Required=false)]
        public string XGWProtocol { get; set; }

        /// <summary>
        /// <para>Required. A 64-character lowercase hexadecimal HMAC-SHA256 signature calculated by using the business gateway SK. The six segments are concatenated with line feeds without a trailing line feed: METHOD, PATH, CANONICAL_QUERY, BODY_SHA256_HEX, TIMESTAMP, and NONCE. The original query string is split by &amp;, empty items are removed, and the items are sorted in lexicographical order without decoding or re-encoding. The body is digested based on the actual UTF-8 bytes sent. For specific dual-signature examples, see the API operation description.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0000000000000000000000000000000000000000000000000000000000000000</para>
        /// </summary>
        [NameInMap("X-GW-Signature")]
        [Validation(Required=false)]
        public string XGWSignature { get; set; }

        /// <summary>
        /// <para>Required. A numeric string representing the current Unix millisecond timestamp. The valid time window depends on the credential configuration. The signature canonical string uses the exact same string as this header. Regenerate the timestamp, nonce, and signature for each retry.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794787200000</para>
        /// </summary>
        [NameInMap("X-GW-Timestamp")]
        [Validation(Required=false)]
        public string XGWTimestamp { get; set; }

        /// <summary>
        /// <para>Required. Exactly one value is allowed, and it must be exactly the same as communication.requestId. The format is [A-Za-z0-9._:-]{1,128}. The reserved prefix gw-ingress- is not allowed. Example: chat-20261118-001. This is a business correlation ID and does not guarantee that a repeated request is executed only once.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>req-example-001</para>
        /// </summary>
        [NameInMap("X-Request-Id")]
        [Validation(Required=false)]
        public string XRequestId { get; set; }

    }

}
