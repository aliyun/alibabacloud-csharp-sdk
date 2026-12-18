// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class DeleteHttpApiRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure idempotence. If you use the same client token and request parameters to repeatedly call this operation on the same HTTP API, the system returns the result of the first successful call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>delete-http-api-client-token-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a dry run. If you set this parameter to true, the system performs all synchronous checks that are identical to those in an actual deletion, including deletion admission checks such as preventing the deletion of published APIs. However, the system does not delete the API, clean up any associated configurations, or produce side effects. If this parameter is left empty or set to false, the behavior is the same as that of the existing version.</para>
        /// </summary>
        [NameInMap("dryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

    }

}
