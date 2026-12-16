// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ListRiskAttackSurfaceAssetsRequest : TeaModel {
        /// <summary>
        /// <para>The advanced filter conditions. The value is a JSON string in the following format: {&quot;combinator&quot;:&quot;AND or OR&quot;,&quot;rules&quot;:[{&quot;name&quot;:&quot;Filter key&quot;,&quot;value&quot;:&quot;Filter value&quot;}]}. The rules array can be nested. Supported filter keys:</para>
        /// <list type="bullet">
        /// <item><description><b>publicIpConnection</b>: Public IP address connection.</description></item>
        /// <item><description><b>vendor</b>: Vendor code.</description></item>
        /// <item><description><b>instanceName</b>: Instance name (fuzzy match).</description></item>
        /// <item><description><b>instanceId</b>: Instance ID (fuzzy match).</description></item>
        /// <item><description><b>AssetTypeKey</b>: Asset type key, in the format of vendor_@_assetType.</description></item>
        /// <item><description><b>regionId</b>: Region ID.</description></item>
        /// <item><description><b>Tags</b>: Risk tag names. Separate multiple tags with commas (,).</description></item>
        /// <item><description><b>id</b>: Risky asset record ID.</description></item>
        /// <item><description><b>vertexPkey</b>: Graph vertex primary key.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;combinator&quot;:&quot;AND&quot;,&quot;rules&quot;:[{&quot;name&quot;:&quot;vendor&quot;,&quot;value&quot;:&quot;0&quot;}]}</para>
        /// </summary>
        [NameInMap("Criteria")]
        [Validation(Required=false)]
        public string Criteria { get; set; }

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
        /// <para>Reserved. The server in the current version does not use this parameter. Specifying this parameter does not take effect and is not used for filtering.</para>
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
        /// The value is case-insensitive. If OrderBy or Order is empty or invalid, the default sort order is used, which sorts assets by asset score in descending order and then by record ID in ascending order.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("Order")]
        [Validation(Required=false)]
        public string Order { get; set; }

        /// <summary>
        /// <para>The field by which to sort. Only PathCnt (sort by the number of reachable attack paths) is supported. Other values fall back to the default sort order, which sorts assets by asset score in descending order and then by record ID in ascending order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PathCnt</para>
        /// </summary>
        [NameInMap("OrderBy")]
        [Validation(Required=false)]
        public string OrderBy { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page during a paged query. Default value: <b>10</b>. Maximum value: 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Reserved. The server in the current version does not use this parameter. Specifying this parameter does not take effect and is not used for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

    }

}
