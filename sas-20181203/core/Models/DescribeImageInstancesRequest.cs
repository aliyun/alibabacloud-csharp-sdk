// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeImageInstancesRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the conditions for searching assets. This parameter is in JSON format and contains the following fields:</para>
        /// <list type="bullet">
        /// <item><description><b>name</b>: The search criterion.</description></item>
        /// <item><description><b>value</b>: The value of the search criterion.</description></item>
        /// <item><description><b>logicalExp</b>: The logical relationship among multiple search criterion values. Valid values:<list type="bullet">
        /// <item><description><b>OR</b>: indicates that the logical relationship among multiple search criterion values is <b>OR</b>.</description></item>
        /// <item><description><b>AND</b>: indicates that the logical relationship among multiple search criterion values is <b>AND</b>.<remarks>
        /// <para>You can call the <a href="~~DescribeImageCriteria~~">DescribeImageCriteria</a> operation to query the supported search criteria.</para>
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
        /// <para>Specifies the page number of the page to return. Pages start from page <b>1</b>. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies the logical relationship among multiple search criteria. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>OR</b>: indicates that the logical relationship among multiple search criteria is <b>OR</b>.</description></item>
        /// <item><description><b>AND</b>: indicates that the logical relationship among multiple search criteria is <b>AND</b>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OR</para>
        /// </summary>
        [NameInMap("LogicalExp")]
        [Validation(Required=false)]
        public string LogicalExp { get; set; }

        /// <summary>
        /// <para>Specifies the maximum number of entries to return on each page in a paging query. The default number of entries returned per page is 20. If the PageSize parameter is left empty, 20 entries are returned by default.</para>
        /// <remarks>
        /// <para>Specify a value for this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>Specifies whether the image has been scanned. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: The image has been scanned.</description></item>
        /// <item><description><b>false</b>: The image has not been scanned.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Scanned")]
        [Validation(Required=false)]
        public bool? Scanned { get; set; }

    }

}
