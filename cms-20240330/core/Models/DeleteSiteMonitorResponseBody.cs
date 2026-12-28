// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DeleteSiteMonitorResponseBody : TeaModel {
        /// <summary>
        /// <para>The deletion result, which includes the number of site monitoring task records affected by the deletion operation.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public DeleteSiteMonitorResponseBodyData Data { get; set; }
        public class DeleteSiteMonitorResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The number of site monitoring task records affected by the deletion operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("count")]
            [Validation(Required=false)]
            public int? Count { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. You can use this ID to locate call logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C4E7D2F-B1A3-4D0B-8F52-94E7A10C6B3D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
