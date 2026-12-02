// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class RemoveProtectionEntitiesFromGroupResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. The value is 200 if the call is successful, or a numeric string representing the error code if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The return message. The value is successful if the call is successful, or the error description if the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID. This ID is generated and passed through by the POP gateway for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A20C92-85F8-8883-9741-74FFCEA51C9B</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call is successful. If the value is false, the gateway maps the response to an API error based on the Code and Message parameters.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The ID of the asynchronous task created by this operation. Removing protected instances is an asynchronous process. You can call the DescribeDrTasks operation to query the task execution progress.</para>
        /// 
        /// <b>Example:</b>
        /// <para>t-000kyewg2qg82ywwy28g</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>The task type. The value is consistent with the asynchronous task created by this operation. Examples: BatchRemoveInstancesFromEbsGroupTask (asynchronous cloud disk replication) and BatchRemoveInstancesFromCdrGroupTask (continuous replication).</para>
        /// 
        /// <b>Example:</b>
        /// <para>BatchRemoveInstancesFromEbsGroupTask</para>
        /// </summary>
        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

    }

}
