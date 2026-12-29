// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateGatewayFeatureRequest : TeaModel {
        /// <summary>
        /// <para>The configuration value. The model-card-default-currency parameter supports CNY or USD. After it is set, it only affects subsequently created model cards.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;true&quot;</para>
        /// </summary>
        [NameInMap("value")]
        [Validation(Required=false)]
        public string Value { get; set; }

    }

}
