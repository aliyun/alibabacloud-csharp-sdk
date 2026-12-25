// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateSiteMonitorResponseBody : TeaModel {
        /// <summary>
        /// <para>The update result of the site monitoring task.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateSiteMonitorResponseBodyData Data { get; set; }
        public class UpdateSiteMonitorResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of site monitoring tasks successfully updated by this request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

        }

        /// <summary>
        /// <para>The ID of this update request, which can be used to locate request logs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2E24A6C0-1038-49B6-97D2-1234567890AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
