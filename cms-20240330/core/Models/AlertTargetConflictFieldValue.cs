// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictFieldValue : TeaModel {
        /// <summary>
        /// <para>该值所属候选的 CandidateRef。</para>
        /// </summary>
        [NameInMap("candidateRef")]
        [Validation(Required=false)]
        public string CandidateRef { get; set; }

        /// <summary>
        /// <para>兼容原值字段，按检测时类型返回；POP 出参映射可能省略 null 键。新检测优先使用 displayValueJson 恢复精确原值，不能从省略键推定 null 或空集合。旧结果可能仍为已脱敏值，需重新检测。</para>
        /// 
        /// <b>if can be null:</b>
        /// <c>true</c>
        /// </summary>
        [NameInMap("displayValue")]
        [Validation(Required=false)]
        public object DisplayValue { get; set; }

        /// <summary>
        /// <para>可选的原值承载字段，仅 present=true、masked=false 且原路径可精确回查的新检测值提供。内容是一个完整 JSON 值的序列化字符串：null 为字符串 null，空串为两个引号，数组和对象保持结构，数字保持精度。解码后是候选原值，不是显示文案；不得用普通浮点解析损坏高精度数值。旧结果、不可回查的子路径和派生比较视图不提供，必要时使用已保存完整根字段；字段缺失不能补空值。此字段不改变 different、字段存在性或策略结论。</para>
        /// </summary>
        [NameInMap("displayValueJson")]
        [Validation(Required=false)]
        public string DisplayValueJson { get; set; }

        /// <summary>
        /// <para>历史兼容字段；新代码生成的检测结果不脱敏，固定为 false。旧结果可能为 true，需新代码部署后重新检测才能生成未脱敏结果；true 不表示字段缺失。</para>
        /// </summary>
        [NameInMap("masked")]
        [Validation(Required=false)]
        public bool? Masked { get; set; }

        /// <summary>
        /// <para>false 表示字段不存在；true 表示字段存在，包括值为 null；遮罩状态由 masked 表示。</para>
        /// </summary>
        [NameInMap("present")]
        [Validation(Required=false)]
        public bool? Present { get; set; }

    }

}
