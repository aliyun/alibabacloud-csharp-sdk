// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261215.Models
{
    public class OpenServiceResponseBody : TeaModel {
        /// <summary>
        /// <para>业务 Access Key ID。调用本版本 OpenAPI 无需使用。仅在满足自助开通凭据交付条件时返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>QWBRVhBTVBMRS1OT1QtQS1L****</para>
        /// </summary>
        [NameInMap("accessKey")]
        [Validation(Required=false)]
        public string AccessKey { get; set; }

        /// <summary>
        /// <para>网关拒绝或处理失败时返回。成功响应没有此对象；平台在抵达业务网关前产生的错误遵循 OpenAPI 公共错误结构。</para>
        /// </summary>
        [NameInMap("error")]
        [Validation(Required=false)]
        public OpenServiceResponseBodyError Error { get; set; }
        public class OpenServiceResponseBodyError : TeaModel {
            /// <summary>
            /// <para>错误码列表见接口说明。请求校验、鉴权、授权、配额及开通处理错误都使用此位置。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>INVALID_REQUEST</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>对应错误的可读说明，不应依赖固定文案判断。开通处理错误可能返回 service activation failed。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>invalid request</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>服务生成的请求关联号，用于排查本次调用。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>open-service-001</para>
            /// </summary>
            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

        }

        /// <summary>
        /// <para>OPENING 或 ACTIVE 时返回的订单号；其他状态省略，无默认值。</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000000000000001</para>
        /// </summary>
        [NameInMap("orderId")]
        [Validation(Required=false)]
        public string OrderId { get; set; }

        /// <summary>
        /// <para>业务接入密钥。请安全保存，切勿发给他人或写入日志。仅在满足自助开通凭据交付条件时返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>RVhBTVBMRS1TRUNSRVQtRE8tTk9ULVVTRS0wMDA****</para>
        /// </summary>
        [NameInMap("secretKey")]
        [Validation(Required=false)]
        public string SecretKey { get; set; }

        /// <summary>
        /// <para>ACTIVE 时返回的 SP 实例 ID；其他状态省略，无默认值。</para>
        /// 
        /// <b>Example:</b>
        /// <para>sp-example-001</para>
        /// </summary>
        [NameInMap("spInstanceId")]
        [Validation(Required=false)]
        public string SpInstanceId { get; set; }

        /// <summary>
        /// <para>调用成功时返回。OPENING 表示已受理，ALREADY_OPENED 表示已开通。请参见正文的状态说明。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OPENING</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
