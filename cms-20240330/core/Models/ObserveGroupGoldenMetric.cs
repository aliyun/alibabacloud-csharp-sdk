// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupGoldenMetric : TeaModel {
        /// <summary>
        /// <para>聚合方式。</para>
        /// </summary>
        [NameInMap("aggregation")]
        [Validation(Required=false)]
        public string Aggregation { get; set; }

        /// <summary>
        /// <para>指标唯一标识。</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public string Id { get; set; }

        /// <summary>
        /// <para>采样周期秒数。</para>
        /// </summary>
        [NameInMap("intervalSeconds")]
        [Validation(Required=false)]
        public long? IntervalSeconds { get; set; }

        /// <summary>
        /// <para>指标名。</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>指标英文名称。</para>
        /// </summary>
        [NameInMap("nameEn")]
        [Validation(Required=false)]
        public string NameEn { get; set; }

        /// <summary>
        /// <para>指标中文名称。</para>
        /// </summary>
        [NameInMap("nameZh")]
        [Validation(Required=false)]
        public string NameZh { get; set; }

        /// <summary>
        /// <para>指标可用性。</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>指标单位。</para>
        /// </summary>
        [NameInMap("unit")]
        [Validation(Required=false)]
        public string Unit { get; set; }

    }

}
