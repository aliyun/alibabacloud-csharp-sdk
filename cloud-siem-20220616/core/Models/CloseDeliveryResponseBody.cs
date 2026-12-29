// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20220616.Models
{
    public class CloseDeliveryResponseBody : TeaModel {
        /// <summary>
        /// <para>The result of disabling the service in Threat Analysis. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: The delivery is disabled.</description></item>
        /// <item><description>false: The delivery fails to be disabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public bool? Data { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F375A043-4F5B-55F2-A564-CC47FFC6****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
