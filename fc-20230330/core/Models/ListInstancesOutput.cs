// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.FC20230330.Models
{
    public class ListInstancesOutput : TeaModel {
        /// <summary>
        /// <para>The instance list information.</para>
        /// </summary>
        [NameInMap("instances")]
        [Validation(Required=false)]
        public List<InstanceInfo> Instances { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4E0B2B4F-895E-4AD8-9278-9B55A21C3B70</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
