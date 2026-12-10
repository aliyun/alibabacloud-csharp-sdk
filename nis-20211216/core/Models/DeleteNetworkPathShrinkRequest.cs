// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class DeleteNetworkPathShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The collection of network analysis paths.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("NetworkPathIds")]
        [Validation(Required=false)]
        public string NetworkPathIdsShrink { get; set; }

        /// <summary>
        /// <para>The region ID of the network analysis path to delete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
