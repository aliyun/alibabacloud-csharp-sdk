// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ChangeGatewaySpecRequest : TeaModel {
        /// <summary>
        /// <para>The target specification must be an exclusive API gateway specification available for the current site and billing method. The system determines whether to upgrade or downgrade based on the capacity difference between the current and target specifications.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apigw.small.x2</para>
        /// </summary>
        [NameInMap("spec")]
        [Validation(Required=false)]
        public string Spec { get; set; }

    }

}
