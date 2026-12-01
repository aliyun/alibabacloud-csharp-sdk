// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BMed20261201.Models
{
    public class OpenServiceHeaders : TeaModel {
        [NameInMap("commonHeaders")]
        [Validation(Required=false)]
        public Dictionary<string, string> CommonHeaders { get; set; }

        /// <summary>
        /// <para>使用已有业务凭据时，填写接入时领取的业务 Access Key ID，并同时填写 X-GW-Timestamp、X-GW-Nonce 和 X-GW-Signature。使用阿里云主账号身份自助开通时，省略这四个业务签名头。阿里云 OpenAPI 调用凭据按 SDK 的要求单独配置。</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-ak-87019a070b49c9fc</para>
        /// </summary>
        [NameInMap("X-GW-Access")]
        [Validation(Required=false)]
        public string XGWAccess { get; set; }

        /// <summary>
        /// <para>使用已有业务凭据时，每次发送都重新生成随机串，例如 UUID。重试时也要重新生成 nonce、时间戳和签名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>b46a9f08-fe98-4dd3-8885-405c4d032eff</para>
        /// </summary>
        [NameInMap("X-GW-Nonce")]
        [Validation(Required=false)]
        public string XGWNonce { get; set; }

        /// <summary>
        /// <para>使用已有业务凭据时，以业务签名密钥（SK）计算六段内容的 HMAC-SHA256。依次为 HTTP 方法（大写）、请求路径、规范化查询串、实际发送正文的 SHA-256 小写十六进制、X-GW-Timestamp、X-GW-Nonce。以换行连接，末尾不加换行；无查询参数时第三段保留为空。查询串按 &amp; 拆分并去除空项，按原始参数项字典序排序后以 &amp; 拼接，不解码。签名传 64 个小写十六进制字符。正文用 UTF-8 序列化一次，用同一份字节签名和发送，SK 仅用于本地计算。</para>
        /// 
        /// <b>Example:</b>
        /// <para>fe3241f17796f523d9df27138f9a22abaead6cc9d1b82bae4b45eedc0e1858d7</para>
        /// </summary>
        [NameInMap("X-GW-Signature")]
        [Validation(Required=false)]
        public string XGWSignature { get; set; }

        /// <summary>
        /// <para>使用已有业务凭据时，填写发送请求时的 Unix 毫秒时间戳，使用十进制字符串。签名和请求头使用同一个值。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1794996000000</para>
        /// </summary>
        [NameInMap("X-GW-Timestamp")]
        [Validation(Required=false)]
        public string XGWTimestamp { get; set; }

        /// <summary>
        /// <para>每次业务调用生成一个新的请求 ID，用于关联请求和响应。允许 1 至 128 个字母、数字或 . _ : - 字符。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>med-req-001</para>
        /// </summary>
        [NameInMap("X-Request-Id")]
        [Validation(Required=false)]
        public string XRequestId { get; set; }

    }

}
