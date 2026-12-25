// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnableSiteMonitorResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of the start operation, including the number of site monitoring tasks updated in this operation.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public EnableSiteMonitorResponseBodyData Data { get; set; }
        public class EnableSiteMonitorResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of site monitoring tasks updated to the running state in this start operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>E429BD61-28F9-4BC7-9DCF-8E1970FEE2C4</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
