// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class DeleteOptimizationProjectRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to retain the self-managed exclusive datasets and data of the project.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("retainData")]
        [Validation(Required=false)]
        public bool? RetainData { get; set; }

    }

}
