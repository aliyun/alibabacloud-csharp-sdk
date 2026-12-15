// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateMetricStoreMeteringModeRequest : TeaModel {
        /// <summary>
        /// <para>The billing method to switch to. ChargeByFunction indicates <a href="https://help.aliyun.com/document_detail/48220.html">pay-by-feature</a>, and ChargeByDataIngest indicates <a href="https://help.aliyun.com/document_detail/2365756.html">pay-by-ingested-data</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ChargeByFunction</para>
        /// </summary>
        [NameInMap("meteringMode")]
        [Validation(Required=false)]
        public string MeteringMode { get; set; }

    }

}
