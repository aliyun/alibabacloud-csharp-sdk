// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UnMarkMonitorAccountsRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the member accounts.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~ListAccountsInResourceDirectory~~">ListAccountsInResourceDirectory</a> operation to obtain the IDs of the member accounts.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>125267953644XXXX,125807832682XXXX</para>
        /// </summary>
        [NameInMap("AccountIds")]
        [Validation(Required=false)]
        public string AccountIds { get; set; }

    }

}
