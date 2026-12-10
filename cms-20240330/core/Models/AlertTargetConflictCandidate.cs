// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictCandidate : TeaModel {
        /// <summary>
        /// <para>绑定当前结果版本和 ObjectKey 的不透明引用，不是长期业务 ID 或授权凭据。</para>
        /// </summary>
        [NameInMap("candidateRef")]
        [Validation(Required=false)]
        public string CandidateRef { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；按实际数据库时区和精度解释，不是 DTS 追平时间，可为空。</para>
        /// </summary>
        [NameInMap("gmtModified")]
        [Validation(Required=false)]
        public string GmtModified { get; set; }

        /// <summary>
        /// <para>新检测原样保存并返回本候选的原标识变体，不脱敏，不用于替代不透明 ObjectKey。</para>
        /// </summary>
        [NameInMap("identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>新检测原样保存并返回候选名称，不脱敏；按纯文本展示，不执行其中的 HTML。</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；本次检测最后完整观察该候选的时间。</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>例如 DIRECT_WEBHOOK、CONTACT_CALLBACK；区分独立对象与联系人派生产物。</para>
        /// </summary>
        [NameInMap("originKind")]
        [Validation(Required=false)]
        public string OriginKind { get; set; }

        /// <summary>
        /// <para>等价候选可以保留多个原点；新检测的原点业务标识与名称原样保存并返回，不脱敏，不返回物理行 ID。</para>
        /// </summary>
        [NameInMap("origins")]
        [Validation(Required=false)]
        public List<AlertTargetConflictOrigin> Origins { get; set; }

        /// <summary>
        /// <para>CMS、ARMS 或 OBS；是结果元数据，不是可选择检测范围的客户入参。</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
