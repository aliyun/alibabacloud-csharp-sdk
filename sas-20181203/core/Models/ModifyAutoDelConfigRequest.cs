// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyAutoDelConfigRequest : TeaModel {
        /// <summary>
        /// <para>Sets the automatic deletion time for invalid vulnerabilities. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>7 days</description></item>
        /// <item><description>30 days</description></item>
        /// <item><description>90 days</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>30</para>
        /// </summary>
        [NameInMap("Days")]
        [Validation(Required=false)]
        public int? Days { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public string ResourceDirectoryAccountId { get; set; }

    }

}
