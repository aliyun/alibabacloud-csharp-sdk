// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ESA20240910.Models
{
    public class CreateVpcTunnelShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The description. The description can be up to 512 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Office VPC back-to-origin tunnel</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the VPC tunnel. The name must be 1 to 128 characters in length, start with a letter, and contain only letters, digits, underscores, and hyphens.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-vpc-tunnel</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The list of tunnel routes. You can specify 1 to 20 routes.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Routes")]
        [Validation(Required=false)]
        public string RoutesShrink { get; set; }

    }

}
