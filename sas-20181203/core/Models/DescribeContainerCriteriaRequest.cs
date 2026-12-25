// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeContainerCriteriaRequest : TeaModel {
        /// <summary>
        /// <para>The search field. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>pod</b>: Pod.</description></item>
        /// <item><description><b>appName</b>: Application name.</description></item>
        /// <item><description><b>clusterId</b>: Cluster ID.</description></item>
        /// <item><description><b>namespace</b>: Namespace.</description></item>
        /// <item><description><b>image</b>: Image.</description></item>
        /// <item><description><b>containerScan</b>: Container scan.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>clusterId</para>
        /// </summary>
        [NameInMap("GroupField")]
        [Validation(Required=false)]
        public string GroupField { get; set; }

        /// <summary>
        /// <para>Specifies whether to include connected multi-cloud clusters in the cluster search criteria. If this parameter is set to true, GroupField must be set to clusterId. If this parameter is not specified or is set to false, the original search criteria are used.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IncludeMulticloud")]
        [Validation(Required=false)]
        public bool? IncludeMulticloud { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The value of the search field. Fuzzy search is supported for application names, node names, namespaces, cluster names, public IP addresses, pod IP addresses, regions, pods, instance IDs, cluster IDs, and container IDs.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cfb41a869c71e4678a97021582dd8a****</para>
        /// </summary>
        [NameInMap("Value")]
        [Validation(Required=false)]
        public string Value { get; set; }

    }

}
