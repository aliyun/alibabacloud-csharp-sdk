// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ObserveGroupGoldenMetricInstanceSeries : TeaModel {
        /// <summary>
        /// <para>实体键。</para>
        /// </summary>
        [NameInMap("key")]
        [Validation(Required=false)]
        public string Key { get; set; }

        /// <summary>
        /// <para>实例指标样本。</para>
        /// </summary>
        [NameInMap("points")]
        [Validation(Required=false)]
        public List<ObserveGroupGoldenMetricInstancePoint> Points { get; set; }

        /// <summary>
        /// <para>资源地域。</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

    }

}
