// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ims20190815.Models
{
    public class ListPasskeysRequest : TeaModel {
        /// <summary>
        /// <para>The logon name of the RAM user. A user identifier is required when you call this operation. Specify this parameter when you use the parameters in this document. If this parameter is not provided, the operation returns <c>MissingUserIdOrUserPrincipalName</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:test@example.onaliyun.com">test@example.onaliyun.com</a></para>
        /// </summary>
        [NameInMap("UserPrincipalName")]
        [Validation(Required=false)]
        public string UserPrincipalName { get; set; }

    }

}
