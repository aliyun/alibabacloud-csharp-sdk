// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAnalysisOutput : TeaModel {
        /// <summary>
        /// <para>单次运行允许输出的最大行数，须为正整数，范围 1 至 2147483646。</para>
        /// 
        /// <b>Example:</b>
        /// <para>10000</para>
        /// </summary>
        [NameInMap("maxRows")]
        [Validation(Required=false)]
        public long? MaxRows { get; set; }

        /// <summary>
        /// <para>逻辑输出表名，匹配 [a-z][a-z0-9_]{0,127}；运行时附加 runId 后缀直接写入空间创建者配置的目标 Paimon 库。</para>
        /// 
        /// <b>Example:</b>
        /// <para>overlap_summary</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>该分析版本提交时冻结的目标输出库信息（来自空间创建者的 outputDestination 配置），提交分析请求时无需填写。</para>
        /// </summary>
        [NameInMap("outputDestination")]
        [Validation(Required=false)]
        public CleanRoomOutputDestination OutputDestination { get; set; }

    }

}
