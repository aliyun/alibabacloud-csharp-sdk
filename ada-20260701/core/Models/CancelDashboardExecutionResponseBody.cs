// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class CancelDashboardExecutionResponseBody : TeaModel {
        /// <summary>
        /// <para>The unique identity of the request. You can use this ID for Tracing Analysis and troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0A1B2C3D-4E5F-6789-ABCD-EF0123456789</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The acceptance status of the cancellation request. Valid values: <c>CANCELLED</c> (the job is still in the queue and has been directly marked as canceled locally), <c>CANCELLING</c> (the cancellation request has been accepted but termination is not yet confirmed, which includes cases where the cancellation command has been sent to the upstream data source, the job is in the result writing phase, or the queue status is undergoing concurrent transitions), and <c>ALREADY_FINISHED</c> (the job has already finished).</para>
        /// 
        /// <b>Example:</b>
        /// <para>CANCELLING</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
