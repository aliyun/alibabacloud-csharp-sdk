// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eiam_developerapi20220225.Models
{
    public class UpdateUserPasswordRequest : TeaModel {
        /// <summary>
        /// <para>The new password. For password rules, refer to the password policy description in the console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ExamplePassword123!</para>
        /// </summary>
        [NameInMap("password")]
        [Validation(Required=false)]
        public string Password { get; set; }

    }

}
