// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListRiskAttackSurfaceAssetsRequest : TeaModel {
        /// <summary>
        /// <para>The advanced filter conditions in JSON string format. The structure is {&quot;combinator&quot;:&quot;AND or OR&quot;,&quot;rules&quot;:[{&quot;name&quot;:&quot;filter key&quot;,&quot;value&quot;:&quot;filter value&quot;}]}. Rules can be nested. Supported filter keys:</para>
        /// <list type="bullet">
        /// <item><description><b>publicIpConnection</b>: The public IP address connection.</description></item>
        /// <item><description><b>vendor</b>: The vendor code.</description></item>
        /// <item><description><b>instanceName</b>: The instance name. Fuzzy match is supported.</description></item>
        /// <item><description><b>instanceId</b>: The instance ID. Fuzzy match is supported.</description></item>
        /// <item><description><b>AssetTypeKey</b>: The asset type key in the format of vendor_@_assetType.</description></item>
        /// <item><description><b>regionId</b>: The region ID.</description></item>
        /// <item><description><b>Tags</b>: The risk tag names. Separate multiple tags with commas (,).</description></item>
        /// <item><description><b>id</b>: The ID of the risky asset record.</description></item>
        /// <item><description><b>vertexPkey</b>: The primary key of the graph vertex.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;combinator&quot;:&quot;AND&quot;,&quot;rules&quot;:[{&quot;name&quot;:&quot;vendor&quot;,&quot;value&quot;:&quot;0&quot;}]}</para>
        /// </summary>
        [NameInMap("Criteria")]
        [Validation(Required=false)]
        public string Criteria { get; set; }

        /// <summary>
        /// <para>The number of the page to return. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The reserved parameter. The server does not use this parameter in the current version. Specifying this parameter does not take effect or affect the filtering results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The sort order. This parameter is used together with OrderBy. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>ASC</b>: Ascending order.</description></item>
        /// <item><description><b>DESC</b>: Descending order.
        /// Values are case-insensitive. If OrderBy or Order is empty or invalid, the default sort order applies. The default sort order sorts results by asset score in descending order and then by record ID in ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The sort field. Only <b>PathCnt</b> is supported. This value sorts results by the number of reachable attack paths. Other values fall back to the default sort order, which sorts results by asset score in descending order and then by record ID in ascending order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PathCnt</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return per page in a paging query. Default value: <b>10</b>. Maximum value: 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The reserved parameter. The server does not use this parameter in the current version. Specifying this parameter does not take effect or affect the filtering results.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

    }

}
