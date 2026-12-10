// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class ListModelProvidersForRoutingRequest : TeaModel {
        /// <summary>
        /// <para>The routing scenario. This parameter is case-sensitive. Valid values: Chat and VideoGeneration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>VideoGeneration</para>
        /// </summary>
        [NameInMap("RoutingScene")]
        [Validation(Required=false)]
        public string RoutingScene { get; set; }

    }

}
