// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssAgent20260622.Models
{
    public class GetCreditsUsageResponseBody : TeaModel {
        /// <summary>
        /// <para>The monthly cumulative credits usage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13721.15</para>
        /// </summary>
        [NameInMap("credits")]
        [Validation(Required=false)]
        public double? Credits { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>UUID</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
