// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyConcernNecessityRequest : TeaModel {
        /// <summary>
        /// <para>The list of vulnerability priorities. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>asap: High.</description></item>
        /// <item><description>later: Medium.</description></item>
        /// <item><description>nntf: Low.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>asap,nntf</para>
        /// </summary>
        [NameInMap("ConcernNecessity")]
        [Validation(Required=false)]
        public string ConcernNecessity { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public string ResourceDirectoryAccountId { get; set; }

    }

}
