// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ATS20261111.Models
{
    public class CreateSessionResponseBody : TeaModel {
        /// <summary>
        /// <para>本次操作返回的业务数据，字段含义见下级参数。</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateSessionResponseBodyData Data { get; set; }
        public class CreateSessionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>是否归档。</para>
            /// <para>This parameter is required.</para>
            /// </summary>
            [NameInMap("Archived")]
            [Validation(Required=false)]
            public bool? Archived { get; set; }

            /// <summary>
            /// <para>会话归档时间。仅在已归档且有时间记录时返回。</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-11T00:00:00Z</para>
            /// </summary>
            [NameInMap("ArchivedAt")]
            [Validation(Required=false)]
            public string ArchivedAt { get; set; }

            /// <summary>
            /// <para>创建时刻，示例使用 ISO 8601 格式。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-11T00:00:00Z</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>当前生命周期版本标签。归档或删除前原样回传，保留标签内的引号。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>&quot;lifecycle-1&quot;</para>
            /// </summary>
            [NameInMap("LifecycleETag")]
            [Validation(Required=false)]
            public string LifecycleETag { get; set; }

            /// <summary>
            /// <para>会话的新任务使用的模型档位。无法确定时省略。</para>
            /// 
            /// <b>Example:</b>
            /// <para>fast</para>
            /// </summary>
            [NameInMap("ModelTier")]
            [Validation(Required=false)]
            public string ModelTier { get; set; }

            /// <summary>
            /// <para>修订版本。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Revision")]
            [Validation(Required=false)]
            public long? Revision { get; set; }

            /// <summary>
            /// <para>会话 ID。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>b2a5b118-684c-513f-80c0-5265081790a8</para>
            /// </summary>
            [NameInMap("SessionId")]
            [Validation(Required=false)]
            public string SessionId { get; set; }

            /// <summary>
            /// <para>会话的新任务使用的思考选项。无法确定时省略。</para>
            /// 
            /// <b>Example:</b>
            /// <para>default</para>
            /// </summary>
            [NameInMap("ThinkingOption")]
            [Validation(Required=false)]
            public string ThinkingOption { get; set; }

            /// <summary>
            /// <para>标题。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>登录回归</para>
            /// </summary>
            [NameInMap("Title")]
            [Validation(Required=false)]
            public string Title { get; set; }

            /// <summary>
            /// <para>更新时刻，示例使用 ISO 8601 格式。</para>
            /// <para>This parameter is required.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-11-11T00:00:00Z</para>
            /// </summary>
            [NameInMap("UpdatedAt")]
            [Validation(Required=false)]
            public string UpdatedAt { get; set; }

        }

        /// <summary>
        /// <para>请求的唯一标识，可用于定位本次调用。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>072a44b4-39bf-52c5-8427-55e9e2636c18</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
