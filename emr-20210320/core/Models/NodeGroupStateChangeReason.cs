// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class NodeGroupStateChangeReason : TeaModel {
        /// <summary>
        /// <para>The status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>UserRequest: The change is triggered by a user request.</description></item>
        /// <item><description>OutOfStock: The requested ECS instance type is out of stock.</description></item>
        /// <item><description>NotAuthorized: You are not authorized.</description></item>
        /// <item><description>QuotaExceeded: The quota is exceeded.</description></item>
        /// <item><description>OperationDenied: The operation is denied.</description></item>
        /// <item><description>AccountException: An account exception occurred.</description></item>
        /// <item><description>NodeFailure: An ECS node failure occurred.</description></item>
        /// <item><description>BootstrapFailure: The bootstrap failed.</description></item>
        /// <item><description>ValidationFail: Business logic validation failed.</description></item>
        /// <item><description>ServiceFailure: A dependent service failed.</description></item>
        /// <item><description>InternalError: An internal error occurred.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>UserRequest</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The detailed description of the status change.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The instance type is required.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

    }

}
