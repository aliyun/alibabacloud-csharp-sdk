// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AliGenieoauth2_1_0.Models
{
    public class PushDeviceNotificationShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Identity information.</para>
        /// </summary>
        [NameInMap("TenantInfo")]
        [Validation(Required=false)]
        public string TenantInfoShrink { get; set; }

        /// <summary>
        /// <para>Input parameter object for message push.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string BodyShrink { get; set; }

    }

}
