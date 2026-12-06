// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeRiskCheckResultRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the type of the Alibaba Cloud service to query. For more information about the risk check items corresponding to each service type, see the risk check item table after the response parameters in this topic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RDS</para>
        /// </summary>
        [NameInMap("AssetType")]
        [Validation(Required=false)]
        public string AssetType { get; set; }

        /// <summary>
        /// <para>Specifies the page number of the returned page. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies the type of the check item to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Identity authentication and permissions</description></item>
        /// <item><description><b>2</b>: Network access control</description></item>
        /// <item><description><b>3</b>: Log audit</description></item>
        /// <item><description><b>4</b>: Data security</description></item>
        /// <item><description><b>5</b>: Monitoring and alerting</description></item>
        /// <item><description><b>6</b>: Basic security protection</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify the check item type, all check item types are queried by default.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public long? GroupId { get; set; }

        /// <summary>
        /// <para>The IDs of the check items. For more information about the risk check items corresponding to the IDs, see the risk check item table after the response parameters in this topic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("ItemIds")]
        [Validation(Required=false)]
        public List<string> ItemIds { get; set; }

        /// <summary>
        /// <para>Specifies the language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The name of the check item. For more information about the check item names and the corresponding risk check items, see the risk check item table after the response parameters in this topic.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ALB_NetWorkAccessControl</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The number of check results to display on each page during a paged query. Default value: <b>20</b>, which indicates that 20 check results are displayed on each page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies the enabling status of the check item. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>enabled</b>: Enabled</description></item>
        /// <item><description><b>disabled</b>: Disabled</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>enabled</para>
        /// </summary>
        [NameInMap("QueryFlag")]
        [Validation(Required=false)]
        public string QueryFlag { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>Specifies the risk level of the check item to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>high</b>: High</description></item>
        /// <item><description><b>medium</b>: Medium</description></item>
        /// <item><description><b>low</b>: Low</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>high</para>
        /// </summary>
        [NameInMap("RiskLevel")]
        [Validation(Required=false)]
        public string RiskLevel { get; set; }

        /// <summary>
        /// <para>The IP address of the access source.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XX.XX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

        /// <summary>
        /// <para>Specifies the status of the check result. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>pass</b>: Passed  </description></item>
        /// <item><description><b>failed</b>: Failed </description></item>
        /// <item><description><b>running</b>: Running  </description></item>
        /// <item><description><b>waiting</b>: Waiting </description></item>
        /// <item><description><b>ignored</b>: Ignored  </description></item>
        /// <item><description><b>falsePositive</b>: Marked as false positive</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>pass</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
