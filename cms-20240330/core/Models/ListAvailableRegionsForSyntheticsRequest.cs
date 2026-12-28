// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListAvailableRegionsForSyntheticsRequest : TeaModel {
        /// <summary>
        /// <para>The identifier of the associated service, which is used to filter the regions available for synthetic monitoring. Separate multiple identifiers with commas (<c>,</c>). The returned list of regions depends on the service configuration and may be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CMS</para>
        /// </summary>
        [NameInMap("relatedService")]
        [Validation(Required=false)]
        public string RelatedService { get; set; }

    }

}
