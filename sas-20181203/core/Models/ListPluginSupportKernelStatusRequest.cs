// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListPluginSupportKernelStatusRequest : TeaModel {
        /// <summary>
        /// <para>The kernel version of the operating system.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4.18.0-553.34.1.el8_10.x86_64</para>
        /// </summary>
        [NameInMap("Kernel")]
        [Validation(Required=false)]
        public string Kernel { get; set; }

        /// <summary>
        /// <para>The operating system.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rocky_linux</para>
        /// </summary>
        [NameInMap("Os")]
        [Validation(Required=false)]
        public string Os { get; set; }

    }

}
