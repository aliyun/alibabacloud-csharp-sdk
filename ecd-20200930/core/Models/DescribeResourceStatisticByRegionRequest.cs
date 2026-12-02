// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class DescribeResourceStatisticByRegionRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether the statistical results include the number of shared desktops.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeGroupDesktops")]
        [Validation(Required=false)]
        public bool? IncludeGroupDesktops { get; set; }

        /// <summary>
        /// <para>The region ID of the service. Valid values: Shanghai and Singapore.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The search region ID. This parameter is used to filter desktop information in the specified region.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("SearchRegionId")]
        [Validation(Required=false)]
        public string SearchRegionId { get; set; }

    }

}
