// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CountAlertHistoriesByFieldsResponseBody : TeaModel {
        /// <summary>
        /// <para>The aggregation data. The key is the name of the field used for grouping.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;workspace&quot;:{&quot;test2&quot;:15}}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public Dictionary<string, Dictionary<string, object>> Data { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>350779DC-980D-58FD-BECB-D2275D2487CA</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of alert history records that meet the query conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6370</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
