// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DeleteExpressSyncRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the express synchronization group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sync-0001xv7je357xn8tr***</para>
        /// </summary>
        [NameInMap("ExpressSyncId")]
        [Validation(Required=false)]
        public string ExpressSyncId { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
