// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dm20151123.Models
{
    public class CheckDomainResponseBody : TeaModel {
        /// <summary>
        /// <para>The domain name status. Indicates whether the verification is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Unavailable. The verification failed.</description></item>
        /// <item><description><b>Other than 1</b>: Available. The verification succeeded. For historical reasons, the actual returned value may be 0, 2, 3, or 4. Any value other than 1 indicates that the verification succeeded.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("DomainStatus")]
        [Validation(Required=false)]
        public int? DomainStatus { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F0B82E83-A1D9-4FE6-97D2-F4B231F80B02</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
