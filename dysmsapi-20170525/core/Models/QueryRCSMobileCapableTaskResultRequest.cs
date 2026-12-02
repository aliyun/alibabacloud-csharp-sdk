// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRCSMobileCapableTaskResultRequest : TeaModel {
        /// <summary>
        /// <para>The task ID. It is returned when you call the <a href="~~CreateRCSMobileCapableTask~~">CreateRCSMobileCapableTask</a> operation to create a task.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RCS_MOBILE_123***123</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
