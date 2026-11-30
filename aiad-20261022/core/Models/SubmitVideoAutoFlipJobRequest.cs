// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class SubmitVideoAutoFlipJobRequest : TeaModel {
        /// <summary>
        /// <para>幂等提交键；同一次逻辑请求重试保持不变，新请求换新值。具体必填性见本行。</para>
        /// 
        /// <b>Example:</b>
        /// <para>video-order-0001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>源视频媒资 ID。必须是当前调用身份可访问的、状态 Normal 的视频；文件大小大于 0 且不超过当前媒资大小上限（文档为 5 GiB）。不接受 URL。不能为空白或含控制字符。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12f4b480d91a71f1bf8af6e7e57a6002</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>输出视频高度（像素），必填正整数；无默认值。不限于竖屏或 9:16 比例。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>720</para>
        /// </summary>
        [NameInMap("OutputHeight")]
        [Validation(Required=false)]
        public int? OutputHeight { get; set; }

        /// <summary>
        /// <para>输出视频宽度（像素），必填正整数；无默认值。比例和实际处理能力由下游决定。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>640</para>
        /// </summary>
        [NameInMap("OutputWidth")]
        [Validation(Required=false)]
        public int? OutputWidth { get; set; }

        /// <summary>
        /// <para>可选 JSON 对象字符串，最大 8192 字符，保存并在任务查询中回传；不能传非空 NotifyAddress（不支持回调）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;BizOrderId&quot;:&quot;order-0001&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
