// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictPolicyPreview : TeaModel {
        /// <summary>
        /// <para>CREATE_OBS、UPDATE_OBS、KEEP_OBS、REQUIRES_REVIEW；未能确定动作时为 null。类型不可修改的已批准分支为 KEEP_OBS，并附 TYPE_IMMUTABLE_KEEP_OBS 警告。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>真实字符串数组，完整保留期望配置的等价候选引用，绑定当前版本同一对象；未能确定时允许 null，不字符串化、不以实际保留引用替代。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("desiredCandidateRefs")]
        [Validation(Required=false)]
        public List<string> DesiredCandidateRefs { get; set; }

        /// <summary>
        /// <para>可确定的期望配置来源 CMS、ARMS、OBS；用于与内容等价不写、类型约束保留 OBS 的实际结果区分，未确定时为 null。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("desiredSource")]
        [Validation(Required=false)]
        public string DesiredSource { get; set; }

        /// <summary>
        /// <para>使用回退时为 KEEP_LATEST；未回退为 null，不补默认值掩盖未决。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("fallbackPolicy")]
        [Validation(Required=false)]
        public string FallbackPolicy { get; set; }

        /// <summary>
        /// <para>布尔值，仅完整输入确认首选来源缺失才为 true；首选存在但矛盾、解析失败或不可写不能当作缺失回退。</para>
        /// </summary>
        [NameInMap("fallbackUsed")]
        [Validation(Required=false)]
        public bool? FallbackUsed { get; set; }

        /// <summary>
        /// <para>当前结果中的不透明目标身份键，与原 List/Get 的对象关联；不是裸标识、物理行 ID 或授权凭据。</para>
        /// </summary>
        [NameInMap("objectKey")]
        [Validation(Required=false)]
        public string ObjectKey { get; set; }

        /// <summary>
        /// <para>CONTACT、CONTACT_GROUP、ALERT_ROBOT、WEBHOOK；不包含排班，同标识不同类型或 custom 为独立身份。</para>
        /// </summary>
        [NameInMap("objectType")]
        [Validation(Required=false)]
        public string ObjectType { get; set; }

        /// <summary>
        /// <para>ISO 8601 格式，包含时区；本身份最后完整评估时间，切换策略不更新该时间。</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>首选策略对应 CMS、ARMS 或 OBS；KEEP_LATEST 无单一首选或无法确定时为 null，不把 CMS 源枚举改为 CMS1.0。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("preferredSource")]
        [Validation(Required=false)]
        public string PreferredSource { get; set; }

        /// <summary>
        /// <para>安全警告码，例如 CONFIG_QUALITY、TYPE_IMMUTABLE_KEEP_OBS；无警告为 null。策略可确定保留不代表质量已解决。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("qualityWarning")]
        [Validation(Required=false)]
        public string QualityWarning { get; set; }

        /// <summary>
        /// <para>后端保存的安全决策码，例如 PREFERRED_SOURCE_PRESENT、PREFERRED_SOURCE_ABSENT、CONTENT_EQUAL、DIRECT_ROBOT_PREFERRED、SAME_SOURCE_DIFFERENCE、SAME_SOURCE_TIME_AMBIGUOUS、RESULT_REDETECTION_REQUIRED。不在页面复制策略算法。</para>
        /// </summary>
        [NameInMap("reason")]
        [Validation(Required=false)]
        public string Reason { get; set; }

        /// <summary>
        /// <para>真实字符串数组，保留所有等价原点，引用必须属于当前结果同一对象候选集。无法确定时允许 null；空数组不表示删除成功，不转为 JSON 字符串。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("retainedCandidateRefs")]
        [Validation(Required=false)]
        public List<string> RetainedCandidateRefs { get; set; }

        /// <summary>
        /// <para>CMS、ARMS、OBS；KEEP_OBS 指向实际保持不写的 OBS。表示配置来源而非物理权威表，无法确定时为 null。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("retainedSource")]
        [Validation(Required=false)]
        public string RetainedSource { get; set; }

        /// <summary>
        /// <para>AVAILABLE：该条决策可准确表达；UNAVAILABLE：依据缺失或候选未决，不任选第一条；NOT_ENABLED：能力未启用。AVAILABLE 不代表整户迁移或 VERIFY 通过。</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

    }

}
