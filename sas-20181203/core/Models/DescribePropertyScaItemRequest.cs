// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribePropertyScaItemRequest : TeaModel {
        /// <summary>
        /// <para>Specifies the type of asset fingerprint to query. Default value: <b>sca</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>sca</b>: middleware</description></item>
        /// <item><description><b>sca_database</b>: database</description></item>
        /// <item><description><b>sca_web</b>: web service</description></item>
        /// </list>
        /// <remarks>
        /// <para>If you do not specify this parameter, the default value <b>sca</b> is used, which indicates that middleware in Asset Fingerprints is queried.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>sca</para>
        /// </summary>
        [NameInMap("Biz")]
        [Validation(Required=false)]
        public string Biz { get; set; }

        /// <summary>
        /// <para>Specifies the page number of the page to return. Default value: <b>1</b>, which indicates the first page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("CurrentPage")]
        [Validation(Required=false)]
        public int? CurrentPage { get; set; }

        /// <summary>
        /// <para>Specifies whether to forcibly refresh the data to be queried. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: forcibly refreshes the data.</description></item>
        /// <item><description><b>false</b>: does not forcibly refresh the data.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ForceFlush")]
        [Validation(Required=false)]
        public bool? ForceFlush { get; set; }

        /// <summary>
        /// <para>Specifies the language of the request and response. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese</description></item>
        /// <item><description><b>en</b>: English</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>en</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>Specifies the maximum number of entries to return on each page in a paged query.</para>
        /// <remarks>
        /// <para>We recommend that you specify a value for PageSize during paging.</para>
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
        /// <para>Specifies the search content. You must enter different search content based on the value of <b>SearchItem</b>:</para>
        /// <list type="bullet">
        /// <item><description>If <b>SearchItem</b> is set to <b>name</b>, you must enter the name of the asset fingerprint.</description></item>
        /// <item><description>If <b>SearchItem</b> is set to <b>type</b>, you must select the type of the asset fingerprint to query. Valid values:   <list type="bullet">
        /// <item><description><b>system_service</b>: system service</description></item>
        /// <item><description><b>software_library</b>: software library</description></item>
        /// <item><description><b>docker_component</b>: container component</description></item>
        /// <item><description><b>database</b>: database</description></item>
        /// <item><description><b>web_container</b>: web container</description></item>
        /// <item><description><b>jar</b>: JAR package</description></item>
        /// <item><description><b>web_framework</b>: web framework</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>You must use <b>SearchItem</b> and <b>SearchInfo</b> together. By specifying both parameters, you can view all data of Asset Fingerprints that match the specified name or type. Specifying only one of the parameters does not take effect.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>system_service</para>
        /// </summary>
        [NameInMap("SearchInfo")]
        [Validation(Required=false)]
        public string SearchInfo { get; set; }

        /// <summary>
        /// <para>Specifies the type of the search condition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>name</b>: the name of the middleware, database, or web service.</description></item>
        /// <item><description><b>type</b>: the type of the middleware, database, or web service.</description></item>
        /// </list>
        /// <remarks>
        /// <para>You must use <b>SearchItem</b> and <b>SearchInfo</b> together. By specifying both parameters, you can view all data of Asset Fingerprints that match the specified name or type. Specifying only one of the parameters does not take effect.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>type</para>
        /// </summary>
        [NameInMap("SearchItem")]
        [Validation(Required=false)]
        public string SearchItem { get; set; }

    }

}
