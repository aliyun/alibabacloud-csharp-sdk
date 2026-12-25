// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DeleteResourceReportTaskResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code in the response body. The value is <c>200</c> if the deletion is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>The error message returned when the deletion fails. If the task is running, the error message is <c>Status.Running</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Status.Running</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>63A4D7F2-BC91-4E28-9D37-A18F5B20C6E4</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the deletion was successful. A value of <c>true</c> indicates that the deletion was successful, and a value of <c>false</c> indicates that the deletion failed.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
