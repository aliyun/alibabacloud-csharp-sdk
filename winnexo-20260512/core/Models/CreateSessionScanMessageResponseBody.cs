// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WinNexo20260512.Models
{
    public class CreateSessionScanMessageResponseBody : TeaModel {
        /// <summary>
        /// <para>The message ID of the assistant response for the current turn.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msg-22</para>
        /// </summary>
        [NameInMap("assistantMessageId")]
        [Validation(Required=false)]
        public string AssistantMessageId { get; set; }

        /// <summary>
        /// <para>The business status code. A value of 200 indicates success. A backend error code (ERR.* or InvalidParameter.*) indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The turn ID of the custom analysis, which is used to locate the response within the same execution.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gen-01</para>
        /// </summary>
        [NameInMap("generationId")]
        [Validation(Required=false)]
        public string GenerationId { get; set; }

        /// <summary>
        /// <para>The generation status. Valid values: QUEUED: Queued. RUNNING: Generating. SUCCESS: Successful. FAILED: Failed. CANCELLED: Canceled.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("generationStatus")]
        [Validation(Required=false)]
        public string GenerationStatus { get; set; }

        /// <summary>
        /// <para>The error description. This parameter is empty if the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The processing phase of the generation for the current turn.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PREPARING</para>
        /// </summary>
        [NameInMap("phase")]
        [Validation(Required=false)]
        public string Phase { get; set; }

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
        /// <para>The acceptance status of the generation request. Valid values: PENDING: Pending. ACCEPTED: Accepted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACCEPTED</para>
        /// </summary>
        [NameInMap("submitStatus")]
        [Validation(Required=false)]
        public string SubmitStatus { get; set; }

        /// <summary>
        /// <para>The execution ID of a scan, which is returned by the run operation or the execution record list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SCAN-20261214-0123456789ab</para>
        /// </summary>
        [NameInMap("taskKey")]
        [Validation(Required=false)]
        public string TaskKey { get; set; }

    }

}
