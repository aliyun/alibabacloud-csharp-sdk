// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ens20171110.Models
{
    public class DescribeDataDistResultShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The application ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>e76f8985-7965-41fc-925b-9648bb6bf650</para>
        /// </summary>
        [NameInMap("AppId")]
        [Validation(Required=false)]
        public string AppId { get; set; }

        /// <summary>
        /// <para>The names of the data files. This parameter is used as a filter condition for the query. You can specify multiple names separated by commas (,). By default, all data files are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cloudgame-shanghai/deploy_app/20220215/1644895216305ACG_M21B-ota-1.1.2-D-0215.0628_V1_0002-pre-weiduan.zip</para>
        /// </summary>
        [NameInMap("DataNames")]
        [Validation(Required=false)]
        public string DataNames { get; set; }

        /// <summary>
        /// <para>The version numbers of the data files. This parameter is used as a filter condition for the query. You can specify multiple version numbers separated by commas (,). By default, all versions are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4885</para>
        /// </summary>
        [NameInMap("DataVersions")]
        [Validation(Required=false)]
        public string DataVersions { get; set; }

        /// <summary>
        /// <para>The IDs of the ENS edge zones.</para>
        /// </summary>
        [NameInMap("EnsRegionIds")]
        [Validation(Required=false)]
        public string EnsRegionIdsShrink { get; set; }

        /// <summary>
        /// <para>The list of edge instance IDs. This parameter is used as a filter condition for the query. You can specify multiple instance IDs separated by commas (,). By default, all instance IDs are queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-7ecpqvkicnchxccozrp,i-6ecpqvkicnchxccozrp</para>
        /// </summary>
        [NameInMap("InstanceIds")]
        [Validation(Required=false)]
        public string InstanceIds { get; set; }

        /// <summary>
        /// <para>The end time of the query. Specify the time in the yyyy-MM-dd format. By default, no time limit is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-02-01</para>
        /// </summary>
        [NameInMap("MaxDate")]
        [Validation(Required=false)]
        public string MaxDate { get; set; }

        /// <summary>
        /// <para>The start time of the query. Specify the time in the yyyy-MM-dd format. By default, no time limit is applied.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2022-01-02</para>
        /// </summary>
        [NameInMap("MinDate")]
        [Validation(Required=false)]
        public string MinDate { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. You do not need to specify this parameter when you export all information.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return per page in a paging query. You do not need to specify this parameter when you export all entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

    }

}
