// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class ListApplicationsRequest : TeaModel {
        /// <summary>
        /// <para>The business service version numbers of the applications. You can specify multiple version numbers separated by commas (,). Enter All to return data for all versions. By default, only data associated with stable versions is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1,v2</para>
        /// </summary>
        [NameInMap("AppVersions")]
        [Validation(Required=false)]
        public string AppVersions { get; set; }

        /// <summary>
        /// <para>The names of the application clusters. You can specify multiple names separated by commas (,). Enter All to query applications in all clusters under your account. By default, all clusters are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>poc,pre</para>
        /// </summary>
        [NameInMap("ClusterNames")]
        [Validation(Required=false)]
        public string ClusterNames { get; set; }

        /// <summary>
        /// <para>The regional statistical level of application edge resources. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>National: nationwide</description></item>
        /// <item><description>Big: major region</description></item>
        /// <item><description>Middle: province</description></item>
        /// <item><description>Small: city</description></item>
        /// <item><description>RegionId: edge node</description></item>
        /// </list>
        /// <para>Default value: National.</para>
        /// 
        /// <b>Example:</b>
        /// <para>National</para>
        /// </summary>
        [NameInMap("Level")]
        [Validation(Required=false)]
        public string Level { get; set; }

        /// <summary>
        /// <para>The end time of the query. Format: yyyy-MM-dd. By default, no time limit is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-02-20</para>
        /// </summary>
        [NameInMap("MaxDate")]
        [Validation(Required=false)]
        public string MaxDate { get; set; }

        /// <summary>
        /// <para>The start time of the query. Format: yyyy-MM-dd. By default, no time limit is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-02-15</para>
        /// </summary>
        [NameInMap("MinDate")]
        [Validation(Required=false)]
        public string MinDate { get; set; }

        /// <summary>
        /// <para>Specifies whether to return information in dimensions such as statistical resource instances and container pods. The value is a JSON string. By default, all information is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;appInfo&quot;:true,&quot;detailStat&quot;: true, &quot;appVersionStat&quot;: true, &quot;districtStat&quot;:true ,&quot;instanceStat&quot;: true, &quot;podCountStat&quot;: true}</para>
        /// </summary>
        [NameInMap("OutAppInfoParams")]
        [Validation(Required=false)]
        public string OutAppInfoParams { get; set; }

        /// <summary>
        /// <para>The page number. The minimum value is 1. This parameter is not required when you export all information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page in the paging Settings for a paged query. This parameter is not required when you export all entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
