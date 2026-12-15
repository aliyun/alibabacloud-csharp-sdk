// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class DownloadProtectedOriginalResponseBody : TeaModel {
        /// <summary>
        /// <para>请求成功时返回 SUCCESS，失败时返回对应的错误码。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>本次鉴权后解封的字节。原件响应不应被缓存。</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public DownloadProtectedOriginalResponseBodyData Data { get; set; }
        public class DownloadProtectedOriginalResponseBodyData : TeaModel {
            /// <summary>
            /// <para>本次读取的资产 ID。</para>
            /// 
            /// <b>Example:</b>
            /// <para>asset-001</para>
            /// </summary>
            [NameInMap("assetId")]
            [Validation(Required=false)]
            public string AssetId { get; set; }

            /// <summary>
            /// <para>原件原始字节的标准 Base64 编码。</para>
            /// 
            /// <b>Example:</b>
            /// <para>dGVzdA==</para>
            /// </summary>
            [NameInMap("contentBase64")]
            [Validation(Required=false)]
            public string ContentBase64 { get; set; }

            /// <summary>
            /// <para>供调用方保存时使用。</para>
            /// 
            /// <b>Example:</b>
            /// <para>guide.txt</para>
            /// </summary>
            [NameInMap("fileName")]
            [Validation(Required=false)]
            public string FileName { get; set; }

        }

        /// <summary>
        /// <para>本次请求返回的 HTTP 状态码。</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>请求的处理结果。请求失败时，可结合 code 查看原因。</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>本次请求的唯一标识。排查问题时，请提供此 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>A4B61D85-7B55-4CE2-A1AC-117D60F34026</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>请求成功时返回 true，失败时返回 false。</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
