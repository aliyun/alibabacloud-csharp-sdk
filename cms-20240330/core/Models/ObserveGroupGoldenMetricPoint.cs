// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupGoldenMetricPoint : TeaModel {
        /// <summary>
        /// <para>有样本的成员数量。</para>
        /// </summary>
        [NameInMap("covered")]
        [Validation(Required=false)]
        public int? Covered { get; set; }

        /// <summary>
        /// <para>成员数量。</para>
        /// </summary>
        [NameInMap("members")]
        [Validation(Required=false)]
        public int? Members { get; set; }

        /// <summary>
        /// <para>样本的 Unix 毫秒时间戳。</para>
        /// </summary>
        [NameInMap("time")]
        [Validation(Required=false)]
        public long? Time { get; set; }

        /// <summary>
        /// <para>指标样本值。</para>
        /// </summary>
        [NameInMap("value")]
        [Validation(Required=false)]
        public double? Value { get; set; }

    }

}
