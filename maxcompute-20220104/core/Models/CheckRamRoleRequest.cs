// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CheckRamRoleRequest : TeaModel {
        /// <summary>
        /// <para>The check mode flag. Pass this query parameter to select the role check operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NoUse</para>
        /// </summary>
        [NameInMap("check")]
        [Validation(Required=false)]
        public string Check { get; set; }

    }

}
