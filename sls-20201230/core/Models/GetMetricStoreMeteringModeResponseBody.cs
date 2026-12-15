// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class GetMetricStoreMeteringModeResponseBody : TeaModel {
        /// <summary>
        /// <para>The current billing method of the Metricstore. A value of ChargeByFunction indicates the <a href="https://help.aliyun.com/document_detail/48220.html">pay-by-feature</a> billing method. A value of ChargeByDataIngest indicates the <a href="https://help.aliyun.com/document_detail/2365756.html">pay-by-ingested-data</a> billing method.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ChargeByFunction</para>
        /// </summary>
        [NameInMap("meteringMode")]
        [Validation(Required=false)]
        public string MeteringMode { get; set; }

    }

}
