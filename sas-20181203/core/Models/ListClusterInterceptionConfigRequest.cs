// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListClusterInterceptionConfigRequest : TeaModel {
        /// <summary>
        /// <para>The status of the container firewall for the cluster. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>-1</b>: Unknown.</description></item>
        /// <item><description><b>0</b>: Abnormal.</description></item>
        /// <item><description><b>1</b>: Normal.</description></item>
        /// <item><description><b>2</b>: Normal and pending confirmation.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ClusterCNNFStatus")]
        [Validation(Required=false)]
        public int? ClusterCNNFStatus { get; set; }

        /// <summary>
        /// <para>The ID of the container cluster. You can call the <a href="~~DescribeContainerInstances~~">DescribeContainerInstances</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c22143730ab6e40b09ec7c1c51d4d****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The name of the cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sas</para>
        /// </summary>
        [NameInMap("ClusterName")]
        [Validation(Required=false)]
        public string ClusterName { get; set; }

        /// <summary>
        /// <para>The page number of the page to return. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The list of excluded cluster types.</para>
        /// </summary>
        [NameInMap("ExcludeClusterTypes")]
        [Validation(Required=false)]
        public List<string> ExcludeClusterTypes { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page during paging for a paged query. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account). You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
