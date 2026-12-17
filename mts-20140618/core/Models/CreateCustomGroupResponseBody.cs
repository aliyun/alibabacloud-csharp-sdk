// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class CreateCustomGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the custom library. Save this ID for use in subsequent API calls.</para>
        /// 
        /// <b>Example:</b>
        /// <para>129****</para>
        /// </summary>
        [NameInMap("CustomGroupId")]
        [Validation(Required=false)]
        public string CustomGroupId { get; set; }

        /// <summary>
        /// <para>The unique request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>580e8ce3-3b80-44c5-9f3f-36ac3cc5bdd5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
