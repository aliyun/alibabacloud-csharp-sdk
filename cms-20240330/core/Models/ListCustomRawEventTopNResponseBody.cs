// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListCustomRawEventTopNResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of the most recent raw events reported for the custom event integration, sorted by receive time in descending order.</para>
        /// </summary>
        [NameInMap("eventList")]
        [Validation(Required=false)]
        public List<string> EventList { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>cms_1234567890ab4cde8f0123456789abcd</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
