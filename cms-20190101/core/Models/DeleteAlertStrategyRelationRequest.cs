// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DeleteAlertStrategyRelationRequest : TeaModel {
        /// <summary>
        /// <para>The name of the alert to be dissociated from the notification policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs-demo-cpu-001</para>
        /// </summary>
        [NameInMap("AlertName")]
        [Validation(Required=false)]
        public string AlertName { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
