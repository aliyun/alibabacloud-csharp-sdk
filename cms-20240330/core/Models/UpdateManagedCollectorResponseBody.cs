// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateManagedCollectorResponseBody : TeaModel {
        /// <summary>
        /// <para>托管 Collector 实例标识。创建接口返回该值；查询、修改和删除时使用同一实例标识。</para>
        /// 
        /// <b>Example:</b>
        /// <para>mc-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("collectorId")]
        [Validation(Required=false)]
        public string CollectorId { get; set; }

        /// <summary>
        /// <para>本次请求的唯一标识，用于定位服务端请求和排查问题。</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>实例修订号，表示管控已受理的实例变更修订。修改时将查询得到的当前值传入 expectedVersion。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public long? Revision { get; set; }

        /// <summary>
        /// <para>实例状态：Creating（创建中）、Running（运行中）、Updating（更新中）、Failed（失败）、Deleting（删除中）、Deleted（已删除）。操作受理后的状态不代表异步部署或清理已经完成。</para>
        /// 
        /// <b>Example:</b>
        /// <para>Updating</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>管控预检结果；仅 dryRun 请求返回，不启动 Collector。</para>
        /// </summary>
        [NameInMap("validation")]
        [Validation(Required=false)]
        public UpdateManagedCollectorResponseBodyValidation Validation { get; set; }
        public class UpdateManagedCollectorResponseBodyValidation : TeaModel {
            /// <summary>
            /// <para>本次变更是否涉及私网接收协议的监听调整。true 表示需要调整，false 表示不需要。</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("listenersChange")]
            [Validation(Required=false)]
            public bool? ListenersChange { get; set; }

            /// <summary>
            /// <para>本次变更是否涉及工作负载替换。true 表示需要替换，false 表示不需要。</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("podReplacement")]
            [Validation(Required=false)]
            public bool? PodReplacement { get; set; }

            /// <summary>
            /// <para>本次管控预检是否通过。true 表示通过；预检不启动 Collector，也不替代目标开源版本运行后的配置兼容性验证。</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("valid")]
            [Validation(Required=false)]
            public bool? Valid { get; set; }

        }

    }

}
