// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class OperationStateChangeReason : TeaModel {
        /// <summary>
        /// <para>The operation status code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>UserRequest: user request</description></item>
        /// <item><description>OutOfStock: out of stock for the requested ECS instance type</description></item>
        /// <item><description>NotAuthorized: not authorized</description></item>
        /// <item><description>QuotaExceeded: quota exceeded</description></item>
        /// <item><description>OperationDenied: operation denied</description></item>
        /// <item><description>AccountException: account exception</description></item>
        /// <item><description>NodeFailure: ECS node failure</description></item>
        /// <item><description>BootstrapFailure: bootstrap failure</description></item>
        /// <item><description>ValidationFail: business logic validation failure</description></item>
        /// <item><description>ServiceFailure: dependent service failure</description></item>
        /// <item><description>InternalError: internal error</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OutOfStock</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The operation status change message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The requested resource is sold out in the specified zone, try other types of resources or other regions and zones.</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

    }

}
