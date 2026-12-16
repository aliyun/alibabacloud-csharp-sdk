// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Vpc20160428.Models
{
    public class DescribeTagKeysForExpressConnectRequest : TeaModel {
        /// <summary>
        /// <para>The keyword of the tag key. Fuzzy match is supported. You can enter a keyword to query all tag keys that contain the keyword.</para>
        /// 
        /// <b>Example:</b>
        /// <para>keyword</para>
        /// </summary>
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The number of entries to return per page in a paginated query. Valid values: <b>1</b> to <b>50</b>. Default value: <b>10</b>.</para>
        /// <remarks>
        /// <para>If the specified value is greater than 50, the server processes it as 50. If the value is not specified or is less than or equal to 0, the server processes it as the default value 10.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResult")]
        [Validation(Required=false)]
        public int? MaxResult { get; set; }

        /// <summary>
        /// <para>The token for the next query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>If this is the first query or no next query is required, you do not need to specify this parameter.</description></item>
        /// <item><description>If a next query is required, set the value to the NextToken value returned by the previous API call.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>FFmyTO70tTpLG6I3FmYAXGKPd****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The region ID of the resource.</para>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/36063.html">DescribeRegions</a> operation to obtain the region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource ID. You can specify up to 20 resource IDs.</para>
        /// </summary>
        [NameInMap("ResourceId")]
        [Validation(Required=false)]
        public List<string> ResourceId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The resource type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>PHYSICALCONNECTION</b>: Express Connect circuit instance.</description></item>
        /// <item><description><b>VIRTUALBORDERROUTER</b>: Virtual Border Router.</description></item>
        /// <item><description><b>ROUTERINTERFACE</b>: VBR connection.</description></item>
        /// <item><description><b>TRAFFICQOS</b>: QoS policy.</description></item>
        /// </list>
        /// <remarks>
        /// <para>This parameter is conditionally required. If you specify <b>ResourceId</b>, you must also specify this parameter. Otherwise, the service returns a MissingParameter (400) error. If you do not specify ResourceId, you can omit this parameter, which indicates that tag keys for all resource types are queried.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>PHYSICALCONNECTION</para>
        /// </summary>
        [NameInMap("ResourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

    }

}
