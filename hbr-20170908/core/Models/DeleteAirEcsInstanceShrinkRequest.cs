// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class DeleteAirEcsInstanceShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The instance ID of the ECS instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-uf6ir9y******hvisj</para>
        /// </summary>
        [NameInMap("EcsInstanceId")]
        [Validation(Required=false)]
        public string EcsInstanceId { get; set; }

        /// <summary>
        /// <para>The list of data sources from which to uninstall the client.</para>
        /// </summary>
        [NameInMap("UninstallClientSourceTypes")]
        [Validation(Required=false)]
        public string UninstallClientSourceTypesShrink { get; set; }

    }

}
