// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictScope : TeaModel {
        /// <summary>
        /// <para>固定为 CONTACT、CONTACT_GROUP、ALERT_ROBOT、WEBHOOK，字符串数组，不含排班。</para>
        /// </summary>
        [NameInMap("objectTypes")]
        [Validation(Required=false)]
        public List<string> ObjectTypes { get; set; }

        /// <summary>
        /// <para>布尔值，本期不承诺整户单瞬间快照，读取起止时间仍单独提供。</para>
        /// </summary>
        [NameInMap("snapshotConsistentAcrossDetection")]
        [Validation(Required=false)]
        public bool? SnapshotConsistentAcrossDetection { get; set; }

        /// <summary>
        /// <para>固定为 CMS、ARMS，类型为字符串数组。</para>
        /// </summary>
        [NameInMap("sourceSystems")]
        [Validation(Required=false)]
        public List<string> SourceSystems { get; set; }

        /// <summary>
        /// <para>固定为 OBS，表示 CMS 2.0 对照对象。</para>
        /// </summary>
        [NameInMap("targetSystem")]
        [Validation(Required=false)]
        public string TargetSystem { get; set; }

        /// <summary>
        /// <para>布尔值，本期固定账号完整范围，不按工作空间过滤。</para>
        /// </summary>
        [NameInMap("workspaceFiltered")]
        [Validation(Required=false)]
        public bool? WorkspaceFiltered { get; set; }

    }

}
