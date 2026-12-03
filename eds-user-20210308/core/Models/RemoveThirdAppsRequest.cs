// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Eds_user20210308.Models
{
    public class RemoveThirdAppsRequest : TeaModel {
        /// <summary>
        /// <para>The list of third-party application identifiers to delete.</para>
        /// </summary>
        [NameInMap("AppKeys")]
        [Validation(Required=false)]
        public List<string> AppKeys { get; set; }

        /// <summary>
        /// <para>The channel.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENTERPRISE</para>
        /// </summary>
        [NameInMap("BusinessChannel")]
        [Validation(Required=false)]
        public string BusinessChannel { get; set; }

    }

}
