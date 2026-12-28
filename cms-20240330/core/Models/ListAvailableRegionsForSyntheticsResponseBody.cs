// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAvailableRegionsForSyntheticsResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of regions supported by synthetic monitoring. If <c>relatedService</c> is specified, the regions supported by both synthetic monitoring and all specified services are returned. The list may be empty.</para>
        /// </summary>
        [NameInMap("regions")]
        [Validation(Required=false)]
        public List<string> Regions { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>72D1A6B4-9F73-4DE8-8B5C-F4C12A0E998D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
