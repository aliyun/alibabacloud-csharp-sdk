// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DisableSiteMonitorResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public DisableSiteMonitorResponseBodyData Data { get; set; }
        public class DisableSiteMonitorResponseBodyData : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>3B817A2E-6D54-4AC8-9D7B-2ACF5E71480C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
