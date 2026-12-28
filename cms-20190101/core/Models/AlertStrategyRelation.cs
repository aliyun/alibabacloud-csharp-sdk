// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class AlertStrategyRelation : TeaModel {
        /// <summary>
        /// <para>The name of the alert rule.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs-demo-cpu-001</para>
        /// </summary>
        [NameInMap("AlertName")]
        [Validation(Required=false)]
        public string AlertName { get; set; }

        /// <summary>
        /// <para>The UUID of the notification policy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a85cf0de7b5042cf91e368c97b026be4</para>
        /// </summary>
        [NameInMap("StrategyUuid")]
        [Validation(Required=false)]
        public string StrategyUuid { get; set; }

    }

}
