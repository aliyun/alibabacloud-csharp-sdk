// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr20210320.Models
{
    public class ReplacementStrategy : TeaModel {
        /// <summary>
        /// <para>The list of instance categories available for the replacement policy.</para>
        /// </summary>
        [NameInMap("InstanceCategories")]
        [Validation(Required=false)]
        public List<InstanceCategory> InstanceCategories { get; set; }

    }

}
