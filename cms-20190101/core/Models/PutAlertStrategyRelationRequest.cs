// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class PutAlertStrategyRelationRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>c2d519a4-82ef-4fa3-9b76-6d89e2af3147</para>
        /// </summary>
        [NameInMap("AlertName")]
        [Validation(Required=false)]
        public string AlertName { get; set; }

        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>a85cf0de7b5042cf91e368c97b026be4</para>
        /// </summary>
        [NameInMap("StrategyUuid")]
        [Validation(Required=false)]
        public string StrategyUuid { get; set; }

    }

}
