// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class InitCmsAlertResourcesResponseBody : TeaModel {
        /// <summary>
        /// <para>The business status code. The string <c>200</c> is returned when the alert resources are successfully initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The error message returned when initialization fails. This field is omitted when initialization succeeds. An example of this field is the <c>InvalidWorkspaceName</c> error (HTTP 400) prompt returned when the workspace name contains invalid characters. A <c>code</c> value of <c>200</c> indicates successful initialization.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The workspace name contains invalid characters.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>7D36CBD2-8BE4-4C41-9B28-1A52BF7B54E9</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
