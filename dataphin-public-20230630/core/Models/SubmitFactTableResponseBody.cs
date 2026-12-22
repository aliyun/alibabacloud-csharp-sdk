// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class SubmitFactTableResponseBody : TeaModel {
        /// <summary>
        /// <para>请求结果码。请求失败时结合 Message 排查参数、权限或业务校验错误。</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>受理结果。请保存 SubmissionId，调用 GetModelAsyncResult 查询最终状态。</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public SubmitFactTableResponseBodyData Data { get; set; }
        public class SubmitFactTableResponseBodyData : TeaModel {
            /// <summary>
            /// <para>本次操作的异步查询凭证。完整保留 S_ 或 T_ 前缀和后续字符，连同原 ProjectId、租户和操作用户传给 GetModelAsyncResult。</para>
            /// 
            /// <b>Example:</b>
            /// <para>S_7357552985314048</para>
            /// </summary>
            [NameInMap("SubmissionId")]
            [Validation(Required=false)]
            public string SubmissionId { get; set; }

        }

        /// <summary>
        /// <para>本次请求的 HTTP 状态码。业务是否成功以 Success 和具体操作结果为准。</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>请求结果说明。异步操作中各对象的失败原因另见 GetModelAsyncResult 返回的 Items[].ErrorMessage。</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>本次请求的追踪 ID。排查接口错误时提供此值，不可用作模型 ID 或异步查询凭证。</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>本次请求是否成功。false 时检查 Code 和 Message。异步操作受理成功后还须查询最终状态。</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
