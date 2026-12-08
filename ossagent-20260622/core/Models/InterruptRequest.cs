// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssAgent20260622.Models
{
    public class InterruptRequest : TeaModel {
        /// <summary>
        /// <para>The name of the dedicated environment for the agent.</para>
        /// 
        /// <b>Example:</b>
        /// <para>poc</para>
        /// </summary>
        [NameInMap("env")]
        [Validation(Required=false)]
        public string Env { get; set; }

    }

}
