// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_dg20230914.Models
{
    public class DownloadGatewayProgramRequest : TeaModel {
        /// <summary>
        /// <para>The DG version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3.0</para>
        /// </summary>
        [NameInMap("DgVersion")]
        [Validation(Required=false)]
        public string DgVersion { get; set; }

        /// <summary>
        /// <para>The operating system of the user.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LINUX</para>
        /// </summary>
        [NameInMap("UserOS")]
        [Validation(Required=false)]
        public string UserOS { get; set; }

    }

}
