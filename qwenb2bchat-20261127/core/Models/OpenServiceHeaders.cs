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
        /// <para>旧版租户签名使用的接入 AK。预发自助开通和探测时省略。</para>
        /// 
        /// <b>Example:</b>
        /// <para>your-gateway-access-key</para>
        /// </summary>
        [NameInMap("X-GW-Access")]
        [Validation(Required=false)]
        public string XGWAccess { get; set; }

        /// <summary>
        /// <para>旧版租户签名使用的请求随机串，每次请求重新生成。预发自助开通和探测时省略。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cbe5a839-2a4e-4992-a621-10f1ba894cd8</para>
        /// </summary>
        [NameInMap("X-GW-Nonce")]
        [Validation(Required=false)]
        public string XGWNonce { get; set; }

        /// <summary>
        /// <para>旧版租户签名使用的 HMAC-SHA256 签名，64 位小写十六进制。预发自助开通和探测时省略。</para>
        /// 
        /// <b>Example:</b>
        /// <para>&lt;64位小写十六进制签名&gt;</para>
        /// </summary>
        [NameInMap("X-GW-Signature")]
        [Validation(Required=false)]
        public string XGWSignature { get; set; }

        /// <summary>
        /// <para>旧版租户签名使用的 Unix 毫秒时间戳。预发自助开通和探测时省略。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1800000000000</para>
        /// </summary>
        [NameInMap("X-GW-Timestamp")]
        [Validation(Required=false)]
        public string XGWTimestamp { get; set; }

        /// <summary>
        /// <para>必填的客户请求关联号，恰好一个，匹配 [A-Za-z0-9._:-]{1,128}；不能使用 gw-ingress- 保留前缀。仅用于关联本次调用，不是订单号或幂等令牌。</para>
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
