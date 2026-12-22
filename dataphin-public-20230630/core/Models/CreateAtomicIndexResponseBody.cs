// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class CreateAtomicIndexResponseBody : TeaModel {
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
        /// <para>本次保存的原子指标草稿标识。</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateAtomicIndexResponseBodyData Data { get; set; }
        public class CreateAtomicIndexResponseBodyData : TeaModel {
            /// <summary>
            /// <para>原子指标 ID。调用 SubmitAtomicIndex 时传给 AtomicIndexId。</para>
            /// 
            /// <b>Example:</b>
            /// <para>223528</para>
            /// </summary>
            [NameInMap("AtomicIndexId")]
            [Validation(Required=false)]
            public long? AtomicIndexId { get; set; }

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
        /// <para>请求结果说明。请求失败时请结合 Code 和 RequestId 定位问题。</para>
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
        /// <para>本次请求是否成功。false 时检查 Code 和 Message。true 时读取 Data。</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
