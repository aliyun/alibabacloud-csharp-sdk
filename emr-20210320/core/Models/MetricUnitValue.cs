// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class MetricUnitValue : TeaModel {
        /// <summary>
        /// <para>The metric name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>YarnRootAvailableMemoryUsage</para>
        /// </summary>
        [NameInMap("MetricName")]
        [Validation(Required=false)]
        public string MetricName { get; set; }

        /// <summary>
        /// <para>The metric unit.</para>
        /// 
        /// <b>Example:</b>
        /// <para>%</para>
        /// </summary>
        [NameInMap("MetricUnit")]
        [Validation(Required=false)]
        public string MetricUnit { get; set; }

    }

}
