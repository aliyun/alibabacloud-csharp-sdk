// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeGroupedContainerInstancesRequest : TeaModel {
        /// <summary>
        /// <para>The conditions for searching assets. The value is in JSON format. Separate multiple conditions with commas (,). Example: <c>[{&quot;name&quot;:&quot;riskStatus&quot;,&quot;value&quot;:&quot;YES&quot;},{&quot;name&quot;:&quot;riskLevel&quot;,&quot;value&quot;:&quot;2&quot;}]</c>.</para>
        /// <remarks>
        /// <para>You can search for assets by using conditions such as the instance ID, instance name, VPC ID, region, and public IP address. You can call the <a href="~~DescribeCriteria~~">DescribeCriteria</a> operation to query the supported search conditions.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;riskStatus&quot;,&quot;value&quot;:&quot;YES&quot;},{&quot;name&quot;:&quot;riskLevel&quot;,&quot;value&quot;:&quot;2&quot;}]</para>
        /// </summary>
        [NameInMap("Criteria")]
        [Validation(Required=false)]
        public string Criteria { get; set; }

        /// <summary>
        /// <para>The page number of the page to return. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>The search condition for different group types. Specify the search condition based on the value of GroupField:</para>
        /// <list type="bullet">
        /// <item><description>If <b>GroupField</b> is set to <b>pod</b>, specify the name of the pod to query.</description></item>
        /// <item><description>If <b>GroupField</b> is set to <b>appName</b>, specify the name of the application to query.</description></item>
        /// <item><description>If <b>GroupField</b> is set to <b>namespace</b>, specify the namespace to query.</description></item>
        /// <item><description>If <b>GroupField</b> is set to <b>clusterId</b>, specify the ID of the cluster to query.</description></item>
        /// <item><description>If <b>GroupField</b> is set to <b>image</b>, specify the name of the image to query.<remarks>
        /// <para>Fuzzy search is supported for all the preceding search conditions.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cas-adad-qeqwe</para>
        /// </summary>
        [NameInMap("FieldValue")]
        [Validation(Required=false)]
        public string FieldValue { get; set; }

        /// <summary>
        /// <para>The group type to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>pod</b>: pod.</description></item>
        /// <item><description><b>appName</b>: application name.</description></item>
        /// <item><description><b>namespace</b>: namespace.</description></item>
        /// <item><description><b>clusterId</b>: cluster ID.</description></item>
        /// <item><description><b>image</b>: image.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pod</para>
        /// </summary>
        [NameInMap("GroupField")]
        [Validation(Required=false)]
        public string GroupField { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable the unified multi-cloud directory. This parameter takes effect only when GroupField is set to clusterId. If this parameter is omitted or set to false, the historical query logic is used.</para>
        /// </summary>
        [NameInMap("IncludeMulticloud")]
        [Validation(Required=false)]
        public bool? IncludeMulticloud { get; set; }

        /// <summary>
        /// <para>The logical relationship among multiple search conditions. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>OR</b>: The logical relationship among multiple conditions is <b>OR</b>.</description></item>
        /// <item><description><b>AND</b>: The logical relationship among multiple conditions is <b>AND</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OR</para>
        /// </summary>
        [NameInMap("LogicalExp")]
        [Validation(Required=false)]
        public string LogicalExp { get; set; }

        /// <summary>
        /// <para>Settings for paging in a paged query, specifying the number of container assets to return on each page. Default value: <b>20</b>, which indicates that 20 container asset entries are displayed on each page.</para>
        /// <remarks>
        /// <para>Do not leave PageSize empty.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
