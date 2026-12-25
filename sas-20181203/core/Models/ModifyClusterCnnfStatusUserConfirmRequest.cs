// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyClusterCnnfStatusUserConfirmRequest : TeaModel {
        /// <summary>
        /// <para>The list of cluster IDs.</para>
        /// </summary>
        [NameInMap("ClusterIds")]
        [Validation(Required=false)]
        public List<string> ClusterIds { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>Specifies whether to fix the cluster interception status. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: Fix the cluster interception status.</para>
        /// </description></item>
        /// <item><description><para>false: Do not fix the cluster interception status.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UserConfirm")]
        [Validation(Required=false)]
        public bool? UserConfirm { get; set; }

    }

}
