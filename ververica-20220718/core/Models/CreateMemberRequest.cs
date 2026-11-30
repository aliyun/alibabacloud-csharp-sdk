// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class CreateMemberRequest : TeaModel {
        /// <summary>
        /// <para>The mapping between member accounts and permissions.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public Member Body { get; set; }

    }

}
