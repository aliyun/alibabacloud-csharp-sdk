// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Kvcachestore20260617.Models
{
    public class GetObservabilityConfigResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>kvcs-insight-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("ObservabilityTag")]
        [Validation(Required=false)]
        public string ObservabilityTag { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>request-id-xxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>Active</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
