// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnqueueCustomEventResponseBody : TeaModel {
        /// <summary>
        /// <para>The IDs of the events reported in this request in normal mode. If multiple events are reported at a time, the IDs are separated by commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e3da2c139b02463a9d60b5545b1ca1f5</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public string Data { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>cms_c7a819b420c648bda8e1f5d02634c987</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
