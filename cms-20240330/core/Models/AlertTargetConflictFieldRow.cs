// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class AlertTargetConflictFieldRow : TeaModel {
        /// <summary>
        /// <para>按检测时的真实内容比较；旧结果即使两侧遮罩值相同，本字段仍可能为 true。</para>
        /// </summary>
        [NameInMap("different")]
        [Validation(Required=false)]
        public bool? Different { get; set; }

        /// <summary>
        /// <para>用于定位保存字段行的不透明引用；与 pathSegments 中的字段路径原文分开，不是业务值。</para>
        /// </summary>
        [NameInMap("fieldRef")]
        [Validation(Required=false)]
        public string FieldRef { get; set; }

        /// <summary>
        /// <para>检测时保存的字段标签；新检测不脱敏，供纯文本渲染。</para>
        /// </summary>
        [NameInMap("label")]
        [Validation(Required=false)]
        public string Label { get; set; }

        /// <summary>
        /// <para>保存的左侧候选字段存在性、显示值和历史兼容遮罩标志；新检测保留原值及类型，masked 固定为 false。</para>
        /// </summary>
        [NameInMap("left")]
        [Validation(Required=false)]
        public AlertTargetConflictFieldValue Left { get; set; }

        /// <summary>
        /// <para>检测时保存的字段路径段，包含静态字段名与动态键原文；新检测不脱敏，不替换为安全别名。</para>
        /// </summary>
        [NameInMap("pathSegments")]
        [Validation(Required=false)]
        public List<string> PathSegments { get; set; }

        /// <summary>
        /// <para>保存的右侧候选字段存在性、显示值和历史兼容遮罩标志；新检测保留原值及类型，masked 固定为 false。</para>
        /// </summary>
        [NameInMap("right")]
        [Validation(Required=false)]
        public AlertTargetConflictFieldValue Right { get; set; }

    }

}
