// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DisableSiteMonitorResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of disabling the site monitoring task, including the number of task records updated by this operation.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public DisableSiteMonitorResponseBodyData Data { get; set; }
        public class DisableSiteMonitorResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of site monitoring task records updated by this disable operation.</para>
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
        /// <para>3B817A2E-6D54-4AC8-9D7B-2ACF5E71480C</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
