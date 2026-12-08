// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class GetGymResponseBody : TeaModel {
        /// <summary>
        /// <para>The gym details. The asset snapshot content is returned based on the value of the includeAssets parameter.</para>
        /// </summary>
        [NameInMap("gym")]
        [Validation(Required=false)]
        public Gym Gym { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9ACFB10A-1B2C-4D4E-8F6A-7B8C9D0E1F2A</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
