// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetRerunWorkflowInstancesResultResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID. You can use it to locate logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22C97E95-F023-56B5-8852-B1A77A17XXXX</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The rerun result of the workflow instance.</para>
        /// </summary>
        [NameInMap("Result")]
        [Validation(Required=false)]
        public GetRerunWorkflowInstancesResultResponseBodyResult Result { get; set; }
        public class GetRerunWorkflowInstancesResultResponseBodyResult : TeaModel {
            /// <summary>
            /// <para>The failure message. This field is returned when the rerun operation fails.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Invalid Param xxx</para>
            /// </summary>
            [NameInMap("FailureMessage")]
            [Validation(Required=false)]
            public string FailureMessage { get; set; }

            /// <summary>
            /// <para>The status of the asynchronous rerun operation. <c>NotRun</c> indicates that the operation has not been executed, <c>Success</c> indicates that the operation succeeded, and <c>Failure</c> indicates that the operation failed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Success</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

    }

}
