// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CountAlertHistoriesByTimeResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of time series statistical data. Each element represents the data at a specific point in time.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<CountAlertHistoriesByTimeResponseBodyData> Data { get; set; }
        public class CountAlertHistoriesByTimeResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The value of the sub-grouping query field. If the value is null, it represents the total count at this point in time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CRITICAL</para>
            /// </summary>
            [NameInMap("subGroupFieldValue")]
            [Validation(Required=false)]
            public string SubGroupFieldValue { get; set; }

            /// <summary>
            /// <para>The timestamp corresponding to the statistical data point.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1739866071668</para>
            /// </summary>
            [NameInMap("ts")]
            [Validation(Required=false)]
            public long? Ts { get; set; }

            /// <summary>
            /// <para>The number of alert history records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("value")]
            [Validation(Required=false)]
            public long? Value { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8FDE2569-626B-5176-9844-28877A*****</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
