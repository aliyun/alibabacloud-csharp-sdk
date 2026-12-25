// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeImageInstancesRequest : TeaModel {
        /// <summary>
        /// <para>Sets the conditions for searching assets. This parameter is in JSON format and includes the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>name</b>: The search item.</description></item>
        /// <item><description><b>value</b>: The value of the search item.</description></item>
        /// <item><description><b>logicalExp</b>: The logical relationship among multiple search item values. Valid values:<list type="bullet">
        /// <item><description><b>OR</b>: Indicates an <b>OR</b> logical relationship among multiple search item values.</description></item>
        /// <item><description><b>AND</b>: Indicates an <b>AND</b> logical relationship among multiple search item values.<remarks>
        /// <para>You can call the <a href="~~DescribeImageCriteria~~">DescribeImageCriteria</a> operation to query the supported search conditions.</para>
        /// </remarks>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;instanceId&quot;,&quot;value&quot;:&quot;390100182&quot;,&quot;logicalExp&quot;:&quot;AND&quot;}]</para>
        /// </summary>
        [NameInMap("Criteria")]
        [Validation(Required=false)]
        public string Criteria { get; set; }

        /// <summary>
        /// <para>The page number of the page to return. Pages start from page <b>1</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Sets the logical relationship among multiple search conditions. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>OR</b>: Indicates an <b>OR</b> logical relationship among multiple search conditions.</description></item>
        /// <item><description><b>AND</b>: Indicates an <b>AND</b> logical relationship among multiple search conditions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OR</para>
        /// </summary>
        [NameInMap("LogicalExp")]
        [Validation(Required=false)]
        public string LogicalExp { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on each page in a paged query. The default paging size is 20 entries. If this parameter is left empty, 20 entries are returned by default.</para>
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

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>Specifies whether the image has been scanned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Processed.</description></item>
        /// <item><description><b>false</b>: Not processed.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Scanned")]
        [Validation(Required=false)]
        public bool? Scanned { get; set; }

        /// <summary>
        /// <para>The sort field. Valid values: ALARM_COUNT, VUL_COUNT, HC_COUNT, and LAST_SUCCESSFUL_SCAN_TIME. If this parameter is not specified, the images are sorted in descending order of update time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>LAST_SUCCESSFUL_SCAN_TIME</para>
        /// </summary>
        [NameInMap("SortField")]
        [Validation(Required=false)]
        public string SortField { get; set; }

        /// <summary>
        /// <para>The sort order. Valid values: ASC and DESC. This parameter must be passed together with SortField. If SortField is specified, the default value is DESC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DESC</para>
        /// </summary>
        [NameInMap("SortOrder")]
        [Validation(Required=false)]
        public string SortOrder { get; set; }

    }

}
