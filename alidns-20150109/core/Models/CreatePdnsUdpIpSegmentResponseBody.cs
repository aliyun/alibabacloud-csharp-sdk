// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class CreatePdnsUdpIpSegmentResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>536E9CAD-DB30-4647-AC87-AA5CC38C5382</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The validation result code returned when the IP address range is created. This parameter is empty if the validation succeeds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PdnsUdpIpSegment.Ip.Overlapped</para>
        /// </summary>
        [NameInMap("ValidMessage")]
        [Validation(Required=false)]
        public string ValidMessage { get; set; }

    }

}
