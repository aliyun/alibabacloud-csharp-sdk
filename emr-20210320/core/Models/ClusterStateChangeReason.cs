// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ClusterStateChangeReason : TeaModel {
        /// <summary>
        /// <para>The status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>UserRequest: User request.</description></item>
        /// <item><description>OutOfStock: The requested ECS instance type is out of stock.</description></item>
        /// <item><description>NotAuthorized: Unauthorized.</description></item>
        /// <item><description>QuotaExceeded: Quota exceeded.</description></item>
        /// <item><description>OperationDenied: Operation denied.</description></item>
        /// <item><description>AccountException: Account exception.</description></item>
        /// <item><description>NodeFailure: ECS node failure.</description></item>
        /// <item><description>BootstrapFailure: Bootstrap failure.</description></item>
        /// <item><description>ValidationFail: Business logic validation failure.</description></item>
        /// <item><description>ServiceFailure: Dependent service failure.</description></item>
        /// <item><description>InternalError: Internal error.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OutOfStock</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The status change message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The requested resource is sold out in the specified zone, try other types of resources or other regions and zones.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

    }

}
