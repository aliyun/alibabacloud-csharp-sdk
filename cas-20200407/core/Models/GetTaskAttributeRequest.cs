// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cas20200407.Models
{
    public class GetTaskAttributeRequest : TeaModel {
        /// <summary>
        /// <para>The task ID. This parameter specifies the task identifier returned by the ApplyCertificate asynchronous task. You can obtain the value from the TaskId field in the response after you call the ApplyCertificate operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>Specifies the type of the asynchronous task. Set the value to ApplyCertificate to query the submission result of the ApplyCertificate asynchronous task. Default value: ApplyCertificate.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ApplyCertificate</para>
        /// </summary>
        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

    }

}
