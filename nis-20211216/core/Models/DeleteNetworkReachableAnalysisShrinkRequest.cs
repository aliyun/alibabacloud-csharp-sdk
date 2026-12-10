// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class DeleteNetworkReachableAnalysisShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The IDs of the network reachability analysis tasks.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("NetworkReachableAnalysisIds")]
        [Validation(Required=false)]
        public string NetworkReachableAnalysisIdsShrink { get; set; }

        /// <summary>
        /// <para>The region ID of the network reachability analysis task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shanghai</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
