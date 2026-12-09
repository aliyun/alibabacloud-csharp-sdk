// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class UpdateJobContext : TeaModel {
        /// <summary>
        /// <para>The array of UpdateJob asynchronous operation records. Only the most recent record of each operation type is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[
        ///     {
        ///         &quot;Status&quot;: &quot;Succeeded&quot;,
        ///         &quot;Field&quot;: &quot;HotReplace&quot;,
        ///         &quot;OperationId&quot;: &quot;operxxx&quot;,
        ///         &quot;ReasonMessage&quot;: &quot;&quot;,
        ///         &quot;ExpectedValue&quot;: &quot;[&quot;dlcxxx-master-0&quot;,&quot;dlcxxx-worker-0&quot;]&quot;,
        ///         &quot;ReasonCode&quot;: &quot;Completed&quot;
        ///     }
        /// ]</para>
        /// </summary>
        [NameInMap("UpdateJobFields")]
        [Validation(Required=false)]
        public List<UpdateJobField> UpdateJobFields { get; set; }

    }

}
