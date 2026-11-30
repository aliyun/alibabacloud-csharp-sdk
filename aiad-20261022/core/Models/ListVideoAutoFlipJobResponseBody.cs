// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class ListVideoAutoFlipJobResponseBody : TeaModel {
        /// <summary>
        /// <para>当前页任务，按创建时间倒序；无数据返回空数组。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Jobs")]
        [Validation(Required=false)]
        public List<ListVideoAutoFlipJobResponseBodyJobs> Jobs { get; set; }
        public class ListVideoAutoFlipJobResponseBodyJobs : TeaModel {
            /// <summary>
            /// <para>当前任务步骤。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("CurrentStep")]
            [Validation(Required=false)]
            public string CurrentStep { get; set; }

            /// <summary>
            /// <para>仅 FAILED 时有值，可向用户展示，语言由本次查询的 YikeLang 决定。</para>
            /// </summary>
            [NameInMap("DisplayErrorMessage")]
            [Validation(Required=false)]
            public string DisplayErrorMessage { get; set; }

            /// <summary>
            /// <para>仅 FAILED 时有值，为任务错误码；不是请求级错误映射的根 ErrorCode。</para>
            /// </summary>
            [NameInMap("ErrorCode")]
            [Validation(Required=false)]
            public string ErrorCode { get; set; }

            /// <summary>
            /// <para>仅 FAILED 时有值，任务失败的英文公共描述。</para>
            /// </summary>
            [NameInMap("ErrorMessage")]
            [Validation(Required=false)]
            public string ErrorMessage { get; set; }

            /// <summary>
            /// <para>创建时间，ISO-8601 UTC 字符串。</para>
            /// <para>This parameter is required.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-10T09:45:35.068+00:00</para>
            /// </summary>
            [NameInMap("GmtCreateTime")]
            [Validation(Required=false)]
            public string GmtCreateTime { get; set; }

            /// <summary>
            /// <para>最近修改时间，ISO-8601 UTC 字符串。</para>
            /// <para>This parameter is required.</para>
            /// <para>Use the UTC time format: yyyy-MM-ddTHH:mmZ</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-10T09:47:50.819+00:00</para>
            /// </summary>
            [NameInMap("GmtModifiedTime")]
            [Validation(Required=false)]
            public string GmtModifiedTime { get; set; }

            /// <summary>
            /// <para>任务业务 ID，由提交接口返回。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>vaf_4e1aa349c07c417fa307a8d0792ea6ee</para>
            /// </summary>
            [NameInMap("JobId")]
            [Validation(Required=false)]
            public string JobId { get; set; }

            /// <summary>
            /// <para>提交任务时的源视频媒资 ID。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("MediaId")]
            [Validation(Required=false)]
            public string MediaId { get; set; }

            /// <summary>
            /// <para>输出视频高度（像素），必填正整数；无默认值。不限于竖屏或 9:16 比例。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("OutputHeight")]
            [Validation(Required=false)]
            public int? OutputHeight { get; set; }

            /// <summary>
            /// <para>输出视频宽度（像素），必填正整数；无默认值。比例和实际处理能力由下游决定。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("OutputWidth")]
            [Validation(Required=false)]
            public int? OutputWidth { get; set; }

            /// <summary>
            /// <para>仅 Status=FINISHED 时有值，其余为 null。</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public ListVideoAutoFlipJobResponseBodyJobsResult Result { get; set; }
            public class ListVideoAutoFlipJobResponseBodyJobsResult : TeaModel {
                /// <summary>
                /// <para>产物视频的新媒资 ID；作为产物持久标识保存。</para>
                /// <para>This parameter is required.</para>
                /// </summary>
                [NameInMap("MediaId")]
                [Validation(Required=false)]
                public string MediaId { get; set; }

                /// <summary>
                /// <para>产物播放/下载签名 URL，每次查询从媒资服务获取。不要持久化；媒资不可用或地址查询失败时为 null，可稍后重查或通过 MediaId 查询。</para>
                /// </summary>
                [NameInMap("MediaUrl")]
                [Validation(Required=false)]
                public string MediaUrl { get; set; }

            }

            /// <summary>
            /// <para>仅 FAILED 时有值，true 表示临时性错误；需要重做时换新的 ClientToken 提交，同 token 不复活任务。</para>
            /// </summary>
            [NameInMap("Retryable")]
            [Validation(Required=false)]
            public bool? Retryable { get; set; }

            /// <summary>
            /// <para>业务任务状态。FINISHED 为成功，FAILED 为失败；查询成功不代表任务已成功。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>提交时保存的自定义 JSON 字符串，未传为 null。</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

        /// <summary>
        /// <para>本次查询页码。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>本次查询每页数量。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>本次请求 ID，由平台生成并由后端回填。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>成功响应固定为 true</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>匹配条件的任务总数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public long? Total { get; set; }

    }

}
