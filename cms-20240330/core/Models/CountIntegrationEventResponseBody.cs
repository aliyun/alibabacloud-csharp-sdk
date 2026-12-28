// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class CountIntegrationEventResponseBody : TeaModel {
        /// <summary>
        /// <para>The number of access event records for the specified integration access policy over the last 24 hours. The value is <c>0</c> if no matching records are found or if the event count query fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public int? Data { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>12AB34CD-56EF-4789-9ABC-0123456789AB</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
