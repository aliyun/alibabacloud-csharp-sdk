// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class DeleteInvitationCodeRequest : TeaModel {
        /// <summary>
        /// <para>The desktop client management invitation code to delete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>000000</para>
        /// </summary>
        [NameInMap("InvitationCode")]
        [Validation(Required=false)]
        public string InvitationCode { get; set; }

    }

}
