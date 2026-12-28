// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CreateMissionResponseBody : TeaModel {
        /// <summary>
        /// <para>The name of the successfully created long-term task, which is consistent with the name in the request body.</para>
        /// 
        /// <b>Example:</b>
        /// <para>daily-check</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request, which can be used to locate the call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6F93A7B2-51C8-4D6E-9F12-4A76CC92E30B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
