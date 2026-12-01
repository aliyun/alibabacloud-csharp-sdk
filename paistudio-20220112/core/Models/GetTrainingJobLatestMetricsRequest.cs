// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.PaiStudio20220112.Models
{
    public class GetTrainingJobLatestMetricsRequest : TeaModel {
        /// <summary>
        /// <para>The names of the metrics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>loss</para>
        /// </summary>
        [NameInMap("Names")]
        [Validation(Required=false)]
        public string Names { get; set; }

    }

}
