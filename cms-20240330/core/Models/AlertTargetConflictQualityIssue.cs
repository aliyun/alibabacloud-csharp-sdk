// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictQualityIssue : TeaModel {
        /// <summary>
        /// <para>发生配置质量问题的安全候选引用。</para>
        /// </summary>
        [NameInMap("candidateRef")]
        [Validation(Required=false)]
        public string CandidateRef { get; set; }

        /// <summary>
        /// <para>关联字段的安全不透明引用，可为空。</para>
        /// </summary>
        [NameInMap("fieldRef")]
        [Validation(Required=false)]
        public string FieldRef { get; set; }

        /// <summary>
        /// <para>新检测原样保存并返回业务标识，不脱敏。</para>
        /// </summary>
        [NameInMap("identifier")]
        [Validation(Required=false)]
        public string Identifier { get; set; }

        /// <summary>
        /// <para>安全配置质量规则码，不包含原始配置或解析异常。</para>
        /// </summary>
        [NameInMap("issueCode")]
        [Validation(Required=false)]
        public string IssueCode { get; set; }

        /// <summary>
        /// <para>绑定当前版本的不透明质量提示键。</para>
        /// </summary>
        [NameInMap("issueKey")]
        [Validation(Required=false)]
        public string IssueKey { get; set; }

        /// <summary>
        /// <para>安全通用说明，不包含 URL、动态敏感键、凭证或原始配置。</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>新检测原样保存并返回对象名称，不脱敏；按纯文本展示。</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>关联目标身份的不透明键，不证明本对象同时有内容冲突。</para>
        /// </summary>
        [NameInMap("objectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>CONTACT、CONTACT_GROUP、ALERT_ROBOT 或 WEBHOOK。</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；生成本提示的完整观察时间。</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>区分独立对象和联系人派生产物的安全原点类型。</para>
        /// </summary>
        [NameInMap("originKind")]
        [Validation(Required=false)]
        public string OriginKind { get; set; }

        /// <summary>
        /// <para>本轮读取的 CMS/ARMS 来源或其派生产物；不驱动 OBS-only 质量扫描。</para>
        /// </summary>
        [NameInMap("source")]
        [Validation(Required=false)]
        public string Source { get; set; }

    }

}
