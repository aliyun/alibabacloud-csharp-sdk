// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class EnableAlertEventIntegrationPolicyResponseBody : TeaModel {
        /// <summary>
        /// <para>The returned integration ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11ebd9ef8b614829bcb492af2c941a3f</para>
        /// </summary>
        [NameInMap("alertEventIntegrationPolicyId")]
        [Validation(Required=false)]
        public string AlertEventIntegrationPolicyId { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>123-0F43-23423-AC43-34234</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
