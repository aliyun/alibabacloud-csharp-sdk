// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAnalysisParameter : TeaModel {
        /// <summary>
        /// <para>参数默认值（可选），最长 4096 个字符，须满足对应 type 的格式要求；省略时运行该分析必须显式传入该参数。</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("defaultValue")]
        [Validation(Required=false)]
        public string DefaultValue { get; set; }

        /// <summary>
        /// <para>参数名，在同一分析内唯一，匹配 [A-Za-z_][A-Za-z0-9_]{0,63}。</para>
        /// 
        /// <b>Example:</b>
        /// <para>min_count</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>参数数据类型，支持：STRING、INT、BIGINT、DOUBLE、BOOLEAN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>INT</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
