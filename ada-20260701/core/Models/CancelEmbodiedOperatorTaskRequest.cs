// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ada20260701.Models
{
    public class CancelEmbodiedOperatorTaskRequest : TeaModel {
        /// <summary>
        /// <para>The unique identifier of the task to be canceled under the current tenant. The format is <c>opt_</c> followed by 32 lowercase hexadecimal characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>opt_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
