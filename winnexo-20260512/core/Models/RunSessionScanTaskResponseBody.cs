// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class RunSessionScanTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A backend error code, such as ERR.* or InvalidParameter.*, indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The task definition ID, which is returned by the create or list task operation. The value must be a positive integer in string format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1024</para>
        /// </summary>
        [NameInMap("definitionId")]
        [Validation(Required=false)]
        public string DefinitionId { get; set; }

        /// <summary>
        /// <para>The scheduling and delivery status. The status changes asynchronously after the request is accepted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUBMITTED</para>
        /// </summary>
        [NameInMap("dispatchStatus")]
        [Validation(Required=false)]
        public string DispatchStatus { get; set; }

        /// <summary>
        /// <para>The error description. This field is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request tracking ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FF406-1B10-0065-A97D-2D1920C2A03D</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The scan status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>QUEUED: Queued.</description></item>
        /// <item><description>RUNNING: Running.</description></item>
        /// <item><description>SUCCESS: Successful.</description></item>
        /// <item><description>FAILED: Failed.</description></item>
        /// <item><description>CANCELLED: Canceled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The execution ID of the scan, which is returned by the run operation or the execution record list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SCAN-20261214-0123456789ab</para>
        /// </summary>
        [NameInMap("taskKey")]
        [Validation(Required=false)]
        public string TaskKey { get; set; }

    }

}
